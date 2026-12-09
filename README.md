# RF Magic (Realms Forgotten): open source magic module

This repository holds the spell system used by the **Realms Forgotten** mod for Mount & Blade II: Bannerlord (War Sails).

It is **derived from the magic system of [The Old Realms (TOR)](https://www.nexusmods.com/mountandblade2bannerlord)**. We used it through **Spells of the Old Realms (SOTOR)** by Arkenfagen ([Nexus mod 12303](https://www.nexusmods.com/mountandblade2bannerlord/mods/12303)), the standalone build of TOR's magic. The TOR team asked us to publish our modified version, and this repository does that.

Only the magic module is published here. The rest of Realms Forgotten is not part of this repository.

## Credits
- **The Old Realms team**: original spell, ability, AI, status effect and winds of magic systems.
- **Arkenfagen**: Spells of the Old Realms, the standalone version of TOR's magic.
- **Realms Forgotten team**: the changes listed in [MODIFICATIONS.md](MODIFICATIONS.md).

## Layout
| Folder | Origin |
|---|---|
| `SOTOR/`, `SOTOR.AbilitySystem*/`, `SOTOR.CampaignBehaviors/`, `SOTOR.Extensions*/`, `SOTOR.GameManagers/`, `SOTOR.SaveGameSystem/` | TOR/SOTOR code, recovered from the SOTOR assembly and modified by us. Every change is marked `[RF-A]`..`[RF-D]` in the code. |
| `SOTOR.RFIntegration/` | Written by the Realms Forgotten team: the bridge between the TOR engine and Realms Forgotten. |
| `SOTOR.MagicAccessories/` | Written by the Realms Forgotten team: runes, rune sockets and rings of power. |
| `ModuleData/` | Realms Forgotten data (runes, accessories). |

Code comments are partly in Portuguese, because that is the team's working language.

## Building
`RF_Magic.csproj` targets .NET Framework 4.7.2 and needs a Bannerlord install (`BANNERLORD_GAME_DIR`), plus Harmony, UIExtenderEx and MCM.

## License
TODO: license to be confirmed with the TOR team.
