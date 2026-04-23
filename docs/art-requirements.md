# Art Requirements

This document is the authoritative list of all art assets required for RWSCO. Every texture listed here must exist before the mod can be released publicly. Placeholder solid-color art is acceptable through Phase 6 internal testing.

**Total assets: ~135**

---

## Conventions

- **Format:** PNG, RGBA (transparency supported)
- **Buildings:** 128px per cell (2×2 = 256×256, 3×3 = 384×384)
- **Pawn bodies:** 128×128; directional (south + north minimum; east derived by engine flip)
- **Pawn heads:** 64×64
- **Apparel overlays:** 128×128, transparent background
- **Unit sprites (mechanoid/animal):** 128×128; 4 directions if mobile (N/S/E/W)
- **UI icons:** 32×32 or 64×64 as noted
- **Gene icons:** 64×64
- **Xenotype icons:** 64×64
- **Art source files:** kept in a separate `art-source/` directory outside the mod folder (not shipped)

---

## Section 1 — Mod Identity (4 assets)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Steam/Workshop preview | 1280×720 | `About/Preview.png` | Under 1MB; key art showing all three factions |
| Commander storyteller (large) | 800×600 | `Common/Textures/UI/Storytellers/Commander_Large.png` | Used on storyteller selection screen |
| Commander storyteller (small) | 128×128 | `Common/Textures/UI/Storytellers/Commander_Tiny.png` | Used in-game HUD corner |
| RWSCO mod icon | 64×64 | `Common/Textures/UI/ModIcon.png` | Shown in mod list (if supported) |

**Section 1 subtotal: 4**

---

## Section 2 — Resources & Infrastructure (11 assets)

### Crystite

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Crystite chunk (item) | 64×64 | `Common/Textures/Resources/CrystiteChunk.png` | Stockpile/inventory icon; blue crystalline |
| Crystite ore vein (map) | 128×128 | `Common/Textures/Resources/CrystiteRock.png` | Embedded in rock wall; lit blue-white |
| Crystite UI icon | 32×32 | `Common/Textures/UI/Resources/CrystiteIcon.png` | costList and research UI display |

### Xenogas

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Xenogas geyser (idle) | 128×128 | `Common/Textures/Buildings/Shared/XenogasGeyser_Idle.png` | Ground vent, no gas |
| Xenogas geyser (anim A) | 128×128 | `Common/Textures/Buildings/Shared/XenogasGeyser_A.png` | Animation frame 1 |
| Xenogas geyser (anim B) | 128×128 | `Common/Textures/Buildings/Shared/XenogasGeyser_B.png` | Animation frame 2 |
| Xenogas geyser (anim C) | 128×128 | `Common/Textures/Buildings/Shared/XenogasGeyser_C.png` | Animation frame 3 |
| Xenogas Collector (idle) | 256×256 | `Common/Textures/Buildings/Shared/XenogasCollector_Idle.png` | Powered down |
| Xenogas Collector (active) | 256×256 | `Common/Textures/Buildings/Shared/XenogasCollector_Active.png` | Online and producing |
| Xenogas HUD icon | 32×32 | `Common/Textures/UI/Resources/XenogasIcon.png` | Network production/consumption display |
| Crystite Hopper | 256×256 | `Common/Textures/Buildings/Shared/CrystiteHopper.png` | 2×2 storage building |

**Section 2 subtotal: 11**

---

## Section 3 — Ironkin Assets (28 assets)

*Palette: dark gray base, burnt orange highlights, yellow warning stripes. Heavy, boxy, industrial.*

### Buildings (10)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Iron Fortress (command) | 384×384 | `Buildings/Ironkin/IronFortress.png` | 3×3 |
| Ironkin Foundry (worker prod) | 256×384 | `Buildings/Ironkin/IronkinFoundry.png` | 2×3 |
| Ironkin Factory (combat T1) | 384×256 | `Buildings/Ironkin/IronkinFactory.png` | 3×2 |
| Siege Bay (combat T2) | 384×256 | `Buildings/Ironkin/SiegeBay.png` | 3×2 |
| Ironkin Cannon (light turret) | 128×128 | `Buildings/Ironkin/IronkinCannon.png` | 1×1 |
| Siege Cannon (heavy turret) | 256×256 | `Buildings/Ironkin/SiegeCannon.png` | 2×2 |
| Ironkin Bastion Wall (shield) | 256×128 | `Buildings/Ironkin/BastionWall.png` | 2×1 |
| Ironkin Research Lab | 256×256 | `Buildings/Ironkin/ResearchLab.png` | 2×2 "Engineering Bay" |
| Ironkin Foundry (active overlay) | 256×384 | `Buildings/Ironkin/IronkinFoundry_Active.png` | Lit/active state |
| Ironkin Factory (active overlay) | 384×256 | `Buildings/Ironkin/IronkinFactory_Active.png` | Lit/active state |

### Faction Icon (1)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Ironkin faction icon | 64×64 | `UI/Factions/IronkinIcon.png` | Gear/industrial emblem |

### Pawn Sprites (7)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Ironkin Laborer body (south) | 128×128 | `Pawns/Ironkin/Laborer_South.png` | |
| Ironkin Laborer body (north) | 128×128 | `Pawns/Ironkin/Laborer_North.png` | |
| Ironkin Laborer head | 64×64 | `Pawns/Ironkin/Laborer_Head.png` | Armored helmet |
| Ironkin Laborer apparel | 128×128 | `Apparel/Ironkin/LaborerSuit.png` | Heavy work suit overlay |
| Ironkin Commander head | 64×64 | `Pawns/Ironkin/Commander_Head.png` | Command helmet variant |
| Ironkin Commander apparel | 128×128 | `Apparel/Ironkin/CommanderSuit.png` | Distinguished from Laborer |
| Ironkin faction color swatch | 32×32 | `UI/Factions/IronkinSwatch.png` | Used in faction list UI |

### Combat Unit Sprites (10 — 4 directions × 2 mobile units + 2 static)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Ironguard (south) | 128×128 | `Pawns/Ironkin/Ironguard_South.png` | |
| Ironguard (north) | 128×128 | `Pawns/Ironkin/Ironguard_North.png` | |
| Ironguard (east) | 128×128 | `Pawns/Ironkin/Ironguard_East.png` | West derived by flip |
| Ironguard (west) | 128×128 | `Pawns/Ironkin/Ironguard_West.png` | |
| Ironwall (south) | 128×128 | `Pawns/Ironkin/Ironwall_South.png` | |
| Ironwall (north) | 128×128 | `Pawns/Ironkin/Ironwall_North.png` | |
| Ironwall (east) | 128×128 | `Pawns/Ironkin/Ironwall_East.png` | |
| Ironwall (west) | 128×128 | `Pawns/Ironkin/Ironwall_West.png` | |
| Siege Walker (sprite) | 256×256 | `Pawns/Ironkin/SiegeWalker.png` | 2×2 unit; slow so fewer directions needed |
| Siege Walker (turret overlay) | 256×256 | `Pawns/Ironkin/SiegeWalker_Turret.png` | Rotating top element |

**Section 3 subtotal: 28**

---

## Section 4 — Aethori Assets (28 assets)

*Palette: deep blue base, polished gold trim, soft white energy glow. Smooth, geometric, crystalline.*

### Buildings (10)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Nexus Core (command) | 384×384 | `Buildings/Aethori/NexusCore.png` | 3×3; central crystal spire |
| Warp Gate (worker prod) | 256×256 | `Buildings/Aethori/WarpGate.png` | 2×2 |
| Sentinel Gate (combat T1) | 256×256 | `Buildings/Aethori/SentinelGate.png` | 2×2 |
| Void Forge (combat T2) | 256×256 | `Buildings/Aethori/VoidForge.png` | 2×2 |
| Phase Emitter (light turret) | 128×128 | `Buildings/Aethori/PhaseEmitter.png` | 1×1 |
| Psi Cannon (heavy turret) | 256×256 | `Buildings/Aethori/PsiCannon.png` | 2×2 |
| Aethori Shield Pylon (shield) | 128×256 | `Buildings/Aethori/ShieldPylon.png` | 1×2 |
| Knowledge Spire (research lab) | 256×256 | `Buildings/Aethori/KnowledgeSpire.png` | 2×2 |
| Warp Gate (active overlay) | 256×256 | `Buildings/Aethori/WarpGate_Active.png` | Energy portal visible |
| Sentinel Gate (active overlay) | 256×256 | `Buildings/Aethori/SentinelGate_Active.png` | Glowing aperture |

### Faction Icon (1)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Aethori faction icon | 64×64 | `UI/Factions/AethoriIcon.png` | Geometric energy motif |

### Pawn Sprites (7)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Aethori Architect body (south) | 128×128 | `Pawns/Aethori/Architect_South.png` | Slender robed silhouette |
| Aethori Architect body (north) | 128×128 | `Pawns/Aethori/Architect_North.png` | |
| Aethori Architect head | 64×64 | `Pawns/Aethori/Architect_Head.png` | Hood with glowing eye-slit |
| Aethori Architect apparel | 128×128 | `Apparel/Aethori/ArchitectRobe.png` | Energy-infused robe layer |
| Aethori Overseer head | 64×64 | `Pawns/Aethori/Overseer_Head.png` | More ornate hood/crown |
| Aethori Overseer apparel | 128×128 | `Apparel/Aethori/OverseerRobe.png` | Distinguished from Architect |
| Aethori faction color swatch | 32×32 | `UI/Factions/AethoriSwatch.png` | |

### Combat Unit Sprites (10)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Sentinel (south) | 128×128 | `Pawns/Aethori/Sentinel_South.png` | |
| Sentinel (north) | 128×128 | `Pawns/Aethori/Sentinel_North.png` | |
| Sentinel (east) | 128×128 | `Pawns/Aethori/Sentinel_East.png` | |
| Sentinel (west) | 128×128 | `Pawns/Aethori/Sentinel_West.png` | |
| Colossus (sprite) | 256×256 | `Pawns/Aethori/Colossus.png` | 2×2 unit |
| Colossus (active overlay) | 256×256 | `Pawns/Aethori/Colossus_Active.png` | AoE charging glow |
| Void Lance (south) | 128×128 | `Pawns/Aethori/VoidLance_South.png` | |
| Void Lance (north) | 128×128 | `Pawns/Aethori/VoidLance_North.png` | |
| Void Lance (east) | 128×128 | `Pawns/Aethori/VoidLance_East.png` | |
| Void Lance (west) | 128×128 | `Pawns/Aethori/VoidLance_West.png` | |

**Section 4 subtotal: 28**

---

## Section 5 — Vareth Assets (33 assets)

*Palette: deep purple base, sickly green bioluminescence, dark brown carapace. Organic, asymmetric.*

### Buildings (10)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Hive Mound (command) | 384×384 | `Buildings/Vareth/HiveMound.png` | 3×3; organic growth node |
| Spawning Grotto (worker prod) | 256×256 | `Buildings/Vareth/SpawningGrotto.png` | 2×2 |
| Gnasher Den (combat T1) | 256×256 | `Buildings/Vareth/GnasherDen.png` | 2×2 |
| Skywing Roost (combat T2) | 256×256 | `Buildings/Vareth/SkywingRoost.png` | 2×2 |
| Spine Cluster (light turret) | 128×128 | `Buildings/Vareth/SpineCluster.png` | 1×1 |
| Acid Spewer (heavy turret) | 128×128 | `Buildings/Vareth/AcidSpewer.png` | 1×1; Vareth turrets are small/cheap |
| Creep Barrier (shield) | 256×128 | `Buildings/Vareth/CreepBarrier.png` | 2×1 |
| Synaptic Cluster (research lab) | 256×256 | `Buildings/Vareth/SynapticCluster.png` | 2×2 |
| Spawning Grotto (active pulse) | 256×256 | `Buildings/Vareth/SpawningGrotto_Active.png` | Bioluminescent pulse overlay |
| Hive Mound (biolum overlay) | 384×384 | `Buildings/Vareth/HiveMound_Active.png` | Living glow effect |

### Faction Icon (1)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Vareth faction icon | 64×64 | `UI/Factions/VarethIcon.png` | Organic chitin/eye motif |

### Pawn Sprites (7)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Vareth Drone body (south) | 128×128 | `Pawns/Vareth/Drone_South.png` | Hunched, carapace shoulders |
| Vareth Drone body (north) | 128×128 | `Pawns/Vareth/Drone_North.png` | |
| Vareth Drone head | 64×64 | `Pawns/Vareth/Drone_Head.png` | Chitinous helmet, small |
| Vareth Drone apparel | 128×128 | `Apparel/Vareth/DroneGarb.png` | Chitin work garb layer |
| Hive Controller body (south) | 128×128 | `Pawns/Vareth/HiveController_South.png` | Larger/more elaborate than Drone |
| Hive Controller head | 64×64 | `Pawns/Vareth/HiveController_Head.png` | Crown-like sensory crest |
| Vareth faction color swatch | 32×32 | `UI/Factions/VarethSwatch.png` | |

### Combat Animal Sprites (15 — 4 directions × 3 units + 3 dead)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Gnasher (south) | 128×128 | `Pawns/Vareth/Gnasher_South.png` | |
| Gnasher (north) | 128×128 | `Pawns/Vareth/Gnasher_North.png` | |
| Gnasher (east) | 128×128 | `Pawns/Vareth/Gnasher_East.png` | |
| Gnasher (west) | 128×128 | `Pawns/Vareth/Gnasher_West.png` | |
| Gnasher (dead) | 128×128 | `Pawns/Vareth/Gnasher_Dead.png` | Corpse sprite |
| Stalker (south) | 128×128 | `Pawns/Vareth/Stalker_South.png` | |
| Stalker (north) | 128×128 | `Pawns/Vareth/Stalker_North.png` | |
| Stalker (east) | 128×128 | `Pawns/Vareth/Stalker_East.png` | |
| Stalker (west) | 128×128 | `Pawns/Vareth/Stalker_West.png` | |
| Stalker (dead) | 128×128 | `Pawns/Vareth/Stalker_Dead.png` | |
| Skywing (south) | 128×128 | `Pawns/Vareth/Skywing_South.png` | Wings spread for flight |
| Skywing (north) | 128×128 | `Pawns/Vareth/Skywing_North.png` | |
| Skywing (east) | 128×128 | `Pawns/Vareth/Skywing_East.png` | |
| Skywing (west) | 128×128 | `Pawns/Vareth/Skywing_West.png` | |
| Skywing (dead) | 128×128 | `Pawns/Vareth/Skywing_Dead.png` | Fallen, wings collapsed |

**Section 5 subtotal: 33**

---

## Section 6 — Xenotypes & Genes (Biotech Required — Always Loaded) (17 assets)

Biotech is a hard dependency. These textures are in `Common/Textures/Genes/` (always loaded, no conditional folder).

### Xenotype Icons (3)

| Asset | Dimensions | Path |
|---|---|---|
| Forgeborn xenotype icon | 64×64 | `Common/Textures/UI/Xenotypes/Forgeborn.png` |
| Luminate xenotype icon | 64×64 | `Common/Textures/UI/Xenotypes/Luminate.png` |
| Broodkin xenotype icon | 64×64 | `Common/Textures/UI/Xenotypes/Broodkin.png` |

### Gene Icons (14)

#### Ironkin — 5 genes

| Asset | Dimensions | Path |
|---|---|---|
| Reinforced Skeleton | 64×64 | `Common/Textures/Genes/Ironkin/ReinforcedSkeleton.png` |
| Pain Suppression (partial) | 64×64 | `Common/Textures/Genes/Ironkin/PainSuppression.png` |
| Construction Aptitude | 64×64 | `Common/Textures/Genes/Ironkin/ConstructionAptitude.png` |
| Slow Movement | 64×64 | `Common/Textures/Genes/Ironkin/SlowMovement.png` |
| Iron Commander | 64×64 | `Common/Textures/Genes/Ironkin/IronCommander.png` |

#### Aethori — 5 genes

| Asset | Dimensions | Path |
|---|---|---|
| Psionic Sensitivity | 64×64 | `Common/Textures/Genes/Aethori/PsionicSensitivity.png` |
| Reduced Food Need | 64×64 | `Common/Textures/Genes/Aethori/ReducedFoodNeed.png` |
| Research Aptitude | 64×64 | `Common/Textures/Genes/Aethori/ResearchAptitude.png` |
| Fragile | 64×64 | `Common/Textures/Genes/Aethori/Fragile.png` |
| Aethori Overseer | 64×64 | `Common/Textures/Genes/Aethori/AethoriOverseer.png` |

#### Vareth — 4 genes

| Asset | Dimensions | Path |
|---|---|---|
| Rapid Healing | 64×64 | `Common/Textures/Genes/Vareth/RapidHealing.png` |
| Hive Sense | 64×64 | `Common/Textures/Genes/Vareth/HiveSense.png` |
| Elevated Aggression | 64×64 | `Common/Textures/Genes/Vareth/ElevatedAggression.png` |
| Low Body Mass | 64×64 | `Common/Textures/Genes/Vareth/LowBodyMass.png` |

**Section 6 subtotal: 17**

---

## Section 7 — Ideology DLC (Optional) (6 assets)

Only required if Ideology DLC support is being shipped.

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Iron Doctrine meme icon | 128×128 | `Ideology/Textures/UI/Ideology/Memes/IronDoctrine.png` | |
| Aethoric Enlightenment meme icon | 128×128 | `Ideology/Textures/UI/Ideology/Memes/AethoricEnlightenment.png` | |
| Swarm Covenant meme icon | 128×128 | `Ideology/Textures/UI/Ideology/Memes/SwarmCovenant.png` | |
| The Forging ritual icon | 64×64 | `Ideology/Textures/UI/Ideology/Rituals/TheForging.png` | |
| Resonance Meditation ritual icon | 64×64 | `Ideology/Textures/UI/Ideology/Rituals/ResonanceMeditation.png` | |
| The Offering ritual icon | 64×64 | `Ideology/Textures/UI/Ideology/Rituals/TheOffering.png` | |

**Section 7 subtotal: 6**

---

## Section 8 — UI & Miscellaneous (11 assets)

| Asset | Dimensions | Path | Notes |
|---|---|---|---|
| Production queue panel background | 256×64 | `UI/HUD/ProductionQueueBG.png` | Reused for all production buildings |
| Production queue unit slot | 48×48 | `UI/HUD/QueueSlot.png` | Empty slot background |
| Production queue progress bar | 256×16 | `UI/HUD/ProgressBar.png` | |
| Xenogas HUD panel | 256×32 | `UI/HUD/XenogasPanel.png` | Production vs. consumption readout bar |
| Bandwidth HUD panel | 256×32 | `UI/HUD/BandwidthPanel.png` | Commander capacity display |
| Threat level indicator (low) | 32×32 | `UI/HUD/ThreatLow.png` | Storyteller pacing HUD |
| Threat level indicator (mid) | 32×32 | `UI/HUD/ThreatMid.png` | |
| Threat level indicator (high) | 32×32 | `UI/HUD/ThreatHigh.png` | |
| Race selection page background | 1280×720 | `UI/Pages/RaceSelectBG.png` | Used in Page_ChooseRWSCORace |
| Race selection — Ironkin card | 300×400 | `UI/Pages/RaceCard_Ironkin.png` | Faction art for selection screen |
| Race selection — Aethori card | 300×400 | `UI/Pages/RaceCard_Aethori.png` | |
| Race selection — Vareth card | 300×400 | `UI/Pages/RaceCard_Vareth.png` | |

**Section 8 subtotal: 12** *(adjusted from estimate — 12 total)*

---

## Asset Count Summary

| Section | Category | Count |
|---|---|---|
| 1 | Mod identity | 4 |
| 2 | Resources & infrastructure | 11 |
| 3 | Ironkin (buildings, pawns, units) | 28 |
| 4 | Aethori (buildings, pawns, units) | 28 |
| 5 | Vareth (buildings, pawns, units) | 33 |
| 6 | Xenotypes & genes (Biotech — always loaded) | 17 |
| 7 | Ideology DLC (optional) | 6 |
| 8 | UI & miscellaneous | 12 |
| **Total** | | **139** |

---

## Placeholder Art Protocol

For internal testing through Phase 6:

- Solid color PNG at correct dimensions is acceptable
- Ironkin placeholder: `#8B6914` (dark orange-brown)
- Aethori placeholder: `#1A3A6B` (deep blue)
- Vareth placeholder: `#3D0A6B` (deep purple)
- Resource placeholders: `#4FC3F7` (light blue for Crystite), `#76FF03` (bright green for Xenogas)

Real art required before any public Steam Workshop release.

---

## Art Style Notes

See per-race aesthetic direction in [phase-4-buildings.md](phase-4-buildings.md) for detailed palette, shape language, and sound design notes. Key rules:

- **Ironkin:** Heavy, boxy, riveted. Warm gray + burnt orange. Exhaust vents and exposed machinery.
- **Aethori:** Smooth, geometric, crystalline. Deep blue + polished gold. Glowing conduit lines.
- **Vareth:** Organic, asymmetric, grown. Deep purple + sickly green. Chitin ridges and bioluminescent pulses.

Units should be immediately recognizable at small sizes (128×128 at standard zoom). Silhouette contrast between the three races is a priority — Ironkin boxy, Aethori angular-slim, Vareth irregular/organic.
