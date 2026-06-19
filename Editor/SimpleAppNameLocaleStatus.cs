using System;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Settings;
using AndroidAppInfo = UnityEngine.Localization.Platform.Android.AppInfo;
using AppleAppInfo = UnityEngine.Localization.Platform.iOS.AppInfo;

namespace SimpleAppNameLocale.Editor
{
    public sealed class SimpleAppNameLocaleStatus
    {
        public bool localizationPackageReady = true;
        public bool hasConfigAsset;
        public bool hasLocalizationSettings;
        public bool hasStringTable;
        public bool hasAndroidAppInfo;
        public bool hasAppleAppInfo;
        public int registeredLocaleCount;
        public string configPath = string.Empty;
        public string settingsPath = string.Empty;
        public string productName = string.Empty;
    }

    public static partial class SimpleAppNameLocaleSetup
    {
        public const string ConfigAssetPath = SimpleAppNameLocaleConfig.DefaultAssetRoot + "/SimpleAppNameLocaleConfig.asset";

        public static SimpleAppNameLocaleStatus GetStatus(SimpleAppNameLocaleConfig config)
        {
            var status = new SimpleAppNameLocaleStatus
            {
                hasConfigAsset = config != null,
                productName = PlayerSettings.productName,
                registeredLocaleCount = LocalizationEditorSettings.GetLocales()?.Count ?? 0
            };

            if (config != null)
                status.configPath = AssetDatabase.GetAssetPath(config);

            var settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            if (settings == null)
            {
                var guids = AssetDatabase.FindAssets("t:LocalizationSettings");
                if (guids.Length > 0)
                {
                    status.settingsPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                    settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(status.settingsPath);
                }
            }
            else
            {
                status.settingsPath = AssetDatabase.GetAssetPath(settings);
            }

            status.hasLocalizationSettings = settings != null;
            if (settings == null)
                return status;

            status.hasStringTable = LocalizationEditorSettings.GetStringTableCollection(SimpleAppNameLocaleConfig.TableName) != null;

            var metadata = settings.GetMetadata();
            var androidInfo = metadata.GetMetadata<AndroidAppInfo>();
            var appleInfo = metadata.GetMetadata<AppleAppInfo>();
            status.hasAndroidAppInfo = androidInfo != null
                && androidInfo.DisplayName != null
                && !androidInfo.DisplayName.IsEmpty;
            status.hasAppleAppInfo = appleInfo != null
                && appleInfo.DisplayName != null
                && !appleInfo.DisplayName.IsEmpty;

            return status;
        }

        public static SimpleAppNameLocaleConfig EnsureConfigAsset(bool createIfMissing = true)
        {
            var existing = AssetDatabase.LoadAssetAtPath<SimpleAppNameLocaleConfig>(ConfigAssetPath);
            if (existing != null)
                return existing;

            if (!createIfMissing)
                return null;

            EnsureAssetFolder(SimpleAppNameLocaleConfig.DefaultAssetRoot);

            var config = ScriptableObject.CreateInstance<SimpleAppNameLocaleConfig>();
            config.defaultName = string.IsNullOrWhiteSpace(PlayerSettings.productName)
                ? "My Game"
                : PlayerSettings.productName;
            config.defaultLocaleCode = "en";
            config.assetRootPath = SimpleAppNameLocaleConfig.DefaultAssetRoot;

            if (config.entries.Count == 0)
            {
                foreach (var localeCode in SimpleAppNameLocaleConfig.DefaultLocaleCodes)
                {
                    config.entries.Add(new LocaleNameEntry
                    {
                        localeCode = localeCode,
                        displayName = config.defaultName
                    });
                }
            }

            AssetDatabase.CreateAsset(config, ConfigAssetPath);
            AssetDatabase.SaveAssets();
            return config;
        }
    }
}
