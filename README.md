# DnDRoller

Small dice roller for Dungeons & Dragons
Type a damage formula, and DnDRoller rolls the dice and shows the total per damage type.
3D Dices in a virtual tray.
Webcam support for online TTRPG games.

## Requirements

- Windows
- Microsoft Edge WebView2 Runtime, for the 3D dice (already installed on Windows 10/11)
- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- Optional: Visual Studio 2026 or VS Code with C# Dev Kit (solution `DnDRoller.sln` at the root)

## Build and run

```powershell
dotnet build
dotnet run --project src/DnDRoller
```

Or open `DnDRoller.sln` in Visual Studio, or the folder in VS Code, and press F5.

### Release in a single .exe

```powershell
dotnet publish src/DnDRoller -p:PublishProfile=SingleFile
```

Creates `publish/DnDRoller.exe` (about 55 MB): one file to copy, nothing to install. The .NET runtime is included; only the WebView2 Runtime is needed, already present on Windows 10/11. On start-up, the 3D dice page is written to `%LocalAppData%\DnDRoller\wwwroot`.

## Usage

1. Type a formula in the top box, for example:

   ```
   (1d8 + 12) Radiant + 3d6 Force + 1d6 Radiant + 7 Bludgeoning
   ```

2. Check if needed:
   - **Critical hit**: doubles the rolled dice (not the fixed bonuses). Unchecks itself after the roll.
   - **x2**: doubles the dice again (×4 combined with *Critical hit*). Stays checked.
   - **Advantage** / **Disadvantage**: each attack d20 is rolled twice, keeping the highest (advantage) or the lowest (disadvantage). Checking one unchecks the other. A natural 20 on the die kept makes the hit critical. Stays checked.
   - **3D dice**: the dice fall and roll in the tray on the right of the results (see [3D dice](#3d-dice)). Unchecked, the roll is instant. Remembered between sessions.
3. Click **Roll**. The result is added at the top of the results box:

   ```
   20 Radiant, 11 Force, 7 Bludgeoning (Total: 38)
   ```

4. **Clear** empties the results box.

### Detail of a result

Hover over a line of the results box, the last one or an older one, to see how each value was reached, die by die:

```
Attack 22 = d20 [15, 8 discarded] + 7
Radiant 20 = 1d8 [6] ×2 (critical) + 12 − 1d4 [2] ×2 (critical)
Force 11 = 3d6 [4, 2, 5]
Slashing 7 = 1d8 [5] + 2 (Rage)
```

- Each die is shown in brackets, grouped by attack roll and by damage type.
- With advantage or disadvantage, the d20 that was not kept is marked *discarded*.
- Dice doubled by a critical hit or by *x2* show the factor: `×2 (critical)`, `×2`, or `×4 (critical, x2)`.
- Negative dice and numbers are shown with `−`. A type that adds up below 0 is marked *below 0: counts as 0*.
- Dice and numbers that come from a checked bonus show its name, e.g. `1d4 [3] (Bless)`.
- With 3D dice, the values are the faces shown on the dice.
- The results box is read-only: the detail always matches the line. **Clear** empties both.

### 3D dice

With **3D dice** checked, clicking **Roll** throws the dice of the formula in the green tray: they bounce, roll and stop in about 1 second, then the result is added to the results box.

- The result is read on the dice: the value of each die is the face on top (the top corner for a d4), exactly as shown.
- Supported dice: d4, d6, d8, d10, d12, d20, and d100 as two d10 (tens `00`–`90` and units `0`–`9`, `00` + `0` = 100). 6 and 9 are underlined.
- Dice take the color of their damage type; the attack d20 is ivory.
- At most 20 dice are thrown (a d100 counts for two). Other dice, and unusual dice such as d3, are rolled without animation.
- *Critical hit* and *x2* double the values shown on the dice in the result, as without 3D.
- **Roll** is disabled while the dice roll.
- If 3D is unavailable (WebView2 runtime missing), the box shows *3D dice (unavailable)* and rolls are instant.

### Dice over the webcam

The list next to **3D dice** chooses the background: **Green tray**, or a webcam (one entry per camera found). With a webcam:

- The dice roll over the camera image, with their shadows, as if they were on the filmed table.
- When the dice stop, the result is written over the image at the same time as in the results box: attack rolls and checks with their total only (`Arcana 13`, the d20 and the bonus stay in the results box), one line per damage type in its color, the total in bold, and **CRITICAL HIT !** at the bottom on a critical hit.
- The dice disappear 1.5 seconds after stopping; the text stays until the next roll, or until **Clear webcam text**.
- Two small see-through boxes show the character's hit points in the bottom-left corner, e.g. `HP 24 / 31 (+5)` (the temporary hit points in parentheses), and the Armor Class in the bottom-right corner, e.g. `AC 18`. They update right away and stay between rolls; **Clear webcam text** does not remove them. When the hit points change, the box shakes and flashes red with the damage (`-7`), or swells and flashes green with the healing (`+5`); opening a file does not animate it. **View > Show HP and AC on webcam** shows or hides them (remembered between sessions).
- **View > Webcam options…** (menu at the top) opens a small window to tilt the virtual camera (0 to 45°) and change its height (smaller or bigger dice) until the dice seem to lie on the table. It stays open while you roll.
- If the camera is missing, blocked by Windows privacy settings, or used by another application, a message explains it and the dice go back to the green tray. The camera is turned off when you choose the green tray, uncheck **3D dice** or close DnDRoller.
- DnDRoller always opens on the green tray: choose the webcam again in the list. The tilt and the height are remembered between sessions.

### Webcam in Discord (with OBS)

**View > Open webcam window** (menu at the top) opens a separate window, *DnDRoller - Webcam*, 1280×720, showing only the dice area: webcam, dice and result text. The dice move into it while it is open (the main window shows *The dice are shown in the webcam window.*); you still roll from the main window. Closing it puts the dice back. It also works with the green tray.

To send it to Discord as your camera:

1. Install [OBS Studio](https://obsproject.com/).
2. In DnDRoller, choose your webcam in the list next to **3D dice**, then choose **View > Open webcam window**.
3. In OBS, add a **Window Capture** source: window `[DnDRoller.exe]: DnDRoller - Webcam`, capture method **Windows 10 (1903 and up)**. With **BitBlt**, or **Automatic** (which picks BitBlt for DnDRoller), the image is black once the webcam is shown. Capture the webcam window, not the main window: its title changes with the character and the `*` of unsaved changes, so OBS would lose it.
4. In OBS, click **Start Virtual Camera**.
5. In Discord: *User Settings > Voice & Video > Camera* → **OBS Virtual Camera**.

Leave the webcam window open: it can be behind other windows, but not minimized (a minimized window is not drawn). In Discord, choose **OBS Virtual Camera**, not your webcam: DnDRoller already uses it, and most webcams cannot be opened by two applications at once.

### Character, bookmarks and bonuses

- Type the character's name, class and level at the top of the window (level 0 = no level).
- **Hit points and Armor Class**, under the name:
  - **HP** shows the current, maximum and temporary hit points; each can be typed. Entering the maximum for the first time also fills the current hit points.
  - **Max +** raises the hit point maximum (*Heroes' Feast*, *Aid*…): the current hit points go up by the same amount. Set it back to 0 when the effect ends: the current hit points are only lowered if they are above the new maximum. The maximum shown on the webcam includes it.
  - Type an amount, then click **Damage** or **Heal**. Damage removes the temporary hit points first, then the current ones, down to 0. Healing never goes above the maximum.
  - **AC** is the Armor Class: change it for a shield, *Shield of Faith* and so on.
  - 0 means "not entered" for the maximum, the temporary hit points, **Max +** and the AC. These values are saved with the character.
- **Abilities, saving throws and skills**, on the left of the window:
  - **Abilities**: the six ability scores (from 1, no maximum), each with its modifier (16 → +3), and the **Proficiency** bonus. With **Auto** checked, it is calculated from the level: `2 + (level − 1) / 4` (+2 at levels 1–4, +3 at 5–8…); uncheck it to type another value.
  - **Initiative**, under the proficiency bonus: the Dexterity modifier plus the number in its box (*Alert*, *Jack of All Trades*…; 0 for none), total on the right. Click **Initiative** or the total to roll it, like a skill.
  - **Resources**, under the saving throws: anything spent and recovered (*Ki points*, *Rage*, spell slots, *Action Surge*…), with any name. Like the hit points, each has a current value and a maximum (0 = not entered); entering the maximum for the first time fills the current value. **+** adds one (asks for its name), click a name to select it (a click on an empty part of the window unselects it), then **✕** deletes it and **▲** / **▼** move it; double-click a name to rename it. Saved with the character as `"Resources": [{ "Name": "Ki points", "Current": 3, "Max": 5 }]`.
  - **Saving throws** and **Skills** (the 18 skills of the 5e rules, with their ability): the box cycles through *not proficient*, *proficient* (✓, adds the proficiency bonus) and *expertise* (■, adds it twice). The bonus on the right is calculated.
  - **Click an ability, the initiative, a saving throw or a skill to roll it**: d20 + its bonus (the modifier for an ability check, e.g. `Strength check 14 (d20 11 + 3)`), with **Advantage** / **Disadvantage** if checked, and the 3D dice and webcam like any roll. The result is named after it, e.g. `Athletics 17 (d20 12 + 5)`. A natural 20 is not a critical hit.
  - **View > Abilities**, **Saving throws**, **Resources** and **Skills** show or hide each section (remembered between sessions). The window grows or shrinks with the panel, so the rest keeps its size. The sections wrap into a second column when the window is not tall enough.
  - Only the inputs are saved with the character (scores, proficiencies, a proficiency bonus typed by hand, the initiative bonus): the bonuses are calculated when shown.
- **Quick rolls**, after **Heal**:
  - **d20** rolls d20 + the number in the box next to it (negative allowed), for any roll not on the sheet: with **Advantage** / **Disadvantage** and the check part of the active bonuses (*Guidance*), like a skill, e.g. `d20 17 (d20 12 + 5)`. A natural 20 is not a critical hit.
  - **d100** rolls a percentile die alone, e.g. `d100 47`: no bonus, and the **Critical hit**, **x2** and **Advantage** / **Disadvantage** boxes are ignored (**Critical hit** stays checked).
- **Add bookmark** saves the current formula under a name ("Longsword"…). **Edit** (name, formula and notes in a dialog) and **Delete** act on the selected bookmark. Notes are shown in gray, right-aligned in the list.
- In the bookmark list: a click puts the formula in the input box; a double-click or **Enter** rolls it directly; **Delete** removes the bookmark; **Alt+Up** / **Alt+Down**, the ▲ ▼ buttons or drag and drop reorder it.
- **Bonuses** (right of the bookmarks): formulas added to every roll while their box is checked, e.g. *Bless* `1d4 Attack`, *Hex* `1d6 Necrotic`, *Rage* `2 Slashing`. **Add bonus** asks for a name, a formula and notes; **Edit** and **Delete** (or the **Delete** key) act on the selected bonus; **Alt+Up** / **Alt+Down** or the ▲ ▼ buttons reorder it. The input box is not changed: the bonuses are added when rolling.
  - Amounts before `Attack` go into the attack roll, and into every attack roll if the formula has several: `19 Attack + 1d8 Slashing` with *Bless* rolls `19 + 1d4 Attack + 1d8 Slashing`. Without an attack in the formula, the bonus brings its own attack roll.
  - Damage is added after the formula's damage, but before an amount left without a type at its end (`2d6 + 3` with *Hex* stays `Untyped` + `Necrotic`).
  - Amounts before `Check` go into every check of the formula, e.g. *Guidance* `1d4 Check`; a bonus never adds a check to a formula that has none. A formula with only checks (`5 Check`, or a saving throw or skill clicked on the sheet) takes only these amounts: not the damage or the attack roll of the bonuses. So *Bless* can be written `1d4 Attack + 1d4 Check`: it is added to attack rolls and to saving throws.
  - The checked boxes are saved with the character.
- **File > Save** saves the character, its bookmarks and its bonuses to a `.dndroller.json` file, which can be reopened with **Open…**. **New** starts an empty sheet.
- On startup, DnDRoller reopens the last file used. Before closing, opening another file or starting a new one, it offers to save if there are unsaved changes or if the character has never been saved.

The file is readable, hand-editable JSON:

```json
{
  "Name": "Aelar",
  "Class": "Paladin",
  "Level": 5,
  "MaxHp": 44,
  "CurrentHp": 31,
  "TempHp": 5,
  "ArmorClass": 18,
  "Abilities": { "Strength": 16, "Dexterity": 10, "Constitution": 14, "Intelligence": 8, "Wisdom": 12, "Charisma": 16 },
  "SaveProficiencies": { "Wisdom": "Proficient", "Charisma": "Proficient" },
  "SkillProficiencies": { "Athletics": "Proficient", "Persuasion": "Expertise" },
  "Attacks": [
    { "Name": "Longsword", "Formula": "7 Attack + 1d8 + 4 Slashing" },
    { "Name": "Longsword + Smite", "Formula": "7 Attack + 1d8 + 4 Slashing + 2d8 Radiant", "Notes": "1 spell slot" }
  ],
  "Bonuses": [
    { "Name": "Bless", "Formula": "1d4 Attack", "Active": true },
    { "Name": "Divine Favor", "Formula": "1d4 Radiant", "Notes": "Concentration" }
  ]
}
```

`Class`, `Level`, `MaxHp`, `CurrentHp` (full when missing), `TempHp`, `ArmorClass`, `Abilities` (10 when missing), `ProficiencyBonus` (calculated from the level when missing), `SaveProficiencies`, `SkillProficiencies` (`Proficient` or `Expertise`; missing = not proficient), `Notes`, `Bonuses` and `Active` are optional (`Active` is written only for checked bonuses).
Files from older versions with French property names (`Nom`, `Attaques`, `Formule`…) are still read, and saved in the new format.

## Formula syntax

The formula is read from left to right:

| Element | Example | Effect |
|---|---|---|
| Dice `NdM` | `3d6` | Rolls N dice with M sides and adds the result to the running amount |
| Negative dice `-NdM` | `-1d6`, `- 1d4` | Rolls the dice and subtracts the result from the running amount |
| Fixed number | `12`, `-2` | Adds the number to the running amount |
| Word | `Radiant` | Assigns the running amount to this damage type, then restarts from 0 |
| Word `Attack` | `7 Attack` | Rolls 1d20 to hit, plus the running amount as a bonus. Not counted in the damage |
| Word `Check` | `5 Check` | Rolls 1d20 plus the running amount, for an ability check or a saving throw: like `Attack` (advantage, disadvantage), but a natural 20 is not a critical hit. Not counted in the damage |
| Word `Heal` or `Healing` | `2d8 + 3 Healing` | Assigns the running amount to healing (see [Healing](#healing)). Not counted in the damage |

- Example: `7 Attack + 1d8 + 4 Slashing` gives `Attack 22 (d20 15 + 7) — 9 Slashing (Total: 9)`.
- On a **natural 20**, the attack is a critical hit: damage dice are doubled even if *Critical hit* is not checked (without doubling twice if it is). A natural 1 is flagged.
- The attack roll is made before the damage, wherever the word is in the formula.
- `+`, spaces and parentheses are ignored: they only help readability. A `-` makes the dice or number after it negative, with or without a space: `1d8 - 1d6 Fire`, `1d8 - 2 Fire`.
- A damage type (or healing) never goes below 0. Negative damage dice are doubled by a critical hit, like the others.
- Negative dice also work before `Attack`, e.g. a *Bane* bonus: `-1d4 Attack`.
- The same type used several times is added up (`Radiant` above).
- A positive amount left without a type at the end is shown as `Untyped`. Over the webcam, only the amount is written, without the word `Untyped`.
- French words are also accepted: `Attaque` for `Attack`, `Soin` for healing, and French damage type names (`Feu`, `Tranchant`…) get the same colors.

### Healing

Use the word `Heal` or `Healing` (or `Soin`) to roll healing, for example a *Cure Wounds* or a healing potion:

```
2d4 + 2 Healing
```

gives `7 Healing`.

- Healing is shown in **green**.
- It is **not added to the total**: the total only counts damage. When the formula contains only healing, no total is shown.
- It is **never doubled by a critical hit**, even on a natural 20 or with *Critical hit* checked. The *x2* box still doubles the healing dice.
- Healing and damage can be mixed in one formula, e.g. a life-draining attack:

  ```
  7 Attack + 1d8 + 4 Necrotic + 1d8 Healing
  ```

  gives `Attack 19 (d20 12 + 7) — 9 Necrotic, 5 Healing (Total: 9)`. On a natural 20, the necrotic dice are doubled but the healing is not.

## Known limitations

- An invalid formula shows no result and no error message.
- Results are not saved on close (only the character, its bookmarks and its bonuses are).

## Structure

| File | Role |
|---|---|
| `src/DnDRoller/Program.cs` | Entry point, opens the main window |
| `src/DnDRoller/Dice/FormulaRoller.cs` | Formula parsing and dice rolling |
| `src/DnDRoller/Dice/PlannedDie.cs` | A die a formula will roll (sides, damage type), for the 3D dice |
| `src/DnDRoller/Models/` | Data model: character (with ability scores, proficiencies, the 18 skills), attacks (bookmarks), bonuses, resources, roll result and its detail |
| `src/DnDRoller/Persistence/CharacterStore.cs` | Reads and writes `.dndroller.json` files |
| `src/DnDRoller/Persistence/AppSettings.cs` | Settings (last opened file, 3D dice, webcam, HP and AC box, sheet sections) in `%AppData%\DnDRoller\settings.json` |
| `src/DnDRoller/UI/MainForm.cs` | Main window: rolls, character, bookmarks and bonuses |
| `src/DnDRoller/UI/MainForm.Designer.cs` | Layout generated by the Windows Forms designer |
| `src/DnDRoller/UI/ResultFormatter.cs` | Result text, colored by damage type, and its die-by-die detail (tooltip) |
| `src/DnDRoller/UI/DamageColors.cs` | Color of each damage type |
| `src/DnDRoller/UI/StatsFormatter.cs` | Hit points and Armor Class texts of the boxes over the webcam |
| `src/DnDRoller/UI/CharacterSheetPanel.cs`, `SheetRollEventArgs.cs` | Abilities, proficiency bonus, saving throws and skills (left of the window); a click asks to roll |
| `src/DnDRoller/UI/NotesCheckedListBox.cs`, `NotesText.cs` | Bonus list with notes in gray; drawing of a line with its notes (bookmarks and bonuses) |
| `src/DnDRoller/UI/DiceTray.cs` | 3D dice area: hosts the dice page in a WebView2 |
| `src/DnDRoller/Properties/PublishProfiles/SingleFile.pubxml` | Single-file release (`dotnet publish`) |
| `src/DnDRoller/UI/WebcamInfo.cs`, `WebcamErrorEventArgs.cs` | Camera found by the dice page; webcam error |
| `src/DnDRoller/UI/WebcamWindow.cs` | Separate 1280×720 window showing the dice area, for OBS |
| `src/DnDRoller/UI/AppIcon.cs`, `Resources/DnDRoller.ico` | Icon of the .exe and of the windows (two red dice, 32×32) |
| `src/DnDRoller/wwwroot/` | 3D dice page (`dice.html`, `dice.js`) and its libraries: three.js 0.187 and cannon-es 0.20 (MIT, in `lib/`) |
| `src/DnDRoller/UI/Dialogs/InputDialog.cs` | Dialog to enter a name |
| `src/DnDRoller/UI/Dialogs/BookmarkDialog.cs` | Dialog to edit a bookmark or a bonus (name, formula, notes) |
| `src/DnDRoller/UI/Dialogs/WebcamViewDialog.cs` | Non-modal window to adjust the webcam view (tilt, height) |
| `samples/` | Sample character sheets |

## D&D content and Fan Content Policy

DnDRoller is unofficial Fan Content permitted under the [Fan Content Policy](https://company.wizards.com/en/legal/fancontentpolicy). Not approved/endorsed by Wizards. Portions of the materials used are property of Wizards of the Coast. ©Wizards of the Coast LLC.

This work includes material taken from the System Reference Document 5.1 ("SRD 5.1") by Wizards of the Coast LLC and available at https://dnd.wizards.com/resources/systems-reference-document. The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License available at https://creativecommons.org/licenses/by/4.0/legalcode. From it, DnDRoller uses the names of the abilities and skills, the damage types, and the rules for ability modifiers, the proficiency bonus, saving throws and skills.

## Third-party licenses

DnDRoller includes or uses these components, each under its own license:

| Component | Use | License |
|---|---|---|
| [three.js](https://threejs.org) 0.187 | 3D rendering of the dice | MIT, © 2010-2026 three.js authors (`src/DnDRoller/wwwroot/lib/three/LICENSE`) |
| [cannon-es](https://github.com/pmndrs/cannon-es) 0.20 | Physics of the dice | MIT, © 2015 cannon.js authors (`src/DnDRoller/wwwroot/lib/cannon-es/LICENSE`) |
| [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) 1.0.4370.26 (NuGet) | Hosts the 3D dice page | BSD-style license, © Microsoft Corporation (`LICENSE.txt` in the package) |

The Microsoft Edge WebView2 Runtime is not included: it is part of Windows 10/11.
