using UnityEditor;

namespace SimpleAppNameLocale.Editor
{
    public enum SimpleAppNameLocaleEditorLanguage
    {
        En = 0,
        Ko = 1,
        Zh = 2
    }

    public static class SimpleAppNameLocaleEditorL10n
    {
        const string PrefsKey = "SimpleAppNameLocale.EditorLanguage";

        public static SimpleAppNameLocaleEditorLanguage Current
        {
            get => (SimpleAppNameLocaleEditorLanguage)EditorPrefs.GetInt(PrefsKey, (int)SimpleAppNameLocaleEditorLanguage.En);
            set => EditorPrefs.SetInt(PrefsKey, (int)value);
        }

        public static string DialogTitle => "SimpleAppNameLocale";
        public static string Ok => T("OK", "확인", "确定");

        public static string HeaderHelp => T(
            "Configure the home-screen app name per locale (Android label / iOS CFBundleDisplayName).\nLocales are not limited to four. Search by English name to add or change locales.",
            "홈 화면 앱 이름(Android label / iOS CFBundleDisplayName)을 locale별로 설정합니다.\n언어는 4개로 고정되지 않습니다. 영문 검색으로 locale을 추가/변경할 수 있습니다.",
            "按 locale 设置主屏幕应用名称（Android label / iOS CFBundleDisplayName）。\n语言数量不受限制，可通过英文搜索添加或更改 locale。");

        public static string EditorLanguageLabel => T("Editor UI", "에디터 UI", "编辑器界面");
        public static string StatusTitle => T("Status", "현재 상태", "当前状态");
        public static string None => T("None", "없음", "无");
        public static string Connected => T("Connected", "연결됨", "已连接");
        public static string NotConnected => T("Not connected", "미연결", "未连接");
        public static string StatusProductName => T("Unity Product Name", "Unity Product Name", "Unity Product Name");
        public static string StatusConfigAsset => T("Config Asset", "Config Asset", "Config Asset");
        public static string StatusLocalizationSettings => T("Localization Settings", "Localization Settings", "Localization Settings");
        public static string StatusStringTable => T("String Table (AppInfo)", "String Table (AppInfo)", "String Table (AppInfo)");
        public static string StatusAndroidAppInfo => T("Android App Info", "Android App Info", "Android App Info");
        public static string StatusAppleAppInfo => T("Apple App Info", "Apple App Info", "Apple App Info");
        public static string StatusLocaleCount => T("Registered Locales", "등록 Locale 수", "已注册 Locale 数");

        public static string ConfigCreateFailed => T(
            "Could not create the Config Asset automatically. Use the button below to retry.",
            "Config Asset을 자동 생성하지 못했습니다. 아래 버튼으로 다시 시도하세요.",
            "无法自动创建 Config Asset。请使用下方按钮重试。");

        public static string CreateConfigButton => T("Create Config", "Config 자동 생성", "自动创建 Config");

        public static string DefaultSectionTitle => T("Defaults", "기본 설정", "默认设置");
        public static string DefaultNameLabel => T("Default Name", "Default Name", "Default Name");
        public static string DefaultLocaleLabel => T("Default Locale Code", "Default Locale Code", "Default Locale Code");
        public static string DefaultHelp => T(
            "Default Name = fallback when no locale matches\nDefault Locale = fallback locale (searchable picker)",
            "Default Name = locale 매칭 실패 시 fallback 이름\nDefault Locale = fallback 기준 locale (검색으로 선택 가능)",
            "Default Name = 无匹配 locale 时的 fallback 名称\nDefault Locale = fallback locale（可搜索选择）");

        public static string UseProductNameButton => T("Use Product Name", "Product Name에서 가져오기", "使用 Product Name");
        public static string PingConfigButton => T("Ping Config Asset", "Config Asset 선택", "定位 Config Asset");

        public static string LocaleSectionTitle => T("App names by locale", "Locale별 앱 이름", "按 Locale 的应用名称");
        public static string AddLocaleSearchTitle => T("Add locale (English search / autocomplete)", "언어 추가 (영문 검색 / 자동완성)", "添加语言（英文搜索 / 自动完成）");
        public static string PopularLocalesTitle => T("Popular locales", "자주 쓰는 locale", "常用 locale");
        public static string ListLanguageHeader => T("Language", "Language", "Language");
        public static string ListDisplayNameHeader => T("Display Name", "Display Name", "Display Name");

        public static string AdvancedSectionTitle => T("Advanced", "고급 설정", "高级设置");
        public static string ConfigAssetField => T("Config Asset", "Config Asset", "Config Asset");

        public static string ApplySetupButton => T("Apply Setup", "Apply Setup", "Apply Setup");
        public static string OpenLocalizationSettingsButton => T("Open Localization Settings", "Localization Settings 열기", "打开 Localization Settings");
        public static string ApplyHelp => T(
            "Apply Setup updates Locales, String Table, AppInfo Metadata, ProjectLocale, and Product Name in one step.",
            "Apply Setup: Locale/StringTable/AppInfo Metadata/ProjectLocale/ProductName을 한 번에 갱신합니다.",
            "Apply Setup 会一次性更新 Locale、String Table、AppInfo Metadata、ProjectLocale 和 Product Name。");

        public static string PickerTitle => T("Language / Country Search", "Language / Country Search", "Language / Country Search");
        public static string PickerHelp => T(
            "Search in English. Examples: Korea, Japan, Taiwan, French, Brazil",
            "영문으로 검색하세요. 예: Korea, Japan, Taiwan, French, Brazil",
            "请用英文搜索。例如：Korea、Japan、Taiwan、French、Brazil");

        public static string PickerNoResults => T(
            "No results. Try another keyword.",
            "검색 결과가 없습니다. 다른 키워드를 입력하세요.",
            "没有搜索结果。请尝试其他关键词。");

        public static string ErrorDefaultNameEmpty => T(
            "Default Name is empty.",
            "Default Name이 비어 있습니다.",
            "Default Name 为空。");

        public static string ErrorDefaultLocaleCodeEmpty => T(
            "Default Locale Code is empty.",
            "Default Locale Code가 비어 있습니다.",
            "Default Locale Code 为空。");

        public static string ErrorStringTableFailed(string localeCode) => T(
            $"Failed to create StringTable: {localeCode}",
            $"StringTable 생성 실패: {localeCode}",
            $"StringTable 创建失败: {localeCode}");

        public static string ApplySuccess(string assetRoot, string defaultLocale, int localeCount) => T(
            $"SimpleAppNameLocale applied\n- Settings: {assetRoot}/Localization Settings.asset\n- String Table: AppInfo/app_display_name\n- Default Locale: {defaultLocale}\n- Locales: {localeCount}",
            $"SimpleAppNameLocale 적용 완료\n- Settings: {assetRoot}/Localization Settings.asset\n- String Table: AppInfo/app_display_name\n- Default Locale: {defaultLocale}\n- Locales: {localeCount}",
            $"SimpleAppNameLocale 应用完成\n- Settings: {assetRoot}/Localization Settings.asset\n- String Table: AppInfo/app_display_name\n- Default Locale: {defaultLocale}\n- Locales: {localeCount}");

        static string T(string en, string ko, string zh)
        {
            switch (Current)
            {
                case SimpleAppNameLocaleEditorLanguage.Ko:
                    return ko;
                case SimpleAppNameLocaleEditorLanguage.Zh:
                    return zh;
                default:
                    return en;
            }
        }
    }
}
