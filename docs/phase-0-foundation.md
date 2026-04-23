# Phase 0 — Foundation

**Depends on:** Nothing  
**Must complete before:** All other phases  
**Status:** Planned

---

## Goals

- A loadable, error-free mod with no game content yet
- Correct metadata so RimWorld and Steam recognize the mod
- Folder structure for all future phases created upfront
- DLC-conditional loading wired in LoadFolders.xml (Ideology and Odyssey only — Biotech is required)
- C# project compiles and Harmony initializes without errors

---

## Full Folder Structure

Create this entire tree now — empty folders are fine. Establishing the structure upfront prevents silent load failures from missing directories.

```
RWSCO/
├── About/
│   ├── About.xml
│   ├── ModIcon.png          ← placeholder until art is ready
│   └── Preview.png         ← 1280×720, under 1MB; placeholder OK
├── 1.6/
│   ├── Assemblies/         ← compiled RWSCO.dll goes here
│   ├── Defs/
│   │   ├── Biotech/        ← xenotypes, genes, Commander variants (always loaded)
│   │   ├── FactionDefs/
│   │   ├── PawnKindDefs/
│   │   ├── ResearchProjectDefs/
│   │   ├── ThingDefs/
│   │   │   ├── Buildings/
│   │   │   ├── Items/
│   │   │   └── Units/
│   │   └── StorytellerDefs/
│   └── Patches/
├── Common/
│   ├── Defs/
│   └── Textures/
│       ├── Buildings/
│       │   ├── Ironkin/
│       │   ├── Aethori/
│       │   └── Vareth/
│       ├── Units/
│       │   ├── Ironkin/
│       │   ├── Aethori/
│       │   └── Vareth/
│       ├── Genes/
│       ├── Items/
│       ├── Resources/
│       └── UI/
├── Ideology/               ← loaded only when Ideology DLC is active
│   └── Defs/
├── Odyssey/                ← loaded only when Odyssey DLC is active
│   └── Defs/
│   NOTE: No Biotech/ folder — Biotech is a required dependency; its content lives in 1.6/
├── Source/
│   └── RWSCO/
│       ├── RWSCO.csproj
│       └── Core/
│           └── Bootstrap.cs
├── LoadFolders.xml
├── README.md
└── BLUEPRINT.md
```

---

## About.xml

```xml
<?xml version="1.0" encoding="utf-8"?>
<ModMetaData>
  <name>RimWorld StarCraft Overhaul (RWSCO)</name>
  <author>IndicaHrt</author>
  <packageId>IndicaHrt.RWSCO</packageId>
  <supportedVersions>
    <li>1.6</li>
  </supportedVersions>
  <description>
RWSCO — RimWorld StarCraft Overhaul.

Three asymmetric factions. Two strategic resources. One custom storyteller.

The Ironkin, Aethori, and Vareth wage war across the rim. Mine Crystite, tap Xenogas geysers, research production buildings, and weather escalating military campaigns — all at RimWorld's deliberate pace.

Requires Harmony and Biotech DLC. Biotech provides the mechanoid ownership system and xenotype framework core to this mod. Ideology and Odyssey are optional — each adds faction-specific content when present.

This mod is original creative work inspired by the real-time strategy genre. All faction names, unit names, and lore are original.
  </description>
  <modDependencies>
    <li>
      <packageId>brrainz.harmony</packageId>
      <displayName>Harmony</displayName>
      <steamWorkshopUrl>steam://url/CommunityFilePage/2009463077</steamWorkshopUrl>
    </li>
    <li>
      <packageId>Ludeon.RimWorld.Biotech</packageId>
      <displayName>Biotech</displayName>
      <steamWorkshopUrl>steam://url/CommunityFilePage/1826140</steamWorkshopUrl>
    </li>
  </modDependencies>
  <loadAfter>
    <li>brrainz.harmony</li>
    <li>Ludeon.RimWorld.Biotech</li>
  </loadAfter>
</ModMetaData>
```

**Note:** Confirm `packageId` with author handle before first Steam Workshop upload — it cannot be changed after publishing.

---

## LoadFolders.xml

```xml
<?xml version="1.0" encoding="utf-8"?>
<loadFolders>
  <v1.6>
    <li>/</li>
    <li>1.6</li>
    <li>Common</li>
    <li IfModActive="Ludeon.RimWorld.Ideology">Ideology</li>
    <li IfModActive="Ludeon.RimWorld.Odyssey">Odyssey</li>
  </v1.6>
</loadFolders>
```

**Important:** Biotech is a hard dependency — its content (xenotypes, genes, mechanoid defs) lives in `1.6/` and is always loaded. Ideology and Odyssey remain conditional; never put their Defs in `Common/` or `1.6/`.

---

## C# Project Setup

**Solution:** `RWSCO.sln`  
**Project:** `Source/RWSCO/RWSCO.csproj`  
**Namespace:** `RWSCO`  
**Target framework:** .NET Framework 4.8  
**Output path:** `../../1.6/Assemblies/` (relative to .csproj)

**Required references** (add as assembly references, do not copy to output):
- `{RimWorldInstall}/RimWorldWin64_Data/Managed/Assembly-CSharp.dll`
- `{RimWorldInstall}/RimWorldWin64_Data/Managed/UnityEngine.CoreModule.dll`
- Harmony (`0Harmony.dll` from another mod's Assemblies folder, or NuGet)

**Bootstrap class** (`Source/RWSCO/Core/Bootstrap.cs`):

```csharp
using HarmonyLib;
using Verse;

namespace RWSCO
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        static Bootstrap()
        {
            var harmony = new Harmony("IndicaHrt.RWSCO");
            harmony.PatchAll();
        }
    }
}
```

**Rules:**
- `[StaticConstructorOnStartup]` is the only valid RimWorld entry point — never use `Main()` or module initializers
- Harmony ID must match packageId exactly: `IndicaHrt.RWSCO`

---

## Preview Image

- **Dimensions:** 1280×720 (preferred) or 640×360, under 1MB
- **Placeholder:** A solid-color image with "RWSCO — Coming Soon" text is acceptable for initial upload
- **Final art:** Three faction representatives in a dramatic pose; see [art-requirements.md](art-requirements.md)

---

## Verification Checklist

- [ ] Mod appears in the RimWorld mod list with correct name and description
- [ ] No red errors in `Player.log` on game load with RWSCO enabled
- [ ] No missing texture warnings (placeholder images acceptable)
- [ ] Harmony patches register without error (check log for "Patching..." messages)
- [ ] Mod loads cleanly with only Biotech (no Ideology, no Odyssey)
- [ ] Mod loads cleanly with Biotech + Ideology + Odyssey simultaneously

**Log location:** `%AppData%\..\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`  
**Dev mode reload:** `Ctrl+F5` reloads mods and map data without a full game restart.

---

## Open Questions

- [ ] Git repository location and branching strategy
