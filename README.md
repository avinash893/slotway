# Slotway — Unity 2D Slot Machine

A playable 3-reel 2D slot machine game built in **Unity 6 (6000.7.0f1)** with smooth coroutine-driven reel animations, weighted RNG outcomes, payout evaluation, a retro arcade Main Menu, and custom sound effects + looping background music.

---

## Live Links (GitHub Pages)

- **Playable WebGL Game:** https://avinash893.github.io/slotway/game/
- **Interactive Script Explorer:** https://avinash893.github.io/slotway/

---

## Game Overview

- **Core Gameplay**: Place a bet (`5`–`100` credits in `±5` steps), pull the slot machine lever or click **SPIN**, and match all 3 reels on a symbol to win.
- **Symbols & Paytable**:
  - **Cherry** — Weight `40` | `3×` Bet
  - **Triple BAR** — Weight `30` | `5×` Bet
  - **Golden Bell** — Weight `20` | `10×` Bet
  - **Lucky 7 (Jackpot)** — Weight `10` | `25×` Bet
- **UI & Audio**:
  - Main Menu screen with **Play**, **Paytable**, and **Sound On/Off** controls.
  - Real-time **Credits**, **Bet**, and **Win/Jackpot** status HUD plus an **Out-of-Credits Refill** popup.
  - Custom ElevenLabs SFX (spin, reel lock, button tap, win, jackpot) and a looping casino lounge BGM track.

---

## Instructions to Run WebGL Build

The prebuilt WebGL export is located in `Build/WebGL/`.

Because browsers block `file://` WebGL/WASM loading due to CORS, serve the folder over a local HTTP server:

### Option 1 — Python
```bash
cd Build/WebGL
python -m http.server 8080
```
Open `http://localhost:8080` in your browser.

### Option 2 — Node.js (`npx serve`)
```bash
npx serve Build/WebGL -p 8080
```
Open `http://localhost:8080` in your browser.

*(Note: Click **PLAY** on the Main Menu to unlock browser audio playback.)*

---

## Bonus Features

- **Weighted Probability & Jackpot Tier**: Rarity-weighted RNG (`SlotRNG`) balances frequent low wins against rare `Lucky 7` jackpots (`25×` bet).
- **Tactile Reel Physics**: Masked 5-slot reel strips (`RectMask2D`) with staggered stop timings (`1.0s`, `1.4s`, `1.8s`), cubic ease-out deceleration, and mechanical overshoot-bounce settling.
- **Dual Spin Controls**: Trigger spins via either the **SPIN** button or clicking the physical **Slot Lever** (animated up/down sprite swap).
- **Main Menu, Paytable & Credit Refill Modal**: In-game paytable viewer, global audio mute toggle, and automatic credit refill prompt when credits drop below the minimum bet.

---

## Thought Process & Architecture

The codebase follows **Component + Event-Driven OOP (SOLID)** without heavy Singletons, separating pure C# simulation logic from Unity presentation:

| Script | Responsibility |
| :--- | :--- |
| `Assets/Scripts/SymbolData.cs` | `SymbolType` enum and serializable symbol config (sprite, RNG weight, payout multiplier). |
| `Assets/Scripts/SlotRNG.cs` | Plain C# cumulative-weight random generator for fair, independent per-reel rolls. |
| `Assets/Scripts/PayoutEvaluator.cs` | Plain C# win-condition and payout calculator returning immutable `PayoutResult` values. |
| `Assets/Scripts/PlayerWallet.cs` | Manages credits and clamped bet steps; emits `OnCreditsChanged` and `OnBetChanged`. |
| `Assets/Scripts/ReelController.cs` | Animates a masked 5-slot symbol strip with zero-drift wrapping, ease-out, and bounce settle; emits `OnReelStopped`. |
| `Assets/Scripts/SlotMachineController.cs` | Orchestrates spin validation, RNG rolls, staggered reel starts, payout evaluation, and gameplay SFX. |
| `Assets/Scripts/SlotUIManager.cs` | Subscribes to wallet and machine events to drive HUD labels, lever animation, Main Menu, popups, BGM, and button click SFX. |

### Project Structure
- `Assets/Scripts/` — Core C# gameplay & UI scripts
- `Assets/Prefabs/` — Reusable `Reel.prefab`
- `Assets/Scenes/` — `SampleScene.unity`
- `Assets/UI/` — Sliced sprites, symbols, and Main Menu banner
- `Assets/Sounds/` — Spin, reel-stop, button, win, jackpot SFX, and looping BGM
- `Build/WebGL/` — Ready-to-serve WebGL build
