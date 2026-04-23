# RWSCO — Master Blueprint

## Vision

RWSCO transforms RimWorld into a colony-sim interpretation of asymmetric faction warfare. Three factions — the industrial Ironkin, the ancient Aethori, and the swarming Vareth — contest the rim. The player manages workers, builds infrastructure, researches unit upgrades, and weathers escalating military campaigns.

The experience should feel like commanding a base in a real-time strategy game, but played at RimWorld's deliberate pace: hours between major attacks, meaningful decisions about where to mine, when to expand, and which research path to prioritize. Not a frantic RTS clone — a slow-burn strategic colony that happens to feel like one.

---

## Design Pillars

1. **Resource Tension** — Crystite is the physical construction material; Xenogas is a virtual utility network (like electricity). Buildings consume Xenogas to operate. If your network runs dry, advanced production halts. Controlling and defending geysers is a strategic priority throughout the game.

2. **Faction Asymmetry** — Ironkin are slow, durable, high-firepower. Aethori are fast, fragile, energy-shielded. Vareth are cheap and numerous. Each faction requires different counter-strategies from the player.

3. **Asymmetric Unit Architecture** — Ironkin and Aethori field owned mechanoids (Biotech Mechanitor system). Vareth field tamed bio-creatures. The player interacts with these differently depending on which faction they face — and which race they play.

4. **Paced Threat Escalation** — The Commander storyteller sends deliberate campaigns, not random spam. Raids scale with colony wealth. Recovery windows exist between major attacks. The player should feel pressure, not exhaustion.

---

## Phase Dependency

```
Phase 0 (Foundation)
    │
    ├─→ Phase 1 (Resources)
    │       │
    │       └─────────────────────────────────────┐
    │                                             │
    ├─→ Phase 2 (Factions) ──────────────────┐   │
    │       │                                │   │
    ├─→ Phase 3 (Research) ──────────────┐   │   │
    │                                    │   │   │
    │                          Phase 4 (Buildings)
    │                          ← requires 1 + 2 + 3
    │                                    │
    │                          Phase 5 (Combat Units)
    │                          ← requires 2 + 4
    │                                    │
    │                          Phase 6 (Storyteller)
    │                          ← requires 2 + 5
    │                                    │
    └─────────────────────────── Phase 7 (DLC)
                                ← requires all phases
```

---

## Phase Summary

| Phase | Name | Key Deliverables | Depends On | Status |
|---|---|---|---|---|
| 0 | Foundation | About.xml, LoadFolders.xml, C# project scaffold | — | Planned |
| 1 | Resources | Crystite ore nodes, Xenogas geyser + Collector network | 0 | Planned |
| 2 | Factions & Races | Three FactionDefs, worker + Commander PawnKindDefs, race selection | 0 | Planned |
| 3 | Research Overhaul | Vanilla research replaced, race-locked trees, stat upgrade system | 0, 2 | Planned |
| 4 | Buildings | 5 building categories per race, production queue ThingComp | 1, 2, 3 | Planned |
| 5 | Combat Units | Mechanoids via Biotech (Ironkin/Aethori), animals (Vareth), Hive Controller | 2, 4 | Planned |
| 6 | Storyteller | RWSCO_Commander StorytellerDef + C# class, raid scaling, ally assistance | 2, 5 | Planned |
| 7 | DLC Integration | Biotech xenotypes/genes (core), Ideology memepacks, Odyssey events | All | Planned |

---

## Design Decisions (Resolved)

- [x] **Author handle** — `IndicaHrt.RWSCO`
- [x] **Xenogas collection** — Passive utility network like electricity. No physical item. Collectors on geysers produce Xenogas/day into a colony-wide network; buildings consume from it to operate. If the network runs dry, consumer buildings go offline.
- [x] **Research scope** — Replace vanilla research entirely (Option B). Player sees only their chosen race's tree. Vanilla nodes removed via `PatchOperationRemove`.
- [x] **Player faction alliance** — Yes, goodwill-based. Players can build diplomatic standing through trade and quests. At alliance threshold, that faction is excluded from raids and may send aid (30% chance per raid).
- [x] **Unit architecture** — Split: Ironkin + Aethori = owned Biotech mechanoids via Commander/Mechanitor pawn; Vareth = tamed animals.
- [x] **Player race selection** — Starting choice (like ideology), via `Page_ChooseRWSCORace` scenario page. Ironkin start: 2 Laborers + 1 Iron Commander. Aethori start: 2 Architects + 1 Aethori Overseer. Vareth start: 3 Drones + 2 tamed Gnashers.
- [x] **Biotech** — **Required dependency**, not optional. Provides mechanoid ownership (Mechanitor/mechlink) and xenotype system. Content lives in `1.6/` always loaded.

## Open Design Questions

- [ ] **Vareth creep** — Should Vareth buildings and units spread a ground texture (organic creep) that modifies the terrain visually? Adds atmosphere; adds significant implementation complexity. Defer to Phase 7+.
- [ ] **Commander loss** — If the player's only Commander dies, all bound mechanoids become uncontrolled. Grace period before going rogue, or standard Biotech behavior?
- [ ] **Post-game raid scaling** — Hard cap on threat points, or soft cap with composition changes (more elite units rather than more total)?

---

## Phase Documents

- [Phase 0 — Foundation](docs/phase-0-foundation.md)
- [Phase 1 — Resources](docs/phase-1-resources.md)
- [Phase 2 — Factions & Races](docs/phase-2-factions.md)
- [Phase 3 — Research Overhaul](docs/phase-3-research.md)
- [Phase 4 — Buildings](docs/phase-4-buildings.md)
- [Phase 5 — Combat Units](docs/phase-5-combat-units.md)
- [Phase 6 — Custom Storyteller](docs/phase-6-storyteller.md)
- [Phase 7 — DLC Integration](docs/phase-7-dlc-integration.md)

---

## Art

No phase is considered complete until its art assets are delivered and integrated. See [docs/art-requirements.md](docs/art-requirements.md) for the full enumerated list (~135 assets) with dimensions, path conventions, and delivery specs.

**Recommendation:** Hand off art-requirements.md to an artist at the start of Phase 3, so delivery doesn't block Phase 6 production.
