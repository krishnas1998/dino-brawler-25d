# 2.5D Arcade Beat-'Em-Up — Game Design & Technical Blueprint

> **High Concept:** A bright, comic-book **2.5D side-scrolling beat-'em-up** inspired by *Cadillacs and Dinosaurs* with *Metal Slug*-style weapon pickups, built solo in **Unity 6 LTS** for **mobile (Android first, iOS second)**, monetized with **all-ages rewarded ads**.

---

## 1. Locked Decisions Summary

| Area | Decision |
| :--- | :--- |
| **Platform** | Mobile landscape (Android first → iOS second), 2–5 min stages |
| **Engine & Stack** | Unity 6 LTS (C#), URP, New Input System, Android IL2CPP / ARM64 |
| **Genre** | 2.5D belt-scroller beat-'em-up (X-Z walkable lane, Y jump) |
| **Art Pipeline** | Stylized low-poly 3D characters & environments with toon/cel shading |
| **Theme & Rating** | Colorful comic-book dino-punk city; all-ages friendly (no blood/gore) |
| **Controls** | Floating left thumbstick + 3 right buttons (`Attack`, `Jump`, `Special`) |
| **Monetization** | Google AdMob, **rewarded-first** (`Revive` + `2× Coins`), zero mid-fight popups |
| **Progression** | Light coin-based upgrades (`HP`, `Attack`, `Special`) between stages |
| **Connectivity** | 100% offline-first single-player, local JSON save |
| **Compliance** | All-ages / Google Play Families-safe ad rating (`G`/`PG`), no personal data collection |

---

## 2. Core Gameplay Loop

```mermaid
flowchart LR
    A["Main Menu / Upgrade"] --> B["Enter Zone"]
    B --> C["Fight Wave + Smash Props"]
    C --> D["Pick Up Coins / Food / Blaster"]
    D -->|"Next Zone"| C
    C -->|"Zone 3 Cleared"| E["Boss Arena"]
    E -->|"KO"| F{"Rewarded Ad: Continue?"}
    F -->|"Yes"| E
    F -->|"No"| G["Summary / Coins"]
    E -->|"Victory"| H["Stage Clear (2x Coins Ad)"]
    H --> A
    G --> A
```

### Controls & Accessibility
- **Left Floating Thumbstick:** 8-way movement across the constrained X-Z belt lane.
- **Attack:** Tap for auto-chained 3-hit melee combo (fires blaster automatically when ammo > 0).
- **Jump:** Vertical leap; pressing `Attack` mid-air triggers a diving jump kick.
- **Special:** Area-of-effect comic shockwave when the Special meter is full (invincibility frames during cast).
- **Auto-Pickup:** Walking over coins, snacks, or weapon crates collects them instantly—no extra button needed.

---

## 3. MVP Vertical Slice Scope (v1.0)

Build **one tight, fun, complete stage** before adding more stages or heroes.

- **Playable Hero (1):** 3-hit melee combo, jump kick, 1 meter-based special move.
- **Stage Structure (1 Stage, ~2–3 min):**
  - 3 scrolling street encounter zones (camera locks during wave, "GO →" arrow unlocks next zone).
  - 1 Boss Arena at the end.
- **Enemies (3 + 1 Boss):**
  1. *Street Thug* — basic melee brawler (telegraphed punch).
  2. *Raptor Dasher* — fast dino that pauses, flashes, then lunges across the lane.
  3. *Heavy Brute* — high HP, slow heavy slam (needs hit-and-run or special).
  4. *Stage Boss* — larger mech-dino hybrid with 2 readable attack patterns (charge + ground stomp).
- **Pickups (2 + Coins):**
  - *Blaster Crate* — temporary *Metal Slug*-style ranged weapon with limited ammo (e.g., 12 shots).
  - *Arcade Snack* — instant HP restore.
  - *Coins* — currency dropped by enemies and smashable props.
- **Interactive Props:** Smashable wooden crates & oil drums (no realistic fire/gore—comic puffs & confetti sparks).

### Mandatory Combat "Juice" (Day-1 Feel)
- **Hitstop:** 30–50 ms brief freeze on heavy hits / finishers.
- **Hit-Flash & Knockback:** Instant white/yellow material flash + pushback on enemy impact.
- **Screen Shake:** Subtle damped camera impulse on heavy combos, crate smashes, and boss slams.
- **Shadow Blob:** Crisp dark circle directly under every jumping character so Z-depth stays readable.

---

## 4. Unity Technical Architecture

### Folder Structure
```text
Assets/
├── _Game/
│   ├── Art/
│   │   ├── Characters/       # Stylized 3D rigs + Mixamo animations
│   │   ├── Environment/      # Street tiles, smashable props, skyline
│   │   └── Materials/        # Simple URP Toon/Cel materials
│   ├── Audio/                # Punch SFX, coin chime, comic boom, BGM
│   ├── Prefabs/              # Hero, enemies, pickups, VFX, UI buttons
│   ├── Scenes/
│   │   ├── Boot.unity        # Init save, audio, AdMob SDK
│   │   ├── MainMenu.unity    # Play + Coin Upgrades (HP / ATK / SPC)
│   │   └── Stage_01.unity    # 3 encounter zones + Boss arena
│   └── Scripts/
│       ├── Core/             # GameManager, SaveSystem, AudioManager, ObjectPool
│       ├── Combat/           # FighterController, Health, Hitbox, Hurtbox, Hitstop
│       ├── Player/           # PlayerInputBridge, PlayerCombat, PlayerStats
│       ├── Enemies/          # EnemyAI, WaveTrigger, BossController
│       ├── Pickups/          # PickupItem, DestructibleProp
│       ├── Camera/           # BeltScrollCamera (lock/unlock + shake)
│       ├── Monetization/     # AdManager (AdMob rewarded wrapper + mock mode)
│       └── UI/               # TouchControlsUI, HUDController, StageClearUI
```

### Core C# Responsibilities
- **`BeltScrollCamera`**: Follows player on `X` between zone bounds, locks on `WaveTrigger`, shakes on impulse, shows `"GO →"` when wave clears.
- **`Hitbox` / `Hurtbox`**: Simple Z-depth tolerance check (e.g., `|attacker.z - target.z| <= 0.75f`) so attacks feel generous and arcade-accurate on a 2.5D plane.
- **`SaveSystem`**: Writes/reads a single JSON file at `Application.persistentDataPath/save.json` containing:
  ```json
  {
    "coins": 0,
    "hpLevel": 1,
    "attackLevel": 1,
    "specialLevel": 1,
    "highestStage": 1,
    "soundEnabled": true
  }
  ```
- **`AdManager`**: Thin wrapper around Google Mobile Ads SDK with a built-in **Editor Mock Mode** so you can test `Revive` and `2× Coins` flows in the Unity Editor without waiting for live ads.

---

## 5. Monetization & All-Ages Compliance

### Ad Placements (MVP)
| Placement | Type | Trigger | Limit |
| :--- | :--- | :--- | :--- |
| **Continue / Revive** | Rewarded Video | Player KO'd | 1 per run (full HP + brief invincibility) |
| **2× Coins** | Rewarded Video | Stage Clear / Summary | 1 per stage finish |

### Play Store Families / All-Ages Checklist
- Set AdMob `MaxAdContentRating` to **`G`** (or `PG` max).
- Configure **non-personalized ads** (`npa=1`) / child-directed treatment appropriately if targeting children in the Families program.
- Use **Google UMP** consent form only where legally required; keep zero custom login or personal data collection.
- Always show an obvious **`Skip / No Thanks`** button next to every rewarded ad prompt.

---

## 6. 4-Week Solo Build Roadmap

- **Week 1 — Greybox & Combat Feel**
  - Create Unity 6 URP project, lock X-Z movement plane, add `Input System` (keyboard + touch mock).
  - Build capsule/placeholder hero & enemy with `Hitbox`/`Hurtbox`, 3-hit combo, jump kick, knockback, hit-flash, and hitstop.
- **Week 2 — Stage Loop & Pickups**
  - Add `BeltScrollCamera`, 3 `WaveTrigger` zones + Boss Arena, and 3 enemy behaviors + 1 boss.
  - Add smashable crates, Coins, Snack heal, Blaster pickup, and HUD (HP bar, Special meter, Coin counter).
- **Week 3 — Visuals, Audio & Progression**
  - Swap placeholders for stylized 3D models + Mixamo animations + simple toon shader.
  - Wire `SaveSystem`, `MainMenu` with HP/ATK/SPC upgrades, punchy SFX, and mobile touch layout tuning.
- **Week 4 — Ads, Polish & Android Test Build**
  - Integrate Google AdMob SDK (test IDs first!) for `Revive` and `2× Coins`.
  - Build ARM64 APK, playtest on a real mid-range Android phone, tune framerate (target steady 60 FPS) and hitbox forgiveness.
