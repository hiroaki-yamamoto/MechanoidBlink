> [!CAUTION]
> This mod (including code) was developed with the assistance of AI.
> If you prefer entirely human-written code or have concerns about AI-assisted
> projects, please keep this in mind before using or inspecting the files.

# Mechanoid Blink

[![Test](https://github.com/hiroaki-yamamoto/MechanoidBlink/actions/workflows/test.yml/badge.svg)](https://github.com/hiroaki-yamamoto/MechanoidBlink/actions/workflows/test.yml)

A RimWorld 1.7 mod that integrates [AutoBlink](https://steamcommunity.com/sharedfiles/filedetails/?id=3493889625) into mechanoids, letting them automatically teleport along their walking path. Friendly and hostile mechanoids can be enabled independently, and you can choose exactly which mechanoid types may blink.

## Features

- Adds a whole-body Hediff (`MechanoidBlink_Hediff`) backed by an AutoBlink profile (`MechanoidBlink_Profile`) for mechanoids, not limited to the player faction.
- Separate toggles for **friendly** and **hostile** mechanoids.
- Per-mechanoid-type selection, with search, *Select All* and *Deselect All*.
- Automatically applies or removes the Hediff upon spawning, waking from dormancy, faction changes, mental state transitions, and mod settings updates.
- Localization: English and Japanese.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) (`brrainz.harmony`)
- [AutoBlink](https://steamcommunity.com/sharedfiles/filedetails/?id=3493889625) (`rabiosus.autoblink`)

Load order: Harmony, then AutoBlink, then Mechanoid Blink.

## Installation

1. Put the `MechanoidBlink` folder in `RimWorld/Mods/`.
2. Enable Harmony, AutoBlink and Mechanoid Blink in the mod list, in that order.

## Settings

Open **Options → Mod Settings → Mechanoid Blink**:

| Setting | Description |
|---|---|
| Integrate AutoBlink into friendly mechanoids | Friendly mechanoids can use AutoBlink abilities. |
| Integrate AutoBlink into hostile mechanoids | Hostile mechanoids can use AutoBlink abilities. |
| Choose which mechanoid types can use AutoBlink | Pick allowed types; use Search, Select All, or Deselect All. |

## Project layout

```
About/                     Mod metadata
Common/Defs/               Hediff and AutoBlink profile definitions
Common/Languages/          English and Japanese strings
LoadFolders.xml            Version-specific load folders
MechanoidBlink/            C# mod source (.NET)
  Core/                    Registry, classifier, permission checker/policy, Hediff manager
  Patches/                 Harmony patches (spawn, dormancy wake-up, faction, mental state)
  Settings/                Settings state and Scribe persistence adapter
  UI/                      Mod settings window and search filter cache
MechanoidBlink.Tests/      Pure and RimWorld-runtime unit tests
MechanoidBlink.AutoBlinkTests/ AutoBlink end-to-end integration tests
```

## Building

The C# solution is `MechanoidBlink.slnx`:

```
dotnet build MechanoidBlink/MechanoidBlink.csproj -c Release
```

Run the tests:

```
dotnet test MechanoidBlink.Tests/MechanoidBlink.Tests.csproj
```

Or run the standalone console runner:

```
dotnet run --project MechanoidBlink.Tests/MechanoidBlink.Tests.csproj
```

## Issue and Pull Request

Any Issues are not welcome for mentainance / mental reasons. However, Pull
Requests are generally welcome. If you send a Pull Request, please make sure
your change has been tested.

## Credits

Created by Hiroaki Yamamoto and Gemini. Built on the AutoBlink mod by rabiosus.

## License

See [LICENSE.md](LICENSE.md).
