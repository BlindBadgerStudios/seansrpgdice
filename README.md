# Sean's RPG Dice Roller

A lightweight, portable Windows Forms dice roller for tabletop RPGs (D&D, Anima, and other dice-based systems).

**Requires:** Windows with .NET Framework 4.8 (built into Windows 10/11).

---

## Features

- **Quick Roll Bar:** One-click buttons right below the menu bar for the seven standard RPG dice: `1d4`, `1d6`, `1d8`, `1d10`, `1d12`, `1d20`, and `1d100`.
- **Full Math & Order of Operations:** Supports `+`, `-`, `*`, `/`, `%`, decimals, parentheses, and implicit multiplication (e.g. `100/(2d6+2)`, `2(1d8+3)`).
- **Dice Modifiers:**
  - **Reroll (`rN`):** Reroll values `N` and lower (e.g. `1d6r1` rolls `2..6`, `2d6r2` rolls `3..6` for Brutal weapons).
  - **Keep Highest (`khN`):** Roll multiple dice and keep the highest `N`, showing kept and dropped rolls & totals (e.g. `4d6kh3` -> `[4,3,5/2] -> 12/2`, or `4d6kh3+2` -> `[4,3,5/2] -> 12+2 = 14`).
  - **Keep Lowest (`klN`):** Roll multiple dice and keep the lowest `N` (e.g. `4d10kl2` -> `[6,5/8,7] -> 11/15`).
  - **Drop Lowest (`dN`):** Drop the lowest `N` dice (e.g. `4d6d1`).
  - **Open Rolls (`o`):** Anima-style exploding `1d100` rolls (rolls above 89 explode and add together, with the threshold increasing by +1 on each successive roll). Can also be toggled globally under **Campaign Options -> Open Rolls**.
  - Modifiers are case-insensitive and can be combined (e.g. `4d6r1kh3+2`).
- **Roll Comments (`#`):** Add `#` followed by a note to label what a roll is for (e.g. `1d20+5 # Perception check`). Works for typed formulas, saved presets, and standalone comment lines (`# Round 2`).
- **Editable Roll History (Inline Notes):** Click directly inside the Roll History box to type freeform session notes, character HP, or headings. New rolls append cleanly at the bottom without overwriting your notes.
- **Saved Presets & Variables:**
  - Save any formula or stat with `=` (e.g. `cha = 4` or `atk = 1d20+cha # Rapier attack`).
  - Reference saved variables inside other formulas (e.g. `1d20+cha`).
  - **One-Click Presets:** Toggle **One-click roll presets** (checkbox above the presets list or **Campaign Options -> One-Click Presets**) to roll saved presets with a single click instead of double-clicking.
  - Right-click any preset to **Roll Now**, **Load into Input**, or **Delete Preset**.
- **Highlighting Options (Campaign Options):**
  - **Highlight Crit Success/Failure:** Tints Natural 20s and exploding open rolls green, and Natural 1s / open-roll fumbles (1-3) red.
  - **Highlight High/Low Rolls:** Highlights the highest (green) and lowest (red) individual die results when rolling multiple dice at once.
- **Hard Reset:** One-click **Hard Reset** button on the toolbar (and **File -> Hard Reset...**) clears roll history, saved presets, and input, and restores default options (with confirmation so you don't accidentally wipe a session).
- **Save & Load Text Files:** Export or import your Roll History (including inline notes) and Saved Formulas as plain `.txt` files via **File -> Save...** and **File -> Load...**.
- **Formula History Recall:** Press **Up** / **Down** in the formula input box to cycle through previous rolls.

---

## Building & Testing

- **Windows Build (.NET Framework 4.8):** Open `SeansRPGDice.sln` in Visual Studio or run:
  ```powershell
  msbuild SeansRPGDice.sln /p:Configuration=Release
  ```
  The portable executable is built to `bin\Release\DiceRoller.exe`.
- **Unit Tests (.NET 10):**
  ```bash
  dotnet test SeansRPGDice.Tests/SeansRPGDice.Tests.csproj
  ```

---

## Credits & Thanks

Created by **Sean Wells** and **Thomas Wild**, with extra thanks to **Aaron Biegalski** and **Trevor Hoagland**.

A huge thank-you to **Maurice** and **Svona** for their thoughtful feedback, bug reports, and feature requests (the quick-roll bar, `#` roll comments, `kh`/`kl` keep syntax, high/low highlighting, one-click presets, editable roll log, hard reset, and expanded documentation) — and a sincere apology for the long delay in getting around to implementing them!
