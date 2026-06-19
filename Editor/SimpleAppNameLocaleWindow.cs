using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SimpleAppNameLocale.Editor
{
    public class SimpleAppNameLocaleWindow : EditorWindow
    {
        const float kPrimaryButtonHeight = 36f;
        const int kAddSearchMaxResults = 8;

        SimpleAppNameLocaleConfig m_config;
        SerializedObject m_serializedConfig;
        ReorderableList m_localeList;
        Vector2 m_scroll;
        Vector2 m_addSearchScroll;
        string m_lastApplyMessage = string.Empty;
        string m_addLocaleSearch = string.Empty;
        List<LocaleCatalogEntry> m_addSearchResults = new List<LocaleCatalogEntry>();
        bool m_showAdvanced;

        [MenuItem("Tools/SimpleAppNameLocale")]
        public static void Open()
        {
            var window = GetWindow<SimpleAppNameLocaleWindow>("SimpleAppNameLocale");
            window.minSize = new Vector2(480f, 560f);
            window.Show();
        }

        void OnEnable()
        {
            LocaleCatalog.EnsureInitialized();
            m_config = SimpleAppNameLocaleSetup.EnsureConfigAsset();
            EnsureDefaultLocaleEntries();
            RefreshAddSearchResults();
            RebuildSerializedObjects();
        }

        void OnFocus()
        {
            if (m_config == null)
                m_config = SimpleAppNameLocaleSetup.EnsureConfigAsset(false) ?? SimpleAppNameLocaleSetup.EnsureConfigAsset();
        }

        void OnGUI()
        {
            m_scroll = EditorGUILayout.BeginScrollView(m_scroll);

            DrawHeader();
            DrawLanguageToggle();
            EditorGUILayout.Space(6f);
            DrawStatusSection();
            EditorGUILayout.Space(6f);

            if (m_config == null)
            {
                EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.ConfigCreateFailed, MessageType.Error);
                if (GUILayout.Button(SimpleAppNameLocaleEditorL10n.CreateConfigButton, GUILayout.Height(28f)))
                {
                    m_config = SimpleAppNameLocaleSetup.EnsureConfigAsset();
                    RebuildSerializedObjects();
                }
                EditorGUILayout.EndScrollView();
                return;
            }

            EnsureSerializedObject();
            m_serializedConfig.Update();

            DrawDefaultSection();
            EditorGUILayout.Space(6f);
            DrawLocaleSection();
            EditorGUILayout.Space(6f);
            DrawAdvancedSection();

            m_serializedConfig.ApplyModifiedProperties();

            EditorGUILayout.Space(10f);
            DrawActionSection();

            if (!string.IsNullOrEmpty(m_lastApplyMessage))
            {
                EditorGUILayout.Space(6f);
                EditorGUILayout.HelpBox(m_lastApplyMessage, MessageType.None);
            }

            EditorGUILayout.EndScrollView();
        }

        void DrawHeader()
        {
            EditorGUILayout.LabelField("SimpleAppNameLocale", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.HeaderHelp, MessageType.Info);
        }

        void DrawLanguageToggle()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.EditorLanguageLabel, GUILayout.Width(80f));
                DrawLanguageButton("English", SimpleAppNameLocaleEditorLanguage.En);
                DrawLanguageButton("한국어", SimpleAppNameLocaleEditorLanguage.Ko);
                DrawLanguageButton("中文", SimpleAppNameLocaleEditorLanguage.Zh);
            }
        }

        void DrawLanguageButton(string label, SimpleAppNameLocaleEditorLanguage language)
        {
            var isSelected = SimpleAppNameLocaleEditorL10n.Current == language;
            using (new EditorGUI.DisabledScope(isSelected))
            {
                if (GUILayout.Button(label, EditorStyles.miniButton, GUILayout.Width(72f)))
                {
                    SimpleAppNameLocaleEditorL10n.Current = language;
                    RebuildSerializedObjects();
                    Repaint();
                }
            }
        }

        void DrawStatusSection()
        {
            var status = SimpleAppNameLocaleSetup.GetStatus(m_config);

            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.StatusTitle, EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                DrawStatusRow(SimpleAppNameLocaleEditorL10n.StatusProductName, status.productName, !string.IsNullOrWhiteSpace(status.productName));
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusConfigAsset,
                    status.hasConfigAsset ? status.configPath : SimpleAppNameLocaleEditorL10n.None,
                    status.hasConfigAsset);
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusLocalizationSettings,
                    FormatPath(status.settingsPath),
                    status.hasLocalizationSettings);
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusStringTable,
                    status.hasStringTable ? SimpleAppNameLocaleEditorL10n.Connected : SimpleAppNameLocaleEditorL10n.NotConnected,
                    status.hasStringTable);
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusAndroidAppInfo,
                    status.hasAndroidAppInfo ? SimpleAppNameLocaleEditorL10n.Connected : SimpleAppNameLocaleEditorL10n.NotConnected,
                    status.hasAndroidAppInfo);
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusAppleAppInfo,
                    status.hasAppleAppInfo ? SimpleAppNameLocaleEditorL10n.Connected : SimpleAppNameLocaleEditorL10n.NotConnected,
                    status.hasAppleAppInfo);
                DrawStatusRow(
                    SimpleAppNameLocaleEditorL10n.StatusLocaleCount,
                    status.registeredLocaleCount.ToString(),
                    status.registeredLocaleCount > 0);
            }
        }

        static void DrawStatusRow(string label, string value, bool ok)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(label, GUILayout.Width(160f));
                var icon = ok ? "TestPassed" : "TestNormal";
                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20f), GUILayout.Height(18f));
                EditorGUILayout.LabelField(string.IsNullOrEmpty(value) ? "-" : value, EditorStyles.wordWrappedMiniLabel);
            }
        }

        string FormatPath(string path)
        {
            return string.IsNullOrEmpty(path) ? SimpleAppNameLocaleEditorL10n.None : path;
        }

        void DrawDefaultSection()
        {
            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.DefaultSectionTitle, EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                DrawProperty("defaultName");
                DrawDefaultLocaleCodeField();

                EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.DefaultHelp, MessageType.None);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(SimpleAppNameLocaleEditorL10n.UseProductNameButton))
                    {
                        m_config.defaultName = PlayerSettings.productName;
                        EditorUtility.SetDirty(m_config);
                    }

                    if (GUILayout.Button(SimpleAppNameLocaleEditorL10n.PingConfigButton))
                        EditorGUIUtility.PingObject(m_config);
                }
            }
        }

        void DrawDefaultLocaleCodeField()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel(SimpleAppNameLocaleEditorL10n.DefaultLocaleLabel);
                var label = LocaleCatalog.GetPickerLabel(m_config.defaultLocaleCode);
                var buttonRect = GUILayoutUtility.GetRect(new GUIContent(label), EditorStyles.popup);
                if (GUI.Button(buttonRect, label, EditorStyles.popup))
                {
                    LocalePickerPopup.Show(buttonRect, code =>
                    {
                        m_config.defaultLocaleCode = code;
                        EditorUtility.SetDirty(m_config);
                        Repaint();
                    }, m_config.defaultLocaleCode);
                }
            }
        }

        void DrawLocaleSection()
        {
            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.LocaleSectionTitle, EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                DrawLocaleSearchSection();
                EditorGUILayout.Space(4f);
                m_localeList?.DoLayoutList();
                DrawPopularLocaleButtons();
            }
        }

        void DrawLocaleSearchSection()
        {
            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.AddLocaleSearchTitle, EditorStyles.miniBoldLabel);

            EditorGUI.BeginChangeCheck();
            m_addLocaleSearch = EditorGUILayout.TextField(m_addLocaleSearch, EditorStyles.toolbarSearchField);
            if (EditorGUI.EndChangeCheck())
                RefreshAddSearchResults();

            if (m_addSearchResults.Count == 0)
                return;

            m_addSearchScroll = EditorGUILayout.BeginScrollView(
                m_addSearchScroll,
                GUILayout.MaxHeight(Mathf.Min(m_addSearchResults.Count, kAddSearchMaxResults) * 22f + 4f));

            foreach (var entry in m_addSearchResults)
            {
                if (GUILayout.Button(entry.GetPickerLabel(), EditorStyles.miniButton))
                {
                    AddLocalePreset(entry.Code);
                    m_addLocaleSearch = string.Empty;
                    RefreshAddSearchResults();
                    GUI.FocusControl(null);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        void DrawPopularLocaleButtons()
        {
            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.PopularLocalesTitle, EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                foreach (var code in SimpleAppNameLocaleConfig.DefaultLocaleCodes)
                {
                    var entry = LocaleCatalog.GetEntry(code);
                    var label = entry != null ? $"+ {entry.EnglishName}" : $"+ {code}";
                    if (GUILayout.Button(label))
                        AddLocalePreset(code);
                }
            }
        }

        void DrawAdvancedSection()
        {
            m_showAdvanced = EditorGUILayout.Foldout(m_showAdvanced, SimpleAppNameLocaleEditorL10n.AdvancedSectionTitle, true);
            if (!m_showAdvanced)
                return;

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                DrawProperty("assetRootPath");
                EditorGUILayout.ObjectField(SimpleAppNameLocaleEditorL10n.ConfigAssetField, m_config, typeof(SimpleAppNameLocaleConfig), false);
            }
        }

        void DrawActionSection()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(SimpleAppNameLocaleEditorL10n.ApplySetupButton, GUILayout.Height(kPrimaryButtonHeight)))
                    ApplySetup(showDialog: true);

                if (GUILayout.Button(SimpleAppNameLocaleEditorL10n.OpenLocalizationSettingsButton, GUILayout.Height(kPrimaryButtonHeight)))
                    SettingsService.OpenProjectSettings("Project/Localization Settings");
            }

            EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.ApplyHelp, MessageType.None);
        }

        void DrawProperty(string propertyName)
        {
            var property = m_serializedConfig.FindProperty(propertyName);
            if (property != null)
                EditorGUILayout.PropertyField(property, true);
        }

        void EnsureSerializedObject()
        {
            if (m_serializedConfig == null || m_serializedConfig.targetObject != m_config)
                RebuildSerializedObjects();
        }

        void RebuildSerializedObjects()
        {
            if (m_config == null)
                return;

            m_serializedConfig = new SerializedObject(m_config);
            var entriesProp = m_serializedConfig.FindProperty("entries");
            var languageHeader = SimpleAppNameLocaleEditorL10n.ListLanguageHeader;
            var displayNameHeader = SimpleAppNameLocaleEditorL10n.ListDisplayNameHeader;

            m_localeList = new ReorderableList(m_serializedConfig, entriesProp, true, true, true, true)
            {
                drawHeaderCallback = rect =>
                {
                    EditorGUI.LabelField(rect, languageHeader, EditorStyles.miniBoldLabel);
                    var nameRect = rect;
                    nameRect.x += rect.width * 0.52f;
                    EditorGUI.LabelField(nameRect, displayNameHeader, EditorStyles.miniBoldLabel);
                },
                drawElementCallback = (rect, index, active, focused) =>
                {
                    var element = entriesProp.GetArrayElementAtIndex(index);
                    var codeProp = element.FindPropertyRelative("localeCode");
                    var nameProp = element.FindPropertyRelative("displayName");

                    rect.y += 2f;
                    rect.height = EditorGUIUtility.singleLineHeight;

                    var codeRect = rect;
                    codeRect.width = rect.width * 0.5f;
                    var nameRect = rect;
                    nameRect.x += codeRect.width + 6f;
                    nameRect.width = rect.width - codeRect.width - 6f;

                    var pickerLabel = LocaleCatalog.GetPickerLabel(codeProp.stringValue);
                    if (EditorGUI.DropdownButton(codeRect, new GUIContent(pickerLabel), FocusType.Keyboard, EditorStyles.popup))
                    {
                        LocalePickerPopup.Show(codeRect, code =>
                        {
                            codeProp.stringValue = code;
                            m_serializedConfig.ApplyModifiedProperties();
                            Repaint();
                        }, codeProp.stringValue);
                    }

                    nameProp.stringValue = EditorGUI.TextField(nameRect, nameProp.stringValue);
                },
                onAddCallback = list =>
                {
                    entriesProp.arraySize++;
                    var element = entriesProp.GetArrayElementAtIndex(entriesProp.arraySize - 1);
                    element.FindPropertyRelative("localeCode").stringValue = "en";
                    element.FindPropertyRelative("displayName").stringValue = m_config.defaultName;
                },
                elementHeight = EditorGUIUtility.singleLineHeight + 6f
            };
        }

        void RefreshAddSearchResults()
        {
            m_addSearchResults = LocaleCatalog.Search(m_addLocaleSearch, kAddSearchMaxResults);
        }

        void AddLocalePreset(string localeCode)
        {
            if (string.IsNullOrWhiteSpace(localeCode))
                return;

            foreach (var entry in m_config.entries)
            {
                if (entry != null && entry.localeCode == localeCode)
                    return;
            }

            m_config.entries.Add(new LocaleNameEntry
            {
                localeCode = localeCode,
                displayName = m_config.defaultName
            });
            EditorUtility.SetDirty(m_config);
            RebuildSerializedObjects();
        }

        void EnsureDefaultLocaleEntries()
        {
            if (m_config == null)
                return;

            var changed = false;
            foreach (var localeCode in SimpleAppNameLocaleConfig.DefaultLocaleCodes)
            {
                var exists = false;
                foreach (var entry in m_config.entries)
                {
                    if (entry != null && entry.localeCode == localeCode)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                    continue;

                m_config.entries.Add(new LocaleNameEntry
                {
                    localeCode = localeCode,
                    displayName = m_config.defaultName
                });
                changed = true;
            }

            if (changed)
            {
                EditorUtility.SetDirty(m_config);
                AssetDatabase.SaveAssets();
            }
        }

        void ApplySetup(bool showDialog)
        {
            if (m_config == null)
                m_config = SimpleAppNameLocaleSetup.EnsureConfigAsset();

            if (m_config == null)
                return;

            m_serializedConfig?.ApplyModifiedProperties();
            EditorUtility.SetDirty(m_config);

            try
            {
                m_lastApplyMessage = SimpleAppNameLocaleSetup.Apply(m_config);
                if (showDialog)
                    EditorUtility.DisplayDialog(SimpleAppNameLocaleEditorL10n.DialogTitle, m_lastApplyMessage, SimpleAppNameLocaleEditorL10n.Ok);
                Repaint();
            }
            catch (System.SystemException ex)
            {
                m_lastApplyMessage = ex.Message;
                EditorUtility.DisplayDialog(SimpleAppNameLocaleEditorL10n.DialogTitle, ex.Message, SimpleAppNameLocaleEditorL10n.Ok);
                Debug.LogException(ex);
            }
        }
    }
}
