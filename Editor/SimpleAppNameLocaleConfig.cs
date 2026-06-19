using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleAppNameLocale.Editor
{
    [Serializable]
    public class LocaleNameEntry
    {
        public string localeCode = "ko";
        public string displayName = string.Empty;
    }

    [CreateAssetMenu(fileName = "SimpleAppNameLocaleConfig", menuName = "SimpleAppNameLocale/Config")]
    public class SimpleAppNameLocaleConfig : ScriptableObject
    {
        public const string DefaultAssetRoot = "Assets/SimpleAppNameLocale";
        public const string TableName = "AppInfo";
        public const string EntryKey = "app_display_name";

        public static readonly string[] DefaultLocaleCodes = { "ko", "en", "ja", "zh-TW" };

        [Tooltip("Fallback app name when no locale matches")]
        public string defaultName = "My Game";

        [Tooltip("Fallback locale code (e.g. en)")]
        public string defaultLocaleCode = "en";

        [Tooltip("Asset path for generated Localization/Locale/StringTable assets")]
        public string assetRootPath = DefaultAssetRoot;

        public List<LocaleNameEntry> entries = new List<LocaleNameEntry>
        {
            new LocaleNameEntry { localeCode = "ko", displayName = "내 게임" },
            new LocaleNameEntry { localeCode = "en", displayName = "My Game" },
            new LocaleNameEntry { localeCode = "ja", displayName = "マイゲーム" },
            new LocaleNameEntry { localeCode = "zh-TW", displayName = "我的遊戲" }
        };
    }
}
