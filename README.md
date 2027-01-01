# Dino Brawler 2.5D

A bright, comic-book **2.5D side-scrolling beat-'em-up** inspired by *Cadillacs and Dinosaurs* with *Metal Slug*-style weapon pickups, built in **Unity 6 LTS** for **mobile (Android first, iOS second)**, monetized with **all-ages rewarded ads**.

## Design Blueprint

See [docs/game_design_blueprint.md](docs/game_design_blueprint.md) for the full design decisions, MVP vertical slice scope, Unity architecture, AdMob all-ages compliance checklist, and 4-week solo build roadmap.

## Tech Stack

- **Engine:** Unity 6 LTS (C#)
- **Render Pipeline:** URP (Universal Render Pipeline) with stylized toon/cel materials
- **Input:** Unity Input System (floating thumbstick + 3 action buttons on mobile; keyboard/gamepad in Editor)
- **Monetization:** Google AdMob (rewarded-first: `Revive` + `2x Coins`, Editor mock mode built in)
- **Target Build:** Android IL2CPP / ARM64 (offline-first, local JSON save)

## Folder Layout

```text
Assets/_Game/
├── Art/
│   ├── Characters/
│   ├── Environment/
│   └── Materials/
├── Audio/
├── Prefabs/
├── Scenes/
└── Scripts/
    ├── Core/          # SaveSystem, GameManager, AudioManager, ObjectPool
    ├── Combat/        # FighterController, Health, Hitbox, Hurtbox, Hitstop
    ├── Player/        # PlayerInputBridge, PlayerCombat, PlayerStats
    ├── Enemies/       # EnemyAI, WaveTrigger, BossController
    ├── Pickups/       # PickupItem, DestructibleProp
    ├── Camera/        # BeltScrollCamera
    ├── Monetization/  # AdManager (AdMob wrapper + Editor mock mode)
    └── UI/            # TouchControlsUI, HUDController, StageClearUI
```

## Opening in Unity

1. Open **Unity Hub** and create or open a **Unity 6 LTS (URP)** project pointing to this repo root.
2. Ensure the **Input System** package is installed via Package Manager.
3. All game scripts live under `Assets/_Game/Scripts/`.
