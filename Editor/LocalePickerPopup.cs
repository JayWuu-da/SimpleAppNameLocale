using System;
using UnityEditor;
using UnityEngine;

namespace SimpleAppNameLocale.Editor
{
    public sealed class LocalePickerPopup : PopupWindowContent
    {
        string m_search = string.Empty;
        readonly Action<string> m_onSelect;
        Vector2 m_scroll;

        public LocalePickerPopup(Action<string> onSelect, string initialSearch)
        {
            m_onSelect = onSelect;
            m_search = initialSearch ?? string.Empty;
        }

        public override Vector2 GetWindowSize()
        {
            return new Vector2(360f, 320f);
        }

        public override void OnGUI(Rect rect)
        {
            EditorGUILayout.LabelField(SimpleAppNameLocaleEditorL10n.PickerTitle, EditorStyles.miniBoldLabel);
            EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.PickerHelp, MessageType.None);

            GUI.SetNextControlName("LocalePickerSearch");
            m_search = EditorGUILayout.TextField(m_search, EditorStyles.toolbarSearchField);

            var results = LocaleCatalog.Search(m_search, 40);
            m_scroll = EditorGUILayout.BeginScrollView(m_scroll);
            foreach (var entry in results)
            {
                if (GUILayout.Button(entry.GetPickerLabel(), EditorStyles.miniButton))
                {
                    m_onSelect?.Invoke(entry.Code);
                    editorWindow.Close();
                }
            }
            EditorGUILayout.EndScrollView();

            if (results.Count == 0)
                EditorGUILayout.HelpBox(SimpleAppNameLocaleEditorL10n.PickerNoResults, MessageType.Info);
        }

        public static void Show(Rect activatorRect, Action<string> onSelect, string initialSearch = "")
        {
            PopupWindow.Show(activatorRect, new LocalePickerPopup(onSelect, initialSearch));
        }
    }
}
