# Phase 2 — Factions & Races

**Depends on:** Phase 0  
**Must complete before:** Phase 5, Phase 6  
**Status:** Planned

---

## Goals

- Three `FactionDef`s that appear on the world map and raid the player
- Each faction has worker `PawnKindDef`s restricted to non-combat work, plus a Commander variant for Ironkin/Aethori
- All three factions start at equivalent tech level — no faction has a head start
- Player selects their race at game start; selection determines starting pawns and research tree
- All names and lore are original and trademark-safe

---

## Race Overview

| Race | Theme | Workers | Commander | Unit Style |
|---|---|---|---|---|
| **Ironkin** | Industrial military | Laborers | Iron Commander | Mechanoids: slow, durable, high firepower |
| **Aethori** | Psionic ancient order | Architects | Aethori Overseer | Mechanoids: fast, fragile, energy-shielded |
| **Vareth** | Bio-organic swarm | Drones (human pawns) | *(none — animal handlers instead)* | Tamed animals: cheap, numerous, swarm tactics |

---

## Faction Lore

### Ironkin

The Ironkin are a militarized human civilization that long ago merged their society with heavy industry. Their cities are fortress-factories. Their workers are Laborers — stocky, armored people trained to build and maintain. Their Iron Commanders oversee the mechanized forces: Ironguard units and Siege Walkers that advance slowly but absorb enormous punishment. Ironkin raids feel like the approach of a tank column: visible from a distance, slow, and overwhelming once they arrive.

*Palette:* Dark gray and burnt orange. Heavy plating. Visible gears and exhaust ports.

### Aethori

The Aethori are an ancient civilization whose mastery of energy manipulation borders on the metaphysical. Their workers — Architects — move with uncanny precision, assembling crystalline structures without visible tools. Their Overseers direct combat constructs that move fast, strike hard, and phase behind energy shields that recharge quickly after disengagement. Aethori raids are precise: a strike force appears, inflicts maximum damage, and withdraws before reinforcements arrive.

*Palette:* Deep blue and polished gold. Smooth geometric forms. Glowing conduit lines.

### Vareth

The Vareth are not simply numerous — they are organized. Behind every swarm is a Hive Controller, a Vareth coordinator whose synaptic link gives direction to what would otherwise be feral creatures. Their Drone workers are humanoid, their combat forces are biological creatures. Vareth raids begin with a probing swarm followed by a larger, more deliberate surge once weaknesses are identified. Killing the Hive Controller during a raid breaks the coordination and causes the swarm to disperse.

*Palette:* Deep purple and sickly green. Organic curves. Bioluminescent accent glow.

---

## FactionDef Specifications (per race)

All three factions share these properties:
- `techLevel: Spacer` — equal starting point
- `settlementGenerationWeights`: tuned so all three appear reliably on a standard world
- `requiredCountAtGameStart: 1` — guarantees each faction exists on every world
- Initial relation to player: **Hostile** (they are raiding factions)
- Initial relation to each other: **Hostile** (three-way war)
- `permanentEnemy: false` — diplomacy is possible (see Alliance System below)

```xml
<!-- Example: Ironkin -->
<FactionDef>
  <defName>RWSCO_Ironkin</defName>
  <label>Ironkin</label>
  <description>An industrial military civilization that fields mechanized units and advances with crushing force. They seek to dominate resource-rich worlds — but they respect strength, and may be persuaded to trade with a colony that proves its worth.</description>
  <techLevel>Spacer</techLevel>
  <settlementGenerationWeights>
    <li>
      <biome>TemperateForest</biome>
      <weight>1</weight>
    </li>
  </settlementGenerationWeights>
  <colorDef>RWSCO_IronkinColor</colorDef>
  <factionNameMaker>RWSCO_IronkinNameMaker</factionNameMaker>
  <settlementNameMaker>RWSCO_IronkinSettlementNameMaker</settlementNameMaker>
  <requiredCountAtGameStart>1</requiredCountAtGameStart>
  <maxCountAtGameStart>3</maxCountAtGameStart>
  <permanentEnemy>false</permanentEnemy>
</FactionDef>
```

### Alliance System

Players can build goodwill with any RWSCO faction through trade and quests, just like vanilla RimWorld factions. The alliance dynamics:

- **Hostile → Neutral:** Achieved through repeated positive interactions (trade caravans, fulfilled quests)
- **Neutral → Ally:** Requires sustained goodwill above the alliance threshold. At ally status, the faction may send combat aid during raids from the other two factions — analogous to vanilla ally assistance
- **The Commander storyteller** (Phase 6) respects alliance status: an allied faction is removed from the raid pool and will never send attacks while allied

**Design note:** The player is always in a three-way war — they can ally with one faction to reduce raid pressure, but that ally will remain hostile to the other two. Managing a single alliance while handling raids from two factions is the intended mid-game tension.

---

## Worker PawnKindDef Specifications

Workers are restricted to non-combat roles. They are the only pawns that gather resources, build structures, and conduct research.

### Common Properties (all races)

```xml
<PawnKindDef>
  <disabledWorkTags>
    <li>Violent</li>
    <li>Firefighting</li>
  </disabledWorkTags>
  <combatPower>35</combatPower>   <!-- Low — workers are not fighters -->
  <isFighter>false</isFighter>
</PawnKindDef>
```

### Ironkin Laborer

- **Role:** Durable construction specialist
- **Skill bias:** Construction 8, Mining 7, Research 4
- **Stats:** High HP, slow movement, high carry weight
- **Gear:** Heavy work suit (no weapons), mining helmet
- **Xenotype:** Forgeborn — reinforced skeleton, pain suppression, construction aptitude

### Iron Commander *(Mechanitor variant)*

- **Role:** Mechanoid controller — directs all Ironkin combat units
- **Skill bias:** Intellectual 7, Construction 5
- **Special:** Carries Iron Commander gene (mechlink + base bandwidth); cannot fight directly
- **Bandwidth:** Scales with Intellectual skill and research upgrades
- **Xenotype:** Forgeborn with additional Iron Commander gene

### Aethori Architect

- **Role:** Fast and precise researcher/builder
- **Skill bias:** Research 9, Construction 6, Mining 5
- **Stats:** Low HP, fast movement, moderate carry weight
- **Gear:** Flowing energy-infused robes, psionic focus tool
- **Xenotype:** Luminate — psionic sensitivity, reduced food need, research aptitude

### Aethori Overseer *(Mechanitor variant)*

- **Role:** Mechanoid controller — directs all Aethori combat constructs
- **Skill bias:** Intellectual 9, Research 6
- **Special:** Carries Aethori Overseer gene (mechlink); bandwidth may scale with psyfocus
- **Xenotype:** Luminate with additional Aethori Overseer gene

### Vareth Drone

- **Role:** Expendable and numerous
- **Skill bias:** Mining 6, Hauling 8, Construction 5, Research 3
- **Stats:** Low HP, fast movement, low carry weight — but faction generates more of them
- **Gear:** Minimal chitin-plated work garb
- **Xenotype:** Broodkin — rapid healing, elevated aggression, hive sense
- **No Commander variant** — Vareth combat animals are controlled via the vanilla animal handler system

---

## Race Asymmetry Summary

| Property | Ironkin Laborer | Aethori Architect | Vareth Drone |
|---|---|---|---|
| HP | High | Low | Low |
| Move speed | Slow | Fast | Fast |
| Carry capacity | High | Moderate | Low |
| Research skill bias | Low | High | None |
| Construction skill bias | High | Moderate | Low |
| Mining skill bias | High | Moderate | High |
| Per-raid count | Few | Few | Many |

---

## Player Race Selection

Race selection happens at game start — similar to how ideology is chosen before the colony launches.

**Mechanism:** A custom `Page_ChooseRWSCORace` scenario page (C# required, extends `Page`) presents the three factions with their lore descriptions. The player's choice:

1. Sets starting pawns to that race's `PawnKindDef`s
2. Unlocks only that race's research tree (the other two trees are visible but locked)
3. Determines which production buildings the player can construct
4. Assigns the appropriate `XenotypeDef` to all starting pawns

**Starting scenarios per race:**

| Race | Starting Pawns | Starting Equipment | Starting Animals |
|---|---|---|---|
| Ironkin | 2 Laborers + 1 Iron Commander | Tools, basic rations, building materials | None |
| Aethori | 2 Architects + 1 Aethori Overseer | Tools, energy cells, research data | None |
| Vareth | 3 Drones | Tools, minimal rations | 2 tamed Gnashers |

**Implementation note:** Store the selected race in `GameComponent_RWSCOPlayerRace`. All systems (research filter, production buildings, storyteller) check this at runtime.

---

## Naming Conventions

### Ironkin
- Settlements: compound industrial names — *Iron Bastion, Forge Point, The Redoubt, Hammer Gate*
- Pawns: short Germanic-influenced names — *Brack, Vorn, Helde, Stenn*

### Aethori
- Settlements: flowing vowel-heavy invented names — *Aethys Spire, Vael Kor, Luminara, Sorell Gate*
- Pawns: musical multi-syllable names — *Erael, Sorvynn, Kalethi, Voluras*

### Vareth
- Settlements: short guttural biological names — *Broodmaw, Slither Deep, The Festering, Gnash Hollow*
- Pawns: two-syllable chittering names — *Vreth, Skaal, Gnur, Tach*

---

## Technical Notes

- `FactionDef.permanentEnemy: false` — allows goodwill building and ally status
- `maxCountAtGameStart` controls how many settlements appear; 2–3 per faction gives the world a contested feel
- `settlementGenerationWeights` should cover multiple biomes so factions appear across diverse worlds
- Faction color definitions: separate `ColorDef` Defs in `Defs/ColorDefs/RWSCO_FactionColors.xml`
- Name generators: `RulePackDef` entries in `Defs/RulePackDefs/RWSCO_Names.xml`
- Race selection page: `Page_ChooseRWSCORace` → stores result in `GameComponent_RWSCOPlayerRace`; all phase systems check `GameComponent_RWSCOPlayerRace.SelectedRace`

---

## Art Requirements

| Asset | Dimensions | Notes |
|---|---|---|
| Ironkin faction icon | 64×64 | Gear/industrial emblem |
| Aethori faction icon | 64×64 | Geometric energy motif |
| Vareth faction icon | 64×64 | Organic chitin/eye motif |
| Ironkin Laborer body (south + north) | 128×128 each | Worker pawn |
| Ironkin Laborer head | 64×64 | Armored helmet |
| Ironkin Laborer apparel overlay | 128×128 | Heavy work suit layer |
| Aethori Architect body (south + north) | 128×128 each | Slender robed silhouette |
| Aethori Architect head | 64×64 | Hood with glowing eye-slit |
| Aethori Architect apparel overlay | 128×128 | Energy-infused robe layer |
| Vareth Drone body (south + north) | 128×128 each | Hunched, carapace shoulders |
| Vareth Drone head | 64×64 | Chitinous helmet, small |
| Vareth Drone apparel overlay | 128×128 | Chitin work garb |

*(Commander/Overseer variants share the worker body; distinguished by apparel or minor head variant)*

---

## Open Questions (Resolved)

- [x] **Alliance system** — Yes, goodwill-based; allied faction assists during raids and is excluded from the raid pool.
- [x] **Player starting faction** — Starting choice at game start. Vareth start includes 2 tamed Gnashers. Ironkin/Aethori each start with 1 Commander.

## Open Questions (Active)

- [ ] **Vareth worker gender/biology** — Are Drones a distinct "gender" or do they follow vanilla human rules?
- [ ] **Faction settlement structure** — Do faction bases use custom buildings (Phase 4) in their world settlements, or vanilla placeholder buildings until Phase 4 is complete?
