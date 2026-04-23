# Phase 1 — Resources

**Depends on:** Phase 0  
**Must complete before:** Phase 4 (buildings reference Crystite in costList; buildings reference Xenogas consumption)  
**Status:** Planned

---

## Goals

- Two strategic resources exist in the world
- Crystite is a physical material: mined by workers, stored in stockpiles, spent in building construction
- Xenogas is a virtual utility: produced by Collectors on fixed geysers, consumed by advanced buildings to operate — no physical item, no hauling, managed like a power grid
- Workers mine Crystite; Xenogas flows automatically through the network

---

## Resource 1: Crystite

**Flavor:** Blue-veined crystalline ore formed by ancient mineral deposits. Dense and versatile — the primary construction material for all factions.

### Implementation

- **Type:** `ThingDef` with parent `ResourceRockDef` (handles ore vein clustering)
- **Spawning:** Appears as ore veins via standard map generation — no custom GenStep needed
- **Harvesting:** Uses vanilla `Mining` work type; no new C# required
- **Stack size:** 75 (matches Steel for balance reference)
- **Market value:** ~1.5× Steel (Crystite is faction-tech material, not mass commodity)
- **Beauty/cleanliness:** Neutral — it's ore, not decor

### ThingDef Sketch

```xml
<ThingDef ParentName="ResourceRockBase">
  <defName>RWSCO_Crystite</defName>
  <label>crystite</label>
  <description>Dense crystalline ore common across the rim. Required for all RWSCO faction construction.</description>
  <graphicData>
    <texPath>Resources/CrystiteChunk</texPath>
    <graphicClass>Graphic_Single</graphicClass>
  </graphicData>
  <statBases>
    <MarketValue>3.5</MarketValue>
    <Mass>0.6</Mass>
  </statBases>
  <stackLimit>75</stackLimit>
  <tradeTags><li>Exotic</li></tradeTags>
</ThingDef>

<ThingDef ParentName="RockBase">
  <defName>RWSCO_CrystiteRock</defName>
  <label>crystite ore</label>
  <description>An ore vein rich in crystite crystal.</description>
  <!-- References RWSCO_Crystite as drop -->
</ThingDef>
```

### Map Generation Tuning

- Frequency: slightly rarer than Steel but still common — 3–4 veins per average map
- Cluster size: 6–10 tiles per vein
- Players should feel mild pressure but not constant shortage in the early game

---

## Resource 2: Xenogas

**Flavor:** A volatile energy-rich gas that seeps from subsurface fissures in fixed locations. Cannot be moved or created — only tapped. Flows through the colony's infrastructure like electricity, powering advanced production.

**Design:** Xenogas works exactly like RimWorld's power system. There is no physical Xenogas item. No hauling. No stockpile. Workers do not interact with it. The Collector on a geyser produces Xenogas into a colony-wide network; buildings that need it draw from that network to operate. If production falls short of consumption, consumer buildings go offline — just like a power shortage.

### Part A — The Xenogas Geyser (fixed world structure)

- **Type:** `ThingDef` building, similar to `SteamGeyser`
- **Placed by:** Map generation — fixed position, cannot be deconstructed or moved
- **Passability:** Impassable (like a SteamGeyser)
- **Appearance:** Animated vent with green-tinted gas particles rising from the ground
- **Sound:** Ambient hiss — use `CompProperties_AmbientSound` (not the deprecated `soundAmbient` field — 1.6 breaking change)
- **Frequency:** 1–2 per map maximum. Xenogas is the scarce bottleneck resource of the entire mod.

### Part B — The Xenogas Collector (player-built)

- **Type:** `ThingDef` building placed ON TOP of a Xenogas Geyser tile by the player
- **Placement requirement:** `PlaceWorker` enforces placement on geyser tile only; shows rejection message otherwise
- **Power:** Requires electrical power to operate (no power = no Xenogas production)
- **Output:** Produces **N Xenogas/day** into the colony Xenogas network — a virtual output with no physical item

### The Xenogas Network (C# Required)

Modeled after RimWorld's `PowerNet` system:

```
Geyser → Collector → [Xenogas Network] → Consumer Buildings
```

**MVP implementation — Global Colony Balance:**
For Phase 1, implement as a simple global balance tracked by a `GameComponent`:
- `GameComponent_RWSCOXenogasNet` tracks total production (sum of all online Collectors) vs. total consumption (sum of all active consumer buildings)
- If `production >= consumption`: all consumer buildings operate normally
- If `production < consumption`: consumer buildings go offline in priority order (lowest-priority buildings shut down first, like power)
- The net Xenogas balance is displayed in a HUD element (see UI art requirements)

**Future enhancement:** True grid routing (buildings only receive Xenogas if connected via pipes/conduits), analogous to full PowerNet. Defer to Phase 4+ polish.

### Xenogas Production and Consumption Values (design targets)

| Source | Rate |
|---|---|
| Xenogas Collector (on geyser) | +50 Xenogas/day |
| Worker Production buildings | -15 Xenogas/day |
| Combat Unit Production (Tier 1) | -25 Xenogas/day |
| Combat Unit Production (Tier 2) | -40 Xenogas/day |
| Aethori buildings (higher consumption) | +20% above standard rate |

*Values are design targets — tune during Phase 4 playtesting.*

---

## Integration with Construction

- **Construction costs:** All Phase 4 buildings cost **Crystite only** to build. Xenogas is not spent on construction.
- **Operational costs:** Advanced buildings have a Xenogas consumption rate (Xenogas/day) required to stay online.
- Early-tier buildings (Command, basic defense): Crystite cost only; no Xenogas required
- Mid-tier buildings (Worker production, Tier 1 units): Crystite cost + ongoing Xenogas consumption
- Late-tier buildings (Tier 2 units, elite structures): Crystite cost + heavy Xenogas consumption
- Crystite is tradeable; Xenogas cannot be traded (it is infrastructure, not a commodity)

---

## Technical Notes

- `ResourceRockDef` parent handles Crystite ore clustering automatically
- Geyser placement: use `GenStep_ScatterThings` in the `MapGeneratorDef` or a `BiomeDef` reference; inspect vanilla SteamGeyser placement for the exact approach
- Collector `PlaceWorker`: check the geyser's `ThingDef.defName` on the placement cell — deny placement elsewhere with a rejection message
- `GameComponent_RWSCOXenogasNet`: must call `ExposeData()` to save/load production and consumption tracking
- 1.6 breaking change: `<soundAmbient>` on buildings does nothing; use `CompProperties_AmbientSound` ThingComp instead
- Xenogas HUD display: custom overlay (or `MainTabWindow` extension) showing production vs. consumption, similar to the power efficiency display

---

## Art Requirements

| Asset | Dimensions | Notes |
|---|---|---|
| Crystite chunk (item) | 64×64 | Blue crystalline chunk; inventory/stockpile icon |
| Crystite ore vein (map) | 128×128 | Embedded in rock face; lit blue-white |
| Crystite UI icon | 32×32 | Used in costList display and research UI |
| Xenogas geyser (idle) | 128×128 | Ground vent, no gas animation |
| Xenogas geyser (frame A) | 128×128 | Gas venting animation frame 1 |
| Xenogas geyser (frame B) | 128×128 | Gas venting animation frame 2 |
| Xenogas geyser (frame C) | 128×128 | Gas venting animation frame 3 |
| Xenogas Collector (idle) | 256×256 (2×2) | Powered down / no geyser |
| Xenogas Collector (active) | 256×256 (2×2) | Online and producing |
| Xenogas network HUD icon | 32×32 | Small icon for the HUD production/consumption display |

---

## Open Questions (Resolved)

- [x] **Xenogas collection** — Passive utility network like electricity. No physical item.

## Open Questions (Active)

- [ ] Should Xenogas Collectors be destroyable by raids? (Geysers are permanent world structures; Collectors are player-built and vulnerable — this is probably correct behavior, and adds strategic importance to defending them.)
- [ ] Crystite refinement? (Raw → refined tier for late buildings) — Defer to Phase 4 if needed
