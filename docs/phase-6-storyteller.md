# Phase 6 — Commander Storyteller

**Depends on:** Phase 2, Phase 5  
**Must complete before:** Phase 7  
**Status:** Planned

---

## Goals

- A custom storyteller that feels like commanding a campaign, not surviving random chaos
- Raid frequency and strength scale with colony wealth, time elapsed, and recent kill ratios
- Allied factions are excluded from the raid pool and may send assistance instead
- Multi-faction raids escalate pressure in the late game
- Player-configurable difficulty sliders via ModSettings

---

## StorytellerDef

```xml
<StorytellerDef>
  <defName>RWSCO_Commander</defName>
  <label>Commander</label>
  <description>A calculated adversary who probes for weakness before committing to full assault. Enemy factions coordinate their attacks — but can be turned through diplomacy. Recommended for players who want a StarCraft-style campaign feel.</description>
  <portraitLarge>UI/Storytellers/Commander_Large</portraitLarge>
  <portraitTiny>UI/Storytellers/Commander_Tiny</portraitTiny>
  <listOrder>100</listOrder>
  <comps>
    <li Class="RWSCO.StorytellerCompProperties_RWSCORaids">
      <minDaysBetweenMajorRaids>10</minDaysBetweenMajorRaids>
      <minDaysBetweenMinorRaids>3</minDaysBetweenMinorRaids>
      <postRaidRecoveryDays>5</postRaidRecoveryDays>
      <allyAssistChance>0.30</allyAssistChance>
      <multiFactionRaidWealthThreshold>80000</multiFactionRaidWealthThreshold>
    </li>
  </comps>
</StorytellerDef>
```

---

## C# Architecture

### StorytellerComp_RWSCORaids

Extends `StorytellerComp`. Override `MakeIntervalIncidents()` to control raid cadence.

```csharp
public class StorytellerCompProperties_RWSCORaids : StorytellerCompProperties
{
    public float minDaysBetweenMajorRaids = 10f;
    public float minDaysBetweenMinorRaids = 3f;
    public float postRaidRecoveryDays = 5f;
    public float allyAssistChance = 0.30f;
    public float multiFactionRaidWealthThreshold = 80000f;

    public StorytellerCompProperties_RWSCORaids()
        => compClass = typeof(StorytellerComp_RWSCORaids);
}

public class StorytellerComp_RWSCORaids : StorytellerComp
{
    private int lastMajorRaidTick = -99999;
    private int lastMinorRaidTick = -99999;
    private int lastRaidEndTick   = -99999;

    public override IEnumerable<FiringIncident> MakeIntervalIncidents(IIncidentTarget target)
    {
        if (!ReadyForNextRaid(target)) yield break;

        var faction = SelectRaidingFaction();
        if (faction == null) yield break;

        float points = CalcThreatPoints(target);
        bool isMajor = points >= 600f;

        var parms = StorytellerUtility.DefaultParmsNow(
            IncidentCategoryDefOf.ThreatBig, target);
        parms.faction = faction;
        parms.points = points;

        yield return new FiringIncident(IncidentDefOf.RaidEnemy, this, parms);

        if (isMajor) lastMajorRaidTick = Find.TickManager.TicksGame;
        else         lastMinorRaidTick = Find.TickManager.TicksGame;

        TryFireAllyAssistance(target, faction);
    }
}
```

### SelectRaidingFaction()

Respects the alliance system: allied factions are never selected to raid.

```csharp
private Faction SelectRaidingFaction()
{
    var candidates = new List<Faction>();
    foreach (var faction in Find.FactionManager.AllFactions)
    {
        if (!RWSCOFactionUtils.IsRWSCOFaction(faction)) continue;
        if (faction.defeated) continue;
        // Exclude allied factions — they will assist instead
        if (faction.PlayerRelationKind == FactionRelationKind.Ally) continue;
        candidates.Add(faction);
    }
    return candidates.Count == 0 ? null : candidates.RandomElement();
}
```

### TryFireAllyAssistance()

After each hostile raid, all allied RWSCO factions have a 30% chance to send combat aid.

```csharp
private void TryFireAllyAssistance(IIncidentTarget target, Faction raidingFaction)
{
    foreach (var faction in Find.FactionManager.AllFactions)
    {
        if (!RWSCOFactionUtils.IsRWSCOFaction(faction)) continue;
        if (faction == raidingFaction) continue;
        if (faction.PlayerRelationKind != FactionRelationKind.Ally) continue;
        if (Rand.Value > Props.allyAssistChance) continue;

        var parms = StorytellerUtility.DefaultParmsNow(
            IncidentCategoryDefOf.ThreatBig, target);
        parms.faction = faction;
        parms.points = CalcThreatPoints(target) * 0.5f;

        // Ally sends reinforcements — friendly incidentDef TBD
        // Placeholder: use a custom IncidentDef_RWSCOAllyAssist
        Find.LetterStack.ReceiveLetter(
            "RWSCO_AllyAssist_Label".Translate(faction.Name),
            "RWSCO_AllyAssist_Desc".Translate(faction.Name),
            LetterDefOf.PositiveEvent);
    }
}
```

---

## Threat Point Scaling Formula

```
ThreatPoints = BaseWealthFactor × WealthTier × TimeRamp × KillRatioFactor × GlobalMultiplier
```

### Variables

| Variable | Description | Formula |
|---|---|---|
| `BaseWealthFactor` | Scales with colony wealth | `Mathf.Sqrt(colonyWealth / 10000f) × 100f` |
| `WealthTier` | Step function preventing runaway scaling | Clamped 50–2000 |
| `TimeRamp` | Gradually increases over in-game years | `1f + (daysSinceStart / 180f) × 0.5f` |
| `KillRatioFactor` | Reduces pressure after costly raids | `Lerp(0.6f, 1.2f, recentKillRatio)` |
| `GlobalMultiplier` | Player-configured ModSettings slider | Default: 1.0 |

```csharp
private float CalcThreatPoints(IIncidentTarget target)
{
    var map = target as Map;
    if (map == null) return 500f;

    float wealth = map.wealthWatcher.WealthTotal;
    float wealthFactor = Mathf.Sqrt(wealth / 10000f) * 100f;
    wealthFactor = Mathf.Clamp(wealthFactor, 50f, 2000f);

    float daysSinceStart = Find.TickManager.TicksGame / 60000f;
    float timeRamp = 1f + (daysSinceStart / 180f) * 0.5f;

    float killRatioFactor = Mathf.Lerp(0.6f, 1.2f, RecentKillRatio());

    float points = wealthFactor * timeRamp * killRatioFactor
                 * RWSCOSettings.ThreatPointMultiplier;

    return Mathf.Clamp(points, 50f, 10000f);
}
```

---

## Pacing Rules

| Rule | Value | Notes |
|---|---|---|
| Major raid cooldown | 10 days | Prevents consecutive crushing attacks |
| Minor skirmish cooldown | 3 days | Probing attacks keep pressure up |
| Post-raid recovery window | 5 days | No raids fire in the 5 days after any raid resolves |
| Multi-faction raid threshold | 80,000 wealth | Two factions may raid simultaneously above this |
| Maximum concurrent raids | 2 | Never more than 2 simultaneous raid incidents |

### Multi-Faction Raids

When colony wealth exceeds `multiFactionRaidWealthThreshold`, there is a 20% chance each major raid rolls an additional raid from a second hostile faction, firing 1–2 days after the first.

This is the late-game escalation moment — analogous to StarCraft's "two-pronged attack" scenario.

---

## Raid Pacing Flow

```
Day 1–15 (early):
  Minor skirmishes every 3–5 days
  Points: 50–200 (small squad)

Day 15–60 (mid):
  Mix of minor and major raids
  Points: 200–600 (balanced force)

Day 60+ (late):
  Major raids every 10+ days
  Occasional multi-faction double raids
  Points: 600–2000 (full assault)
```

---

## Letter Notifications

Each raid type sends a distinct letter to the player:

| Raid Type | Letter Type | Header | Body |
|---|---|---|---|
| Minor skirmish | `NeutralEvent` | "Skirmish detected" | "[Faction] probing force approaching." |
| Major raid | `ThreatBig` | "Enemy assault" | "[Faction] assault force inbound. Prepare defenses." |
| Ally assistance | `PositiveEvent` | "[Ally] reinforcements" | "[Ally] forces respond to the attack." |
| Multi-faction raid | `ThreatBig` | "Coordinated assault" | "[Faction A] and [Faction B] attack simultaneously." |
| Hive Controller detected (Vareth) | `NeutralEvent` | "Hive Controller spotted" | "Eliminate the controller to break the swarm." |

---

## ModSettings (Player-Configurable)

```csharp
public class RWSCOSettings : ModSettings
{
    public static float RaidFrequencyMultiplier = 1.0f;
    public static float ThreatPointMultiplier = 1.0f;
    public static float MultiFactionThresholdMultiplier = 1.0f;
    public static bool EnableAllyAssistance = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref RaidFrequencyMultiplier, "raidFrequency", 1.0f);
        Scribe_Values.Look(ref ThreatPointMultiplier, "threatPoints", 1.0f);
        Scribe_Values.Look(ref MultiFactionThresholdMultiplier, "multiFactionThreshold", 1.0f);
        Scribe_Values.Look(ref EnableAllyAssistance, "allyAssistance", true);
    }
}
```

Settings UI sliders:
- **Raid Frequency** — 0.5× to 2.0× (default 1.0×)
- **Threat Points** — 0.5× to 3.0× (default 1.0×)
- **Multi-Faction Threshold** — 0.5× to 2.0× (default 1.0×)
- **Ally Assistance** — On/Off toggle

---

## Technical Notes

- Prefer subclassing `StorytellerComp` over Harmony-patching the vanilla storyteller — cleaner, more compatible
- `lastRaidEndTick` updated by a Harmony postfix on `LordJob_AssaultColony.LordJobEnded()` or equivalent
- `RecentKillRatio()` samples the last 30 days of combat incidents from a lightweight tracker `GameComponent_RWSCOCombatLog`
- Multi-faction raids: fire as two separate `FiringIncident` items in sequence with a delayed second event — use `Find.TickManager.TicksGame + delayTicks` on a queued incident
- The Commander storyteller portrait art: 2 sizes required — `Commander_Large` (800×600) and `Commander_Tiny` (128×128)

---

## Open Questions (Resolved)

- [x] **Alliance system** — Allied factions excluded from raid pool; 30% chance to send assistance per raid.
- [x] **Multi-faction raids** — Enabled at high wealth threshold; capped at 2 simultaneous factions.

## Open Questions (Active)

- [ ] **Kill ratio tracking** — Track only raids where the player was the defender, or include all combat incidents?
- [ ] **Storyteller portrait style** — Should the Commander portrait look like an alien commander, a human strategist, or an abstract visualization of threat?
- [ ] **Difficulty presets** — Should the mod ship with 2–3 named difficulty presets (Skirmish / Standard / Conquest) that set the sliders, or just expose raw sliders?
