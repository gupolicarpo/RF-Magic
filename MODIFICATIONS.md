# What Realms Forgotten changed in the TOR/SOTOR magic system

The base is the SOTOR assembly (the standalone build of The Old Realms' magic), recovered as C# source in July 2026. Our changes fall into two groups:
- **new code**, which lives in its own folders;
- **small, marked edits** to the original files.

## 1. New code (written by the Realms Forgotten team)

### `SOTOR.RFIntegration/` (17 files)
| Area | Files | What it does |
|---|---|---|
| Skill | `RFArcaneSkill` | Magic progresses through Realms Forgotten's `arcane` skill instead of SOTOR's Spellcraft. |
| Arcane focus | `ArcaneFocusData`, `ArcaneFocusRegistry`, `ArcaneFocusGate`, `ArcaneFocusAffinity`, `ArcaneFocusDifficultyPatch` | Staves and wands, read from XML, act as the "battery". You cannot cast without a focus in hand. Max winds = focus winds × (1 + 0.002 × Arcane). A staff aligned with the spell's school lowers its cost and cooldown, and a foreign staff raises them. Staves stay polearms, with their difficulty tied to Arcane. |
| Troop and AI lord casters | `ArcaneFocusCasterSource`, `TroopWindsPool` | Troops and AI lords carrying a focus become casters, using their culture's schools up to the focus tier and a winds pool that is not saved. |
| Cultures and schools | `RFCultureLores`, `RFLoreRequirements` | Each culture has its own magic schools and Arcane thresholds per school. |
| Economy | `RFSpellPrices` | Spell prices read from XML, with a discount for your own culture's schools. |
| Spells | `RFSpellOverlay` | Loads extra `rf_*.xml` ability, triggered-effect and status-effect templates next to the base files, so the base data stays untouched. |
| Perks | `RFArcanePerks` | Realms Forgotten's six Arcane perks act on the TOR engine. |
| Casting animation | `RFCastAnimation` | Casters keep the staff in hand and use a throw-style gesture. |
| Casting AI | `RFSpellProfile`, `RFTacticalContext` | The AI picks a spell from what the spell does and the current situation (range, contact, incoming arrows, friendly fire), not only from the score of the best target. |
| Module path | `RFModulePath` | The module folder is `RF_Magic`, with `SOTOR` as a fallback. |

### `SOTOR.MagicAccessories/` (18 files)
Runes with tiered sockets on staves and weapons, rune loadouts, rings of power and their combat effects, and inventory UI for the slots.

## 2. Edits to the original TOR/SOTOR files

Every edit is marked in the code with one of these tags:
- `[RF-A]`: fixes a decompilation artifact or a Bannerlord API change (1.3 → 1.4.x → 1.5.x). Examples: renamed classes, the `SpawnTroop` parameter `forceDismounted` → `spawnWithHorse`, naval API changes, and a `base.` call that the decompiler turned into infinite recursion.
- `[RF-B]`: a one-line hook that calls into `SOTOR.RFIntegration`. Examples: the focus gate, troop winds, and AI spell selection.
- `[RF-C]`: UI changes to the spellbook button and the HUD.
- `[RF-D]`: identity. The visible name is "RF Magic", and the module folder changed.

There are 95 marks in 36 files. [MODIFICATIONS_APPENDIX.md](MODIFICATIONS_APPENDIX.md) lists each one with its file and line. That list is generated from the code, and its notes are in Portuguese.

## 3. Bug fixes worth noting
- Harmony `PatchAll` is now applied class by class, so one failing patch no longer stops the others.
- Casting missions: `Mission.IsFriendlyMission` is always true in Bannerlord 1.5, so casting is now decided by whether the mission is a settlement visit.
- Buying a spell also selects it. Before, a bought spell did not show on the HUD.
- AI Amber Spear: AI casters use the spell version of the spear, because the thrown version waits for a player click.
- Crew abandon logic in naval battles now skips the player.
