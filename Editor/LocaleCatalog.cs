using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SimpleAppNameLocale.Editor
{
    public sealed class LocaleCatalogEntry
    {
        public string Code { get; }
        public string EnglishName { get; }
        public string NativeName { get; }
        public string SearchText { get; }

        public LocaleCatalogEntry(string code, string englishName, string nativeName, string extraKeywords)
        {
            Code = code;
            EnglishName = englishName;
            NativeName = nativeName;
            SearchText = BuildSearchText(code, englishName, nativeName, extraKeywords);
        }

        public string GetPickerLabel()
        {
            if (string.IsNullOrEmpty(NativeName) || NativeName == EnglishName)
                return $"{EnglishName} ({Code})";

            return $"{EnglishName} / {NativeName} ({Code})";
        }

        static string BuildSearchText(string code, string englishName, string nativeName, string extra)
        {
            var builder = new StringBuilder();
            AppendLower(builder, code);
            AppendLower(builder, code.Replace('-', ' '));
            AppendLower(builder, englishName);
            AppendLower(builder, nativeName);
            AppendLower(builder, extra);
            return builder.ToString();
        }

        static void AppendLower(StringBuilder builder, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            if (builder.Length > 0)
                builder.Append(' ');

            builder.Append(value.Trim().ToLowerInvariant());
        }
    }

    public static class LocaleCatalog
    {
        static readonly Dictionary<string, LocaleCatalogEntry> s_ByCode =
            new Dictionary<string, LocaleCatalogEntry>(StringComparer.OrdinalIgnoreCase);

        static readonly List<LocaleCatalogEntry> s_All = new List<LocaleCatalogEntry>();
        static bool s_Initialized;

        public static IReadOnlyList<LocaleCatalogEntry> All
        {
            get
            {
                EnsureInitialized();
                return s_All;
            }
        }

        public static void EnsureInitialized()
        {
            if (s_Initialized)
                return;

            s_Initialized = true;

            foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
            {
                if (culture == null || string.IsNullOrWhiteSpace(culture.Name))
                    continue;

                if (culture.Name.Length == 1 || culture.Name.StartsWith("x-", StringComparison.OrdinalIgnoreCase))
                    continue;

                AddEntry(culture.Name, culture.EnglishName, culture.NativeName, string.Empty);
            }

            AddEntry("zh-TW", "Chinese (Traditional, Taiwan)", "繁體中文 (台灣)", "taiwan traditional chinese zh tw hant");
            AddEntry("zh-Hans", "Chinese (Simplified)", "简体中文", "china mainland simplified chinese zh cn hans");
            AddEntry("zh-Hant", "Chinese (Traditional)", "繁體中文", "traditional chinese hant hong kong");
            AddEntry("ko", "Korean", "한국어", "korea south korea hangul");
            AddEntry("ja", "Japanese", "日本語", "japan nippon");
            AddEntry("en", "English", "English", "english");
            AddEntry("en-US", "English (United States)", "English (United States)", "america usa united states");
            AddEntry("en-GB", "English (United Kingdom)", "English (United Kingdom)", "britain uk great britain");
        }

        static void AddEntry(string code, string englishName, string nativeName, string extraKeywords)
        {
            if (string.IsNullOrWhiteSpace(code) || s_ByCode.ContainsKey(code))
                return;

            var entry = new LocaleCatalogEntry(code, englishName, nativeName, extraKeywords);
            s_ByCode[code] = entry;
            s_All.Add(entry);
        }

        public static LocaleCatalogEntry GetEntry(string code)
        {
            EnsureInitialized();
            if (string.IsNullOrWhiteSpace(code))
                return null;

            s_ByCode.TryGetValue(code.Trim(), out var entry);
            return entry;
        }

        public static string GetPickerLabel(string code)
        {
            var entry = GetEntry(code);
            return entry != null ? entry.GetPickerLabel() : code;
        }

        public static List<LocaleCatalogEntry> Search(string query, int maxResults = 12)
        {
            EnsureInitialized();

            if (maxResults <= 0)
                maxResults = 12;

            if (string.IsNullOrWhiteSpace(query))
            {
                return s_All
                    .Where(IsPopularEntry)
                    .Take(maxResults)
                    .ToList();
            }

            var tokens = query
                .Trim()
                .ToLowerInvariant()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
                return Search(string.Empty, maxResults);

            var scored = new List<(LocaleCatalogEntry entry, int score)>();
            foreach (var entry in s_All)
            {
                var score = ScoreEntry(entry, tokens, query.Trim());
                if (score > 0)
                    scored.Add((entry, score));
            }

            return scored
                .OrderByDescending(pair => pair.score)
                .ThenBy(pair => pair.entry.Code.Length)
                .ThenBy(pair => pair.entry.EnglishName, StringComparer.OrdinalIgnoreCase)
                .Take(maxResults)
                .Select(pair => pair.entry)
                .ToList();
        }

        static bool IsPopularEntry(LocaleCatalogEntry entry)
        {
            foreach (var code in SimpleAppNameLocaleConfig.DefaultLocaleCodes)
            {
                if (string.Equals(entry.Code, code, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            switch (entry.Code.ToLowerInvariant())
            {
                case "en-us":
                case "en-gb":
                case "zh-hans":
                case "zh-hant":
                case "fr":
                case "de":
                case "es":
                case "pt-br":
                    return true;
                default:
                    return false;
            }
        }

        static int ScoreEntry(LocaleCatalogEntry entry, string[] tokens, string rawQuery)
        {
            var score = 0;
            var codeLower = entry.Code.ToLowerInvariant();
            var rawLower = rawQuery.ToLowerInvariant();

            if (codeLower == rawLower)
                score += 200;
            else if (codeLower.StartsWith(rawLower, StringComparison.Ordinal))
                score += 120;

            foreach (var token in tokens)
            {
                if (codeLower == token)
                    score += 100;
                else if (codeLower.StartsWith(token, StringComparison.Ordinal))
                    score += 60;
                else if (entry.SearchText.Contains(token))
                    score += 30;
            }

            if (IsPopularEntry(entry))
                score += 5;

            return score;
        }
    }
}
