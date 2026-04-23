# Phase 5 — Combat Units

**Depends on:** Phase 2, Phase 4  
**Must complete before:** Phase 6  
**Status:** Planned

> **This is the highest-complexity phase in the project.** The unit architecture and Commander system must be fully designed before Phase 4 production building code is written. Biotech is required; mechanoid ownership is solved via the Mechanitor system.

---

## Unit Architecture: Split (Confirmed)

- **Ironkin:** Owned Biotech mechanoids, controlled by Iron Commander (Mechanitor)
- **Aethori:** Owned Biotech mechanoids, controlled by Aethori Overseer (Mechanitor)
- **Vareth:** Tamed animals, controlled by Drone workers acting as animal handlers

This gives each race the most narratively coherent implementation and leverages the best-fitting existing RimWorld systems.

---

## Mechanoid Ownership — Biotech Solution

Biotech is a required dependency. Ironkin and Aethori player mechanoids use the Biotech Mechanitor system.

### Commander Pawn (Mechanitor variant)

Each of the two mechanoid races has a Commander variant — the Mechanitor of RWSCO.

| Race | Standard Worker | Commander (Mechanitor) |
|---|---|---|
| Ironkin | Laborer | Iron Commander |
| Aethori | Architect | Aethori Overseer |
| Vareth | Drone | *(no Commander — Vareth use animal handlers instead)* |

**Commander properties:**
- Has a built-in mechlink via a faction-specific gene (no surgery required)
- Bandwidth scales with Intellectual skill and research upgrades
- Cannot fight directly (same work restrictions as other workers)
- Starting colony includes 1 Commander among starting pawns

### Production Building Integration

RWSCO's production buildings spawn mechanoids and automatically bind them to the active Commander:

- `CompRWSCOProduction` spawns a mechanoid using `PawnGenerator.GeneratePawn()`
- The spawned mechanoid is bound to the active Commander via `Pawn_MechanitorTracker.TryAddMech()`
- If there is no Commander or bandwidth is full, the production building pauses with a warning gizmo
- **Bandwidth management is a real strategic constraint** — players must balance production building output against Commander capacity

### Bandwidth as Strategic Resource

- Early game: 1 Commander, limited bandwidth → small mechanoid squad
- Mid game: research upgrades increase bandwidth; second Commander unlocks
- Late game: multiple Commanders with high-bandwidth implants → full army

This mirrors a StarCraft supply cap — investment in Commanders (infrastructure) is required to support a larger force.

---

## Ironkin Combat Units (Mechanoid Model)

### Unit Roster

| Unit | Role | Size | HP | Speed |
|---|---|---|---|---|
| Ironguard | Light infantry mechanoid | 1×1 | 250 | Slow |
| Ironwall | Heavy infantry mechanoid | 1×1 | 500 | Very Slow |
| Siege Walker | Artillery mechanoid | 2×2 | 800 | Very Slow |

### Implementation

- **Parent def:** `MechanoidBase` (verify in 1.6 decompile)
- **Faction assignment:** Assigned to `RWSCO_Ironkin` faction
- **AI behavior:** Aggressive; targets structures and turrets first
- **Production:** Ironkin Factory → Ironguard/Ironwall; Siege Bay → Siege Walker

---

## Aethori Combat Units (Mechanoid Model, Energy Aesthetic)

### Unit Roster

| Unit | Role | Size | HP | Special |
|---|---|---|---|---|
| Sentinel | Ranged energy mechanoid | 1×1 | 180 | Energy shield (fast recharge) |
| Colossus | Area-damage walker | 2×2 | 450 | Shield; slow AoE attack |
| Void Lance | Long-range sniper construct | 1×1 | 140 | No shield; extreme range |

### Implementation

- Same mechanoid framework as Ironkin; differentiated by stats and `CompShield`
- Sentinels disengage when shield is depleted
- Shield recharge rate is faster than any vanilla shield — Aethori's key asymmetry

```xml
<comps>
  <li Class="CompProperties_Shield">
    <energyShieldRechargeRate>0.30</energyShieldRechargeRate>
    <energyShieldInitialFilledPct>1.0</energyShieldInitialFilledPct>
    <EnergyShieldEnergyMax>80</EnergyShieldEnergyMax>
  </li>
</comps>
```

---

## Vareth Combat Units (Animal Model)

### Unit Roster

| Unit | Role | Size | HP | Special |
|---|---|---|---|---|
| Gnasher | Melee swarm creature | 1×1 | 80 | Fast; attacks in packs |
| Stalker | Flanker/ambusher | 1×1 | 110 | High dodge; prefers exposed targets |
| Skywing | Flying attacker | 1×1 | 90 | Ignores walls; bypasses melee lines |

### Implementation

- **Parent def:** `Animal` race
- **Wildness:** `0` in `statBases` — fully tameable
  - 1.6 note: `<Wildness>` is a `StatDef` entry under `<statBases>`, not a field on `RaceProperties`
- **Production:** Spawning Pool and Skywing Roost produce juvenile Vareth that reach adulthood via rapid growth hediff
- **Player control:** Vareth Drones assigned as animal handlers; units assigned to zones

### Rapid Gestation Hediff

```xml
<HediffDef>
  <defName>RWSCO_RapidGestation</defName>
  <label>rapid gestation</label>
  <description>Accelerated biological growth driven by Vareth spawning pool chemistry.</description>
  <stages>
    <li>
      <!-- StatPart that multiplies growth rate significantly -->
    </li>
  </stages>
</HediffDef>
```

---

## The Hive Controller

The Hive Controller is the key mechanic for Vareth raids. A special Vareth humanoid pawn that directs the swarm.

- **Type:** `PawnKindDef` (humanoid, not an animal)
- **Role in raids:** Mandatory raid component; Vareth raid Lord job checks if controller is alive
- **Death effect:** Killing the Hive Controller breaks the raid — remaining animals disperse (flee or wander)
- **Stats:** High HP, does not fight directly, moves to the rear of the formation
- **Player communication:** On raid arrival: "A Vareth swarm approaches, led by a Hive Controller. Eliminate the controller to break the swarm."

---

## Raid Unit Composition

| Faction | Early Raid | Mid Raid | Late Raid |
|---|---|---|---|
| Ironkin | 4–6 Ironguard | 6 Ironguard + 2 Ironwall | 4 Ironguard + 3 Ironwall + 1 Siege Walker |
| Aethori | 6–8 Sentinel | 8 Sentinel + 2 Colossus | 6 Sentinel + 3 Colossus + 1 Void Lance |
| Vareth | 12–16 Gnasher | 14 Gnasher + 4 Stalker + Hive Controller | 10 Gnasher + 6 Stalker + 2 Skywing + Hive Controller |

---

## Technical Notes

- Mechanoid faction assignment: verify via decompile which field on `FactionDef` controls mechanoid type lists in 1.6
- Animal wildness `StatDef`: use `<Wildness>0</Wildness>` inside `<statBases>` — the old `RaceProperties.wildness` field is removed in 1.6
- Skywing (flying): check `RaceProperties.flightDef` or equivalent in 1.6
- Vareth Hive Controller Lord logic: subclass `LordJob_AssaultColony` or write custom `LordJob_VarethRaid`

---

## Open Questions (Resolved)

- [x] **Unit architecture** — Split confirmed: Ironkin/Aethori = Biotech mechanoids via Mechanitor, Vareth = tamed animals.
- [x] **Player race** — Ironkin start: 2 Laborers + 1 Iron Commander. Aethori start: 2 Architects + 1 Aethori Overseer. Vareth start: 3 Drones + 2 tamed Gnashers.
- [x] **Mechanoid ownership** — Biotech required; Commander carries mechlink gene; production buildings bind mechanoids to Commander automatically.

## Open Questions (Active)

- [ ] **Hive Controller aggression** — Do informed players beeline for the Controller, making it trivial? Consider placing it behind the swarm, or giving it a defensive escort.
- [ ] **Siege Walker special ability** — Long-range artillery barrage on a cooldown, or just a high-damage slow turret unit?
- [ ] **Commander loss** — If the player's only Commander dies, all bound mechanoids become uncontrolled. Grace period before going rogue, or standard Biotech behavior (immediate)?
