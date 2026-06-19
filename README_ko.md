# SimpleAppNameLocale

Unity Localization의 Android/iOS **App Info**를 자동 연결하는 Editor 전용 UPM 패키지입니다.

디바이스 언어에 맞는 **홈 화면 앱 이름**을 locale별로 설정합니다.  
(Bundle ID / 패키지명은 변경하지 않습니다.)

**언어:** [English](README.md) | 한국어 | [中文](README_zh.md)

---

## Requirements

- Unity **2021.3** 이상 (Unity 6 테스트됨)
- [`com.unity.localization`](https://docs.unity3d.com/Packages/com.unity.localization@1.5/manual/index.html) **1.5.x**
  - UPM dependency로 **자동 설치**됩니다.

---

## Install

`Packages/manifest.json`의 `dependencies`에 추가:

```json
{
  "dependencies": {
    "com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git"
  }
}
```

버전 고정:

```json
"com.simpleapplocale": "https://github.com/JayWuu-da/SimpleAppNameLocale.git#v1.1.0"
```

Unity Package Manager resolve 후 **`Tools > SimpleAppNameLocale`** 메뉴를 엽니다.

> GitHub repo **루트**에 `package.json`이 있어야 합니다.

---

## Usage

1. **`Tools > SimpleAppNameLocale`** 열기
2. Config Asset **자동 생성** (`Assets/SimpleAppNameLocale/SimpleAppNameLocaleConfig.asset`)
3. **Default Name** / locale별 **Display Name** 입력
4. **`Apply Setup`** 클릭
5. Android / iOS 빌드

### 에디터 UI 언어

도구 창은 기본 **English**입니다. 상단 **Editor UI** 토글에서 **한국어** / **中文**으로 전환할 수 있습니다.

### 기본 locale preset

| Code | Language |
|------|----------|
| `ko` | Korean |
| `en` | English |
| `ja` | Japanese |
| `zh-TW` | Chinese (Traditional) |

추가 locale은 **영문 검색**으로 선택 (`Korea`, `Taiwan`, `France`, `Brazil` 등).

매칭 locale이 없으면 **Default Name**이 fallback으로 사용됩니다.

---

## Apply Setup이 생성하는 것

- `Assets/SimpleAppNameLocale/Localization Settings.asset`
- `Assets/SimpleAppNameLocale/Locales/*.asset`
- `Assets/SimpleAppNameLocale/StringTables/AppInfo` (`app_display_name`)
- Localization Metadata
  - Android App Info → `DisplayName` (`android:label`)
  - Apple App Info → `DisplayName`, `ShortName` (`CFBundleDisplayName`)

---

## Notes

- **인게임 텍스트 로컬라이징**은 범위 밖입니다. **런처 앱 이름**만 처리합니다.
- **스토어 listing 이름**은 Play Console / App Store Connect에서 별도 관리합니다.
- 앱 이름 변경 후 기기에서 안 바뀌면 재설치 또는 런처 캐시 초기화가 필요할 수 있습니다.

---

## License

MIT — [LICENSE](LICENSE) 참고
