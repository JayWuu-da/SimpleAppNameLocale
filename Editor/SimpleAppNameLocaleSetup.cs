using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEditor.Localization;
using AndroidAppInfo = UnityEngine.Localization.Platform.Android.AppInfo;
using AppleAppInfo = UnityEngine.Localization.Platform.iOS.AppInfo;

namespace SimpleAppNameLocale.Editor
{
    public static partial class SimpleAppNameLocaleSetup
    {
        public static string Apply(SimpleAppNameLocaleConfig config)
        {
            if (config == null)
                throw new System.ArgumentNullException(nameof(config));

            if (string.IsNullOrWhiteSpace(config.defaultName))
                throw new System.InvalidOperationException(SimpleAppNameLocaleEditorL10n.ErrorDefaultNameEmpty);

            if (string.IsNullOrWhiteSpace(config.defaultLocaleCode))
                throw new System.InvalidOperationException(SimpleAppNameLocaleEditorL10n.ErrorDefaultLocaleCodeEmpty);

            var assetRoot = NormalizeAssetPath(config.assetRootPath);
            EnsureAssetFolder(assetRoot);
            EnsureAssetFolder($"{assetRoot}/Locales");
            EnsureAssetFolder($"{assetRoot}/StringTables");

            var settings = EnsureLocalizationSettings(assetRoot);
            var defaultLocale = GetOrCreateLocale(config.defaultLocaleCode.Trim(), $"{assetRoot}/Locales");
            var locales = new List<Locale> { defaultLocale };

            foreach (var entry in config.entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.localeCode))
                    continue;

                var localeCode = entry.localeCode.Trim();
                var locale = GetOrCreateLocale(localeCode, $"{assetRoot}/Locales");
                if (!locales.Contains(locale))
                    locales.Add(locale);
            }

            var collection = EnsureStringTableCollection(config, locales);
            WriteTableEntries(collection, locales, config);

            ConnectAppInfoMetadata(settings, SimpleAppNameLocaleConfig.TableName, SimpleAppNameLocaleConfig.EntryKey);
            LocalizationSettings.ProjectLocale = defaultLocale;
            PlayerSettings.productName = config.defaultName;

            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return SimpleAppNameLocaleEditorL10n.ApplySuccess(
                assetRoot,
                config.defaultLocaleCode,
                locales.Count);
        }

        static LocalizationSettings EnsureLocalizationSettings(string assetRoot)
        {
            var settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            if (settings == null)
            {
                var guids = AssetDatabase.FindAssets("t:LocalizationSettings");
                if (guids.Length > 0)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                    settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(path);
                }
            }

            if (settings == null)
            {
                var path = $"{assetRoot}/Localization Settings.asset";
                settings = ScriptableObject.CreateInstance<LocalizationSettings>();
                AssetDatabase.CreateAsset(settings, path);
                AssetDatabase.SaveAssets();
            }

            LocalizationEditorSettings.ActiveLocalizationSettings = settings;

            if (!HasConfigObject(settings))
                EditorBuildSettings.AddConfigObject(LocalizationSettingsConfigName, settings, true);

            return settings;
        }

        static bool HasConfigObject(LocalizationSettings settings)
        {
            if (EditorBuildSettings.TryGetConfigObject(LocalizationSettingsConfigName, out LocalizationSettings existing))
                return existing == settings;

            return false;
        }

        static string LocalizationSettingsConfigName =>
            typeof(LocalizationSettings).GetField("ConfigName", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null) as string
            ?? "com.unity.localization.settings";

        static StringTableCollection EnsureStringTableCollection(SimpleAppNameLocaleConfig config, IList<Locale> locales)
        {
            var tableName = SimpleAppNameLocaleConfig.TableName;
            var tableDir = $"{NormalizeAssetPath(config.assetRootPath)}/StringTables";
            var collection = LocalizationEditorSettings.GetStringTableCollection(tableName);

            if (collection == null)
                return LocalizationEditorSettings.CreateStringTableCollection(tableName, tableDir, locales);

            foreach (var locale in locales)
            {
                if (collection.GetTable(locale.Identifier) != null)
                    continue;

                var table = collection.AddNewTable(locale.Identifier) as StringTable;
                if (table != null)
                {
                    EditorUtility.SetDirty(table);
                    EditorUtility.SetDirty(table.SharedData);
                }
            }

            return collection;
        }

        static void WriteTableEntries(StringTableCollection collection, IList<Locale> locales, SimpleAppNameLocaleConfig config)
        {
            var entryKey = SimpleAppNameLocaleConfig.EntryKey;
            var valuesByLocale = BuildDisplayNameMap(config);

            foreach (var locale in locales)
            {
                var table = collection.GetTable(locale.Identifier) as StringTable;
                if (table == null)
                {
                    table = collection.AddNewTable(locale.Identifier) as StringTable;
                    if (table == null)
                        throw new System.InvalidOperationException(SimpleAppNameLocaleEditorL10n.ErrorStringTableFailed(locale.Identifier.Code));
                }

                var code = locale.Identifier.Code;
                var value = valuesByLocale.TryGetValue(code, out var mapped)
                    ? mapped
                    : config.defaultName;

                SetTableEntry(table, entryKey, value);
            }
        }

        static Dictionary<string, string> BuildDisplayNameMap(SimpleAppNameLocaleConfig config)
        {
            var map = new Dictionary<string, string>();
            map[config.defaultLocaleCode.Trim()] = config.defaultName;

            foreach (var entry in config.entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.localeCode))
                    continue;

                var code = entry.localeCode.Trim();
                map[code] = string.IsNullOrWhiteSpace(entry.displayName)
                    ? config.defaultName
                    : entry.displayName.Trim();
            }

            return map;
        }

        static void ConnectAppInfoMetadata(LocalizationSettings settings, string tableName, string entryKey)
        {
            var localized = new LocalizedString(tableName, entryKey);
            var metadata = settings.GetMetadata();

            var androidInfo = metadata.GetMetadata<AndroidAppInfo>();
            if (androidInfo == null)
            {
                androidInfo = new AndroidAppInfo();
                metadata.AddMetadata(androidInfo);
            }
            androidInfo.DisplayName = localized;

            var appleInfo = metadata.GetMetadata<AppleAppInfo>();
            if (appleInfo == null)
            {
                appleInfo = new AppleAppInfo();
                metadata.AddMetadata(appleInfo);
            }
            appleInfo.DisplayName = localized;
            appleInfo.ShortName = localized;
        }

        static Locale GetOrCreateLocale(string localeCode, string localeFolder)
        {
            var identifier = new LocaleIdentifier(localeCode);
            var existing = LocalizationEditorSettings.GetLocale(identifier);
            if (existing != null)
                return existing;

            var locale = Locale.CreateLocale(localeCode);
            var assetName = SanitizeFileName(localeCode);
            var assetPath = AssetDatabase.GenerateUniqueAssetPath($"{localeFolder}/{assetName}.asset");
            AssetDatabase.CreateAsset(locale, assetPath);
            LocalizationEditorSettings.AddLocale(locale);
            return locale;
        }

        static void SetTableEntry(StringTable table, string key, string value)
        {
            var entry = table.GetEntry(key);
            if (entry == null)
                table.AddEntry(key, value);
            else
                entry.Value = value;

            EditorUtility.SetDirty(table);
            EditorUtility.SetDirty(table.SharedData);
        }

        static string NormalizeAssetPath(string path)
        {
            var normalized = path.Replace('\\', '/').Trim().TrimEnd('/');
            if (!normalized.StartsWith("Assets/"))
                normalized = $"Assets/{normalized.TrimStart('/')}";
            return normalized;
        }

        static void EnsureAssetFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            var parts = assetPath.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        static string SanitizeFileName(string value)
        {
            var invalid = Path.GetInvalidFileNameChars();
            return new string(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
        }
    }
}
