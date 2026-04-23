# Phase 7 — DLC Integration

**Depends on:** Phase 0, Phase 2, Phase 5  
**Must complete before:** (final phase — no downstream dependencies)  
**Status:** Planned

---

## DLC Dependency Summary

| DLC | Status | Reason |
|---|---|---|
| **Biotech** | **Required — Core System** | Mechanitor/mechlink for mechanoid ownership; XenotypeDef/GeneDef for racial genetics; Commander genes |
| **Ideology** | Optional | Race-specific memes and rituals; conditional folder |
| **Odyssey** | Optional | Faction ship encounters and world events; conditional folder |

Biotech content is **always loaded** — it lives in `1.6/Defs/Biotech/` and `Common/Textures/Genes/`, not behind a conditional folder. The mod will not load without Biotech.

---

## Section 1 — Biotech (Required)

### Xenotypes

Each race has a distinct `XenotypeDef` that defines their biological identity. Workers spawn with this xenotype automatically via their `PawnKindDef`.

| Race | Xenotype defName | Theme |
|---|---|---|
| Ironkin | `RWSCO_Xenotype_Forgeborn` | Industrial augmentation — reinforced skeleton, pain suppression |
| Aethori | `RWSCO_Xenotype_Luminate` | Psionic ancestry — research aptitude, reduced food need |
| Vareth | `RWSCO_Xenotype_Broodkin` | Bio-organic — rapid healing, elevated aggression, hive sense |

### XenotypeDef Template

```xml
<XenotypeDef>
  <defName>RWSCO_Xenotype_Forgeborn</defName>
  <label>Forgeborn</label>
  <description>The Ironkin worker caste. Reinforced bones, pain suppression, and exceptional construction aptitude from generations of industrial life.</description>
  <iconPath>UI/Xenotypes/Forgeborn</iconPath>
  <genes>
    <li>RWSCO_Gene_ReinforcedSkeleton</li>
    <li>RWSCO_Gene_PainSuppression_Partial</li>
    <li>RWSCO_Gene_ConstructionAptitude</li>
    <li>RWSCO_Gene_SlowMovement</li>
  </genes>
</XenotypeDef>
```

### Genes Per Race

#### Ironkin (Forgeborn)

| Gene defName | Effect | Texture |
|---|---|---|
| `RWSCO_Gene_ReinforcedSkeleton` | +30% HP | `Genes/Ironkin/ReinforcedSkeleton` |
| `RWSCO_Gene_PainSuppression_Partial` | 50% pain threshold before impairment | `Genes/Ironkin/PainSuppression` |
| `RWSCO_Gene_ConstructionAptitude` | +2 Construction skill (always-on learning) | `Genes/Ironkin/ConstructionAptitude` |
| `RWSCO_Gene_SlowMovement` | −20% move speed | `Genes/Ironkin/SlowMovement` |
| `RWSCO_Gene_IronCommander` | Built-in mechlink; base bandwidth 3; cannot perform violent work | `Genes/Ironkin/IronCommander` |

#### Aethori (Luminate)

| Gene defName | Effect | Texture |
|---|---|---|
| `RWSCO_Gene_PsionicSensitivity` | +20% research speed, psyfocus passive regen | `Genes/Aethori/PsionicSensitivity` |
| `RWSCO_Gene_ReducedFoodNeed` | Food need reduced by 30% | `Genes/Aethori/ReducedFoodNeed` |
| `RWSCO_Gene_ResearchAptitude` | +3 Research skill (always-on learning) | `Genes/Aethori/ResearchAptitude` |
| `RWSCO_Gene_Fragile` | −20% HP | `Genes/Aethori/Fragile` |
| `RWSCO_Gene_AethoriOverseer` | Built-in mechlink; base bandwidth 4; bandwidth scales with Intellectual | `Genes/Aethori/AethoriOverseer` |

#### Vareth (Broodkin)

| Gene defName | Effect | Texture |
|---|---|---|
| `RWSCO_Gene_RapidHealing` | 2× wound healing rate | `Genes/Vareth/RapidHealing` |
| `RWSCO_Gene_HiveSense` | Passive awareness of nearby Vareth animals (fluff/cosmetic in Phase 7) | `Genes/Vareth/HiveSense` |
| `RWSCO_Gene_ElevatedAggression` | −5 mood from captive care, but +10% melee damage | `Genes/Vareth/ElevatedAggression` |
| `RWSCO_Gene_LowBodyMass` | −30% carry capacity | `Genes/Vareth/LowBodyMass` |

> Note: Vareth have no Commander gene — they use the vanilla animal handler system.

### Commander Gene Detail

The `RWSCO_Gene_IronCommander` and `RWSCO_Gene_AethoriOverseer` genes function as a built-in mechlink. No surgery is required to become a Mechanitor — the pawn spawns with the mechlink capability from the gene.

```xml
<GeneDef>
  <defName>RWSCO_Gene_IronCommander</defName>
  <label>Iron Commander</label>
  <description>A genetic adaptation that interfaces directly with mechanoid control hardware. Grants the Mechanitor capability and base bandwidth without requiring a mechlink implant.</description>
  <iconPath>Genes/Ironkin/IronCommander</iconPath>
  <displayCategory>RWSCO_GeneCategory_Commander</displayCategory>
  <biostatCpx>4</biostatCpx>
  <biostatArc>1</biostatArc>
  <forcedTraits>
    <li>
      <def>Mechanitor</def>  <!-- verify trait defName in 1.6 decompile -->
    </li>
  </forcedTraits>
  <!-- Additional: suppress violent work type -->
  <suppressedPassions>
    <li>Shooting</li>
    <li>Melee</li>
  </suppressedPassions>
</GeneDef>
```

### Biotech File Layout

```
1.6/Defs/Biotech/
├── Xenotypes/
│   ├── RWSCO_Xenotype_Forgeborn.xml
│   ├── RWSCO_Xenotype_Luminate.xml
│   └── RWSCO_Xenotype_Broodkin.xml
└── Genes/
    ├── RWSCO_Genes_Ironkin.xml
    ├── RWSCO_Genes_Ironkin_Commander.xml
    ├── RWSCO_Genes_Aethori.xml
    ├── RWSCO_Genes_Aethori_Overseer.xml
    └── RWSCO_Genes_Vareth.xml

Common/Textures/Genes/
├── Ironkin/
│   ├── ReinforcedSkeleton.png       (64×64)
│   ├── PainSuppression.png          (64×64)
│   ├── ConstructionAptitude.png     (64×64)
│   ├── SlowMovement.png             (64×64)
│   └── IronCommander.png            (64×64)
├── Aethori/
│   ├── PsionicSensitivity.png       (64×64)
│   ├── ReducedFoodNeed.png          (64×64)
│   ├── ResearchAptitude.png         (64×64)
│   ├── Fragile.png                  (64×64)
│   └── AethoriOverseer.png          (64×64)
└── Vareth/
    ├── RapidHealing.png             (64×64)
    ├── HiveSense.png                (64×64)
    ├── ElevatedAggression.png       (64×64)
    └── LowBodyMass.png              (64×64)
```

### Biotech Testing Protocol

| Test | Expected |
|---|---|
| Ironkin Laborer spawns | Forgeborn xenotype, no Commander gene |
| Iron Commander spawns | Forgeborn xenotype + IronCommander gene; appears as Mechanitor |
| Aethori Architect spawns | Luminate xenotype, no Overseer gene |
| Aethori Overseer spawns | Luminate xenotype + AethoriOverseer gene; appears as Mechanitor |
| Vareth Drone spawns | Broodkin xenotype, no mechlink |
| Production building spawns Ironguard | Mechanoid auto-binds to active Iron Commander |
| Iron Commander dies | All bound mechanoids lose control (standard Biotech behavior) |
| Gene panel UI | All gene icons appear correctly; Commander genes show separate display category |

---

## Section 2 — Ideology (Optional)

Loaded via `Ideology/` conditional folder. No Ideology → this content simply doesn't exist.

### Race Memes

Each race has one `MemeDef` that fits their faction ideology:

| Race | Meme defName | Label | Theme |
|---|---|---|---|
| Ironkin | `RWSCO_Meme_IronDoctrine` | Iron Doctrine | Industrial supremacy, mechanized destiny |
| Aethori | `RWSCO_Meme_AethoricEnlightenment` | Aethoric Enlightenment | Ancient knowledge, energy mastery, order |
| Vareth | `RWSCO_Meme_SwarmCovenant` | Swarm Covenant | The hive is sacred; the individual is expendable |

### Rituals

One unique ritual per meme:

| Meme | Ritual Label | Effect |
|---|---|---|
| Iron Doctrine | The Forging | Grants +5 Construction skill for 5 days to all pawns in attendance |
| Aethoric Enlightenment | Resonance Meditation | Grants +10% research speed for 3 days to participants |
| Swarm Covenant | The Offering | Sacrifices one captive; spawns 2 tamed Gnashers as reward |

### MemeDef Template

```xml
<MemeDef>
  <defName>RWSCO_Meme_IronDoctrine</defName>
  <label>Iron Doctrine</label>
  <description>The Ironkin believe that strength through industry is the only true path. Mechanized power is destiny. Weakness is to be forged away.</description>
  <iconPath>UI/Ideology/Memes/IronDoctrine</iconPath>
  <impact>High</impact>
  <exclusionTags>
    <li>RWSCO_RaceMeme</li>
  </exclusionTags>
  <rituals>
    <li>RWSCO_Ritual_TheForging</li>
  </rituals>
</MemeDef>
```

### Ideology File Layout

```
Ideology/Defs/
├── Memes/
│   ├── RWSCO_Meme_IronDoctrine.xml
│   ├── RWSCO_Meme_AethoricEnlightenment.xml
│   └── RWSCO_Meme_SwarmCovenant.xml
└── Rituals/
    ├── RWSCO_Ritual_TheForging.xml
    ├── RWSCO_Ritual_ResonanceMeditation.xml
    └── RWSCO_Ritual_TheOffering.xml

Ideology/Textures/UI/Ideology/Memes/
├── IronDoctrine.png        (128×128)
├── AethoricEnlightenment.png (128×128)
└── SwarmCovenant.png       (128×128)
```

---

## Section 3 — Odyssey (Optional)

Loaded via `Odyssey/` conditional folder. No Odyssey → this content simply doesn't exist.

### Faction Encounters

| Race | Event Type | Label | Description |
|---|---|---|---|
| Ironkin | Orbital bombardment incident | "Ironkin Orbital Strike" | Ironkin war-satellite targets a random map area; fires 5 mortar shells over 2 days |
| Aethori | World site (derelict ruin) | "Aethori Nexus Fragment" | Ancient Aethori structure on the world map; contains Crystite cache and Aethori unit defenders |
| Vareth | Faction ship encounter | "Vareth Hive Carrier" | A Vareth-crewed bio-ship in orbit; can be raided or traded with for Gnasher eggs |

### IncidentDef Template (Ironkin Bombardment)

```xml
<IncidentDef>
  <defName>RWSCO_Incident_IronkinBombardment</defName>
  <label>Ironkin orbital strike</label>
  <category>ThreatBig</category>
  <targetTags>
    <li>Map_PlayerHome</li>
  </targetTags>
  <workerClass>RWSCO.IncidentWorker_IronkinBombardment</workerClass>
  <letterLabel>Ironkin orbital strike</letterLabel>
  <letterText>An Ironkin war-satellite has locked onto your colony. Incoming bombardment.</letterText>
  <letterDef>ThreatBig</letterDef>
</IncidentDef>
```

### Odyssey File Layout

```
Odyssey/Defs/
├── Incidents/
│   └── RWSCO_Incident_IronkinBombardment.xml
├── WorldObjects/
│   └── RWSCO_WorldSite_AethoriNexus.xml
└── FactionShips/
    └── RWSCO_FactionShip_VarethCarrier.xml

Odyssey/Source/
└── IncidentWorker_IronkinBombardment.cs
```

---

## LoadFolders.xml (complete)

```xml
<?xml version="1.0" encoding="utf-8"?>
<loadFolders>
  <v1.6>
    <li>/</li>
    <li>Common</li>
    <li>1.6</li>
    <!-- Ideology: optional -->
    <li IfModActive="Ludeon.RimWorld.Ideology">Ideology</li>
    <!-- Odyssey: optional -->
    <li IfModActive="Ludeon.RimWorld.Odyssey">Odyssey</li>
  </v1.6>
</loadFolders>
```

Biotech content in `1.6/Defs/Biotech/` loads unconditionally — no conditional folder needed because Biotech is a hard dependency declared in About.xml.

---

## Open Questions (Resolved)

- [x] **Biotech required vs. optional** — Required. Mechanoid ownership via Mechanitor is the only viable approach. Declared as hard dependency in About.xml.
- [x] **Biotech content location** — `1.6/Defs/Biotech/` and `Common/Textures/Genes/` (always loaded).

## Open Questions (Active)

- [ ] **Ideology meme exclusivity** — Should the three race memes be mutually exclusive (player can only have one), or can a mixed-race run take all three?
- [ ] **Odyssey Vareth hive ship** — Can the player board the Vareth carrier, or is it trade-only? What loot does it carry?
- [ ] **Ironkin bombardment targeting** — Does the orbital strike target random tiles, or does it "aim" at high-value structures (power conduits, production buildings)?
