# Android ARM64 Build & AdMob All-Ages Checklist

## 1. Unity 6 LTS Project Setup
- **Render Pipeline:** URP (Universal Render Pipeline) — mobile quality preset, MSAA off or 2x.
- **Target Architecture:** `Project Settings > Player > Android > Other Settings`
  - Scripting Backend: **IL2CPP**
  - Target Architectures: **ARM64** (required by Google Play)
  - Minimum API Level: **Android 7.0 (API 24)+**
  - Orientation: **Landscape Left / Auto Rotation (Landscape only)**
- **Input System:** Active Input Handling set to **Input System Package (New)**.

## 2. Google AdMob Setup (Rewarded-First)
1. Import the **Google Mobile Ads Unity Plugin** (`.unitypackage`).
2. Add your **AdMob App ID** under `Assets > Google Mobile Ads > Settings`.
3. Add scripting define symbol `ADMOB_SDK_INSTALLED` in `Player Settings > Other Settings > Scripting Define Symbols`.
4. Keep **Google test ad unit IDs** (`ca-app-pub-3940256099942544/5224354917`) during development and internal testing.
5. Swap in production Rewarded Ad Unit IDs on `AdManager` only right before closed testing / Play Store release.

## 3. All-Ages / Play Store Families Compliance
- `AdManager` sets:
  - `MaxAdContentRating = MaxAdContentRating.G`
  - `TagForChildDirectedTreatment = True`
  - `npa=1` (non-personalized ads only)
- Every rewarded ad prompt in `StageClearUI` includes an obvious **Skip / No Thanks** button.
- Zero mid-combat popups or interstitials.
- Zero custom login, accounts, or personal data collection (local JSON save only).

## 4. Device Playtest Pass (Target: 60 FPS)
- Build a Development APK (`ARM64`) and test on a mid-range Android phone.
- Verify:
  - Floating thumbstick + Attack / Jump / Special buttons feel responsive in landscape.
  - Hitstop, hit-flash, knockback, and screen shake feel punchy without dropping frames.
  - Shadow blobs stay readable beneath jumping fighters.
  - Rewarded ad mock flow (`Revive` + `2x Coins`) and coin upgrades persist across app restarts.
