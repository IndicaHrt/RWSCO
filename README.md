# RWSCO — RimWorld StarCraft Overhaul

A full overhaul that brings the strategic depth, faction warfare, and resource tension of classic real-time strategy into RimWorld's colony sim.

---

## What Is RWSCO?

RWSCO is not a reskin. It replaces core RimWorld systems — resource economics, faction behavior, the research tree, and combat unit sourcing — with mechanics that evoke the feel of commanding an army in a slow-burn, colony-sim interpretation of genre-defining real-time strategy.

Three distinct factions wage war across the rim. Your colony sits in the middle. You will mine **Crystite** from scattered ore veins and tap **Xenogas** from rare geysers to fuel construction and unit production. Your workers build and research; your combat units fight. Raids arrive like coordinated military campaigns, not random chaos — and they escalate.

All faction names, unit names, and lore are original creative work. RWSCO is inspired by the real-time strategy genre broadly, not any single commercial property.

---

## Core Features

- **Three Asymmetric Factions**
  - **Ironkin** — Industrial military, durable mechanoid units, siege-focused, slow but devastating
  - **Aethori** — Ancient psionic civilization, fast energy constructs with shield technology, research-biased
  - **Vareth** — Bio-organic swarm, overwhelming numbers of cheap tamed creatures, directed by a Hive Controller

- **Two Strategic Resources**
  - **Crystite** — Blue ore veins scattered across the map; mined by workers; used in all construction
  - **Xenogas** — A utility resource like electricity: fixed geysers tap it, Collector buildings feed it into a network, advanced buildings consume it to operate. No physical item — manage supply vs. demand.

- **Asymmetric Combat Units** — Ironkin and Aethori field owned mechanoids via the Biotech Mechanitor system; Vareth fields tamed bio-creatures. None are standard colonist pawns.

- **Worker-Only Pawns** — Each race has worker pawns restricted to building, research, and resource gathering. They do not fight.

- **Research Tree Overhaul** — Vanilla research replaced entirely. Building production buildings unlocks research nodes; research unlocks more buildings; upgrade research improves unit attack and defense stats. Players research only their chosen race's tech path.

- **Custom Storyteller: The Commander** — Wealth-driven, paced raid campaigns. Major attacks have minimum cooldowns and post-raid recovery windows. No spam. Sieges. Allied factions may send combat assistance.

- **Biotech Required** — Each race is a distinct xenotype with faction-specific genes. Ironkin/Aethori players field owned mechanoids via the Mechanitor system; a Commander worker variant carries the mechlink. Biotech is a hard dependency, not optional.

- **Optional DLC** — Ideology adds faction memepacks and rituals; Odyssey adds faction ship events and world sites.

---

## Current Status

| Phase | Name | Status |
|---|---|---|
| 0 | Foundation | Complete |
| 1 | Resources | In Progress |
| 2 | Factions & Races | In Progress |
| 3 | Research Overhaul | Planned |
| 4 | Buildings | Planned |
| 5 | Combat Units | Planned |
| 6 | Custom Storyteller | Planned |
| 7 | DLC Integration | Planned |

---

## Installation

**Manual:**
1. Place the `RWSCO` folder in your RimWorld `Mods/` directory
2. Enable RWSCO in the mod list — load after Harmony and Biotech
3. Start a new colony (existing saves are not supported)

**Required Dependencies:**
- [Harmony](steam://url/CommunityFilePage/2009463077)
- [Biotech DLC](https://store.steampowered.com/app/1826140/RimWorld__Biotech/) — Required for mechanoid ownership (Ironkin/Aethori combat units) and the xenotype system that defines each race's genetics

**Optional DLC:** Ideology, Odyssey — RWSCO detects these automatically and loads additional content when present.

**Steam Workshop:** *(coming once initial version is published)*

---

## Compatibility

- Built for RimWorld **1.6 (Odyssey)**
- Harmony + Biotech DLC required
- Not compatible with existing saves
- Known conflicts: none yet documented — see [BLUEPRINT.md](BLUEPRINT.md) for planned compatibility patches

---

## Trademark Philosophy

RWSCO is original creative work. Every faction name, unit name, building name, resource name, and piece of lore has been written from scratch. The project draws inspiration from the real-time strategy genre as a whole — the feel of resource pressure, asymmetric factions, and escalating military campaigns — without reproducing any copyrighted names, unit designs, or intellectual property.

If a name or mechanic in this mod reminds you of something you loved, that's the goal. If it directly copies it, that's a bug worth reporting.

---

## Contributing

See [BLUEPRINT.md](BLUEPRINT.md) for the full phase roadmap and open design questions. Art contributions are especially welcome — see [docs/art-requirements.md](docs/art-requirements.md) for the complete asset list (~135 assets) with dimensions and delivery specs.

---

## License

TBD

---

## Credits

- **Author:** IndicaHrt
- **Built with:** [Harmony](https://github.com/pardeike/Harmony) · [ILSpy](https://github.com/icsharpcode/ILSpy)
