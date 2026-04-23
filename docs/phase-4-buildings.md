# Phase 4 — Buildings

**Depends on:** Phase 1, Phase 2, Phase 3  
**Must complete before:** Phase 5  
**Status:** Planned

---

## Goals

- Each race has a distinct set of buildings unlocked by Phase 3 research
- Production buildings output workers and combat units
- Defense structures are available to the player and appear in raiding faction bases
- Buildings are visually asymmetric — each race's structures are immediately recognizable
- **Crystite** is the construction material (appears in `costList`)
- **Xenogas** is an operational resource (consumed per day to stay online; no Xenogas in `costList`)

---

## Building Categories

### Category A — Command / Base Heart

The primary structure of each faction. Narrative significance: the base is centered around this building.

| Race | Building | Size | Notes |
|---|---|---|---|
| Ironkin | Iron Fortress | 3×3 | Armored command bunker with weapon emplacements |
| Aethori | Nexus Core | 3×3 | Central energy nexus, geometric crystal spire |
| Vareth | Hive Mound | 3×3 | Organic central growth node, bioluminescent |

*Open question: Does losing the Command building apply a gameplay debuff, or is it purely narrative?*

### Category B — Worker Production

Produces new worker pawns on a timer. Costs **Crystite** to build. Consumes **Xenogas** to operate. Requires Phase 3 research to unlock.

| Race | Building | Size | Produces |
|---|---|---|---|
| Ironkin | Ironkin Foundry | 2×3 | Ironkin Laborers |
| Aethori | Warp Gate | 2×2 | Aethori Architects |
| Vareth | Spawning Grotto | 2×2 | Vareth Drones |

### Category C — Combat Unit Production

Produces combat units. Requires the combat-unit research node (Phase 3). Tier 1 and Tier 2 variants.

| Race | Tier 1 Building | Tier 2 Building | Units Produced |
|---|---|---|---|
| Ironkin | Ironkin Factory | Siege Bay | Ironguard, Ironwall → Siege Walker |
| Aethori | Sentinel Gate | Void Forge | Sentinel, Colossus → Void Lance |
| Vareth | Gnasher Den | Skywing Roost | Gnashers, Stalkers → Skywings |

### Category D — Defense Structures

Available without unit research. Basic turrets unlock at Tier 1 research; advanced versions at Tier 2.

| Race | Light Turret | Heavy Turret | Shield Structure |
|---|---|---|---|
| Ironkin | Ironkin Cannon | Siege Cannon | Ironkin Bastion Wall |
| Aethori | Phase Emitter | Psi Cannon | Aethori Shield Pylon |
| Vareth | Spine Cluster | Acid Spewer | Creep Barrier |

### Category E — Resource Infrastructure

Shared across all phases. Some unlock at Tier 0 research.

| Building | Size | Function |
|---|---|---|
| Xenogas Collector | 2×2 | Placed on geyser; produces Xenogas into the network (Phase 1) |
| Crystite Hopper | 2×2 | High-capacity Crystite storage (4× standard stockpile) |

---

## Per-Race Aesthetic Direction

### Ironkin
- Heavy, boxy, industrial
- Visible machinery, bolted plating, exhaust vents
- Palette: dark gray base, burnt orange highlights, yellow warning stripes
- Sounds: clanking, hydraulic hiss, heavy machinery hum

### Aethori
- Smooth, geometric, crystalline
- Flowing energy conduits, hovering elements, perfect symmetry
- Palette: deep blue base, polished gold trim, soft white energy glow
- Sounds: harmonic resonance, quiet hum, chiming activation tones

### Vareth
- Organic, asymmetric, grown not built
- Chitin ridges, membrane panels, bioluminescent pulsing
- Palette: deep purple base, sickly green bioluminescence, dark brown carapace
- Sounds: wet chittering, organic pulsing, skittering

---

## Production Building Mechanics

Worker and unit production buildings share the same mechanic: they consume Crystite and produce a pawn or entity on a timer.

### Production Queue (C# Required)

Production buildings need a custom `ThingComp` — `CompRWSCOProduction` — that manages:

1. **Resource consumption:** Deducts **Crystite** from adjacent stockpile when production starts. Xenogas is an ongoing operational cost (the building must be online), not spent per-unit.
2. **Timer:** Counts down ticks; progress visible in building inspect panel
3. **Output:** Spawns the produced pawn/unit in a designated output cell when timer completes
4. **Queue:** Optionally allows the player to queue multiple units (up to cap)
5. **Offline behavior:** If the Xenogas network goes into deficit, production pauses (timer frozen). Resumes automatically when supply is restored.

```csharp
public class CompProperties_RWSCOProduction : CompProperties
{
    public PawnKindDef produces;
    public List<ThingDefCountClass> crystiteCost;  // Crystite cost per unit
    public float xenogasConsumption;               // Xenogas/day consumed while online
    public int productionTicks;                    // time to produce one unit
    public int maxQueueSize = 5;

    public CompProperties_RWSCOProduction() => compClass = typeof(Comp_RWSCOProduction);
}
```

---

## ThingDef Template (Ironkin Factory example)

```xml
<ThingDef ParentName="BuildingBase">
  <defName>RWSCO_Ironkin_Factory</defName>
  <label>Ironkin factory</label>
  <description>A heavy industrial facility that produces Ironguard combat mechanoids. Must be operational before combat unit research can be completed.</description>
  <thingClass>Building</thingClass>
  <graphicData>
    <texPath>Buildings/Ironkin/Factory/IronkinFactory</texPath>
    <graphicClass>Graphic_Single</graphicClass>
    <drawSize>(3, 2)</drawSize>
  </graphicData>
  <size>(3,2)</size>
  <statBases>
    <MaxHitPoints>800</MaxHitPoints>
    <Flammability>0.2</Flammability>
    <WorkToBuild>12000</WorkToBuild>
  </statBases>
  <costList>
    <RWSCO_Crystite>120</RWSCO_Crystite>
    <!-- No Xenogas in costList — Xenogas is an operational cost, not a construction cost -->
  </costList>
  <researchPrerequisites>
    <li>RWSCO_Ironkin_WorkerProduction</li>
  </researchPrerequisites>
  <comps>
    <li Class="RWSCO.CompProperties_RWSCOProduction">
      <produces>RWSCO_Ironkin_Ironguard</produces>
      <crystiteCost><li><thingDef>RWSCO_Crystite</thingDef><count>30</count></li></crystiteCost>
      <xenogasConsumption>25</xenogasConsumption>
      <productionTicks>60000</productionTicks>
      <maxQueueSize>5</maxQueueSize>
    </li>
    <li Class="CompProperties_Power">
      <compClass>CompPowerTrader</compClass>
      <basePowerConsumption>500</basePowerConsumption>
    </li>
  </comps>
  <passability>Impassable</passability>
  <pathCost>50</pathCost>
  <blockLight>true</blockLight>
  <canOverlapZones>false</canOverlapZones>
</ThingDef>
```

---

## Defense Structure Design

Turrets: use vanilla `Building_Turret` framework where possible; customize stats and appearance.

Shield structures: `CompShield` analog — generates a shield bubble of configurable radius when powered.

### Per-Race Balance

| Property | Ironkin Turrets | Aethori Turrets | Vareth Turrets |
|---|---|---|---|
| HP | Very High (800) | Medium (350) | Low (200) |
| Damage per shot | High | Medium | Low |
| Fire rate | Slow | Fast | Fast |
| Range | Long | Medium | Short |
| Build cost | Crystite-heavy | Crystite-moderate | Crystite-light |
| Xenogas consumption | Low | High (Aethori are energy-intensive) | Very Low |

Vareth defense strategy: place many cheap Spine Clusters rather than a few expensive emplacements.

---

## Faction Base Generation

Faction settlements on the world map should use RWSCO buildings where possible. This requires either:
- Referencing RWSCO buildings in `FactionDef.settlementBuildingDefs` (verify field name in 1.6 decompile)
- Or using a custom `SettlementLayoutDef` once buildings are complete

*Placeholder:* Until Phase 4 buildings exist, faction settlements use vanilla placeholder buildings. This is acceptable for testing phases 1–3.

---

## Building Count Summary

| Race | Command | Worker Prod | Unit Prod (T1+T2) | Defense (3 types) | Total |
|---|---|---|---|---|---|
| Ironkin | 1 | 1 | 2 | 3 | 7 |
| Aethori | 1 | 1 | 2 | 3 | 7 |
| Vareth | 1 | 1 | 2 | 3 | 7 |
| Shared (resource infra) | — | — | — | — | 2 |
| **Total** | | | | | **23** |

---

## Art Requirements

See [art-requirements.md](art-requirements.md) for full specs. Summary:

- 7 buildings × 3 races = 21 building textures (plus idle/active states where applicable)
- 2 shared resource infrastructure buildings = 2 textures
- All buildings: 128px per cell (2×2 = 256×256, 3×3 = 384×384)
- Some buildings need active/powered alternate texture

---

## Open Questions

- [ ] Can players mix buildings from different races (e.g., build an Aethori turret alongside Ironkin barracks)? Or is there a same-race restriction?
- [ ] Does the Command building apply a mechanical effect when destroyed? (HP debuff, morale, research speed penalty?)
- [ ] Should worker production buildings auto-produce workers up to a cap, or require manual queue input from the player?
- [ ] Are defense turrets automatically placed by faction AI during raids, or only in faction settlements?
