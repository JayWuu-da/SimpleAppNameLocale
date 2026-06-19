# SimpleAppNameLocale

Editor-only UPM package that auto-wires Unity Localization **Android/iOS App Info** for locale-specific **home-screen app display names**.

Bundle ID / package name is **not** changed.

**Languages:** English | [한국어](README_ko.md) | [中文](README_zh.md)

---

## Requirements

- Unity **2021.3** or newer (Unity 6 tested)
- [`com.unity.localization`](https://docs.unity3d.com/Packages/com.unity.localization@1.5/manual/index.html) **1.5.x**
  - Installed automatically via this package's UPM dependency.

---

## Install

Add to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git"
  }
}
```

Pin a version:

```json
"com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git#v1.1.0"
```

After Unity Package Manager resolves, open **`Tools > SimpleAppNameLocale`**.

> `package.json` must be at the **repo root**, not nested under `Packages/com.simpleapplocale/`.

---

## Usage

1. Open **`Tools > SimpleAppNameLocale`**
2. Config Asset is **created automatically** (`Assets/SimpleAppNameLocale/SimpleAppNameLocaleConfig.asset`)
3. Set **Default Name** and per-locale **Display Name**
4. Click **`Apply Setup`**
5. Build for Android / iOS

### Editor UI language

The tool window defaults to **English**. Use the **Editor UI** toggle to switch to **한국어** or **中文**.

### Default locale presets

| Code | Language |
|------|----------|
| `ko` | Korean |
| `en` | English |
| `ja` | Japanese |
| `zh-TW` | Chinese (Traditional) |

Add more locales via **English search** (e.g. `Korea`, `Taiwan`, `France`, `Brazil`).

If no locale matches, **Default Name** is used as fallback.

---

## What Apply Setup creates

- `Assets/SimpleAppNameLocale/Localization Settings.asset`
- `Assets/SimpleAppNameLocale/Locales/*.asset`
- `Assets/SimpleAppNameLocale/StringTables/AppInfo` (`app_display_name`)
- Localization Metadata
  - Android App Info → `DisplayName` (`android:label`)
  - Apple App Info → `DisplayName`, `ShortName` (`CFBundleDisplayName`)

---

## Notes

- **In-game text localization** is out of scope. Only the **launcher app name** is handled.
- **Store listing names** are managed separately in Play Console / App Store Connect.
- After changing the app name, reinstall or clear launcher cache to see updates on device.

---

## Publish to GitHub (maintainers)

1. Create a public repo (e.g. `SimpleAppNameLocale`)
2. Copy **this folder contents** to the repo root
3. Commit, push, and tag:

```bash
git tag v1.1.0
git push origin v1.1.0
```

4. GitHub: https://github.com/JayWuu-da/SimpleAppNameLocale

---

## License

MIT — see [LICENSE](LICENSE)
