# Phase 3 — Research Overhaul

**Depends on:** Phase 0, Phase 2  
**Must complete before:** Phase 4  
**Status:** Planned

---

## Goals

- Research gates all production buildings and unit production
- All three factions start at equivalent tech — no faction has a head start in the tree
- Researching requires both time/points AND having the relevant production building constructed
- Upgrade research improves attack and defense stats on existing units
- The tree feels like a StarCraft tech path: linear within a race, branching into specialization
- Player sees only their chosen race's research tree

---

## Research Scope: Vanilla Replacement (Confirmed)

**Decision: Option B — Replace vanilla research entirely.**

All vanilla `ResearchProjectDef` nodes are removed via `PatchOperationRemove`. The RWSCO tree is the only research available. This creates the cleanest, most immersive experience.

**Implementation:**
- `Patches/RWSCO_RemoveVanillaResearch.xml` — removes all vanilla `ResearchProjectDef`s
- Custom `ResearchTabDef` named `RWSCO` replaces the default tab
- Warning: this will break mods that depend on vanilla research prerequisites. Document in README as a known incompatibility.

**Player race filter:** The player sees only their chosen faction's research tree (set during the Phase 2 race selection). The other two races' nodes are defined in XML but hidden in the UI via Harmony postfix on the research panel. The player can still observe what enemy factions are capable of via tooltips or a codex — but cannot research their tech.

---

## Research Tier Structure

### Tier 0 — Available Immediately (no prerequisites, no building required)

| Research Node | Cost | Description |
|---|---|---|
| Basic Resource Extraction | 400 | Unlocks Crystite ore improvements; improves mining yield |
| Faction Doctrine | 600 | Unlocks the faction's Command building; opens Tier 1 |

These nodes represent the common starting knowledge all factions share. Achievable within the first few in-game days.

### Tier 1 — Requires Tier 0 + Command Building constructed

| Research Node | Cost | Unlocks |
|---|---|---|
| Worker Production | 800 | Worker Production building (can now produce additional workers) |
| Basic Defense | 600 | Light turret, basic wall upgrades |
| Resource Infrastructure | 700 | Xenogas Collector, bulk storage buildings |

### Tier 2 — Requires Tier 1 + Tier 1 Production Building constructed

| Research Node | Cost | Unlocks |
|---|---|---|
| Combat Unit Production | 1200 | Race's Tier 1 combat unit production building |
| Unit Upgrade: Attack I | 800 | +10% attack damage for all combat units |
| Unit Upgrade: Defense I | 800 | +10% HP for all combat units |
| Advanced Defense | 900 | Heavy turret, shield generator |

### Tier 3 — Requires Tier 2 + Combat Production Building constructed

| Research Node | Cost | Unlocks |
|---|---|---|
| Elite Unit Production | 2000 | Race's Tier 2 combat unit production building |
| Unit Upgrade: Attack II | 1200 | +20% attack damage (stacks with Attack I) |
| Unit Upgrade: Defense II | 1200 | +20% HP (stacks with Defense I) |
| Race Specialization | 1500 | Race-unique unit or building (one per race) |

---

## Race-Specific Research Paths

All three races share the same tier structure, but differ in costs and flavor nodes.

### Ironkin Research Path

Emphasis: fortification, siege units, attrition combat.

- Higher Crystite costs per node; lower Xenogas consumption for buildings
- Specialization node: **Siege Protocol** — unlocks Siege Walker production, +30% range on all turrets
- Research building: `RWSCO_Ironkin_ResearchLab` — the "Engineering Bay"

### Aethori Research Path

Emphasis: shield technology, long-range energy weapons, research efficiency.

- Higher Xenogas consumption for buildings; lower Crystite costs
- Research speed bonus: Aethori Architects have a passive +20% research speed
- Specialization node: **Phase Resonance** — unlocks Void Lance production, shields recharge 50% faster
- Research building: `RWSCO_Aethori_ResearchLab` — the "Knowledge Spire"

### Vareth Research Path

Emphasis: biological upgrades, swarm size multipliers, adaptive mutation.

- Lowest cost per node; but more nodes required to reach the same tier
- Specialization node: **Rapid Gestation** — Spawning Pool produces units 40% faster, unlocks Skywing
- Research building: `RWSCO_Vareth_ResearchLab` — the "Synaptic Cluster"

---

## Unit Stat Upgrade System

Upgrade research nodes must actually modify unit stats when completed.

**Approach A — Harmony Postfix (Recommended):**
- Harmony patches the stat calculation methods (`StatWorker.GetValue` or `StatPart` hooks)
- When research is complete (`ResearchProjectDef.IsFinished`), apply a multiplier to relevant stats
- Dynamic — applies to all existing units immediately when research completes
- Requires C#

**Approach B — PatchOperation on Def XML:**
- Not viable — PatchOperations run at load time, not at runtime when research completes
- Do NOT use this approach for dynamic upgrades

### C# Upgrade Interface (Approach A sketch)

```csharp
public class StatPart_RWSCOUpgrade : StatPart
{
    public override void TransformValue(StatRequest req, ref float val)
    {
        if (!req.HasThing || req.Thing.Faction == null) return;
        if (!RWSCOFactionUtils.IsRWSCOUnit(req.Thing)) return;

        float multiplier = 1f;
        if (ResearchProjectDef.Named("RWSCO_UnitUpgrade_Attack1").IsFinished)
            multiplier += 0.10f;
        if (ResearchProjectDef.Named("RWSCO_UnitUpgrade_Attack2").IsFinished)
            multiplier += 0.20f;

        val *= multiplier;
    }
}
```

---

## ResearchProjectDef Template

```xml
<ResearchProjectDef>
  <defName>RWSCO_Ironkin_CombatProduction</defName>
  <label>combat unit production (Ironkin)</label>
  <description>Construct Ironguard mechanoids. Requires an Ironkin Factory to be operational before research can be completed.</description>
  <baseCost>1200</baseCost>
  <techLevel>Spacer</techLevel>
  <prerequisites>
    <li>RWSCO_Ironkin_WorkerProduction</li>
  </prerequisites>
  <requiredResearchBuilding>RWSCO_Ironkin_Factory</requiredResearchBuilding>
  <tab>RWSCO</tab>
  <researchViewX>4</researchViewX>
  <researchViewY>1</researchViewY>
</ResearchProjectDef>
```

**Key field:** `requiredResearchBuilding` — the player must have this building constructed on their map before the research can be completed. Confirm this field exists in 1.6 by decompiling `ResearchProjectDef` in Assembly-CSharp.dll.

---

## Research Tab

```xml
<ResearchTabDef>
  <defName>RWSCO</defName>
  <label>RWSCO</label>
</ResearchTabDef>
```

---

## Technical Notes

- **Race filter:** Harmony postfix on `MainTabWindow_Research` hides nodes belonging to other races. Check `GameComponent_RWSCOPlayerRace.SelectedRace`.
- **Vanilla removal:** `PatchOperationRemove` on all vanilla `ResearchProjectDef`s. Test carefully — some vanilla buildings/comps have soft research dependencies.
- `researchViewX`/`researchViewY`: all three race trees occupy separate Y-bands (e.g., Ironkin Y 0–3, Aethori Y 4–7, Vareth Y 8–11) so they render cleanly even if only one is visible.
- Stat upgrade `StatPart`: add via PatchOperation to `StatDef` entries for `MeleeDPS`, `ShootingAccuracyPawn`, and relevant unit stat definitions.

---

## Open Questions (Resolved)

- [x] **Research scope** — Replace vanilla entirely (Option B). Confirmed.
- [x] **Player race research** — Player researches ONLY their chosen race's tree. Other trees exist in XML but are hidden.

## Open Questions (Active)

- [ ] **Shared research nodes** — Are there universal Tier 0 nodes (e.g., "Basic Resource Extraction") shared across all races regardless of choice? Probably yes for 1–2 truly universal nodes.
- [ ] **Research speed** — Does the Aethori research bonus apply only when playing as Aethori, or whenever an Aethori Architect pawn does research in any colony?
