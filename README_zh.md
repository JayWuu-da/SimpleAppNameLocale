# SimpleAppNameLocale

自动连接 Unity Localization **Android/iOS App Info** 的 Editor 专用 UPM 包。

按 locale 设置 **主屏幕应用显示名称**。  
**不会**修改 Bundle ID / 包名。

**语言:** [English](README.md) | [한국어](README_ko.md) | 中文

---

## 要求

- Unity **2021.3** 或更高版本（已测试 Unity 6）
- [`com.unity.localization`](https://docs.unity3d.com/Packages/com.unity.localization@1.5/manual/index.html) **1.5.x**
  - 通过本包的 UPM 依赖 **自动安装**。

---

## 安装

在 `Packages/manifest.json` 中添加：

```json
{
  "dependencies": {
    "com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git"
  }
}
```

固定版本：

```json
"com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git#v1.1.0"
```

Unity Package Manager 解析完成后，打开 **`Tools > SimpleAppNameLocale`**。

> `package.json` 必须在 **仓库根目录**，不要放在 `Packages/com.simpleapplocale/` 子目录下。

---

## 使用方法

1. 打开 **`Tools > SimpleAppNameLocale`**
2. Config Asset **自动创建**（`Assets/SimpleAppNameLocale/SimpleAppNameLocaleConfig.asset`）
3. 设置 **Default Name** 和各 locale 的 **Display Name**
4. 点击 **`Apply Setup`**
5. 构建 Android / iOS

### 编辑器 UI 语言

工具窗口默认 **English**。可通过顶部 **Editor UI** 切换为 **한국어** 或 **中文**。

### 默认 locale 预设

| Code | Language |
|------|----------|
| `ko` | Korean |
| `en` | English |
| `ja` | Japanese |
| `zh-TW` | Chinese (Traditional) |

可通过 **英文搜索** 添加更多 locale（如 `Korea`、`Taiwan`、`France`、`Brazil`）。

无匹配 locale 时使用 **Default Name** 作为 fallback。

---

## Apply Setup 会创建

- `Assets/SimpleAppNameLocale/Localization Settings.asset`
- `Assets/SimpleAppNameLocale/Locales/*.asset`
- `Assets/SimpleAppNameLocale/StringTables/AppInfo`（`app_display_name`）
- Localization Metadata
  - Android App Info → `DisplayName`（`android:label`）
  - Apple App Info → `DisplayName`、`ShortName`（`CFBundleDisplayName`）

---

## 说明

- **游戏内文本本地化**不在本包范围内，仅处理 **启动器应用名称**。
- **商店 listing 名称**需在 Play Console / App Store Connect 单独管理。
- 修改应用名称后，可能需要重新安装或清除启动器缓存才能在设备上看到更新。

---

## 许可证

MIT — 见 [LICENSE](LICENSE)
