# Shadow Switch 2D — Homework 8: Dynamic Elements

This design describes the four selectable missions in the Homework 7 Unity project. Numerical values are the current authored baseline, before any optional Live Ops modifiers; proposed balancing decisions are distinguished from measurements. We retain the existing levels and mechanics.

## 1. Key objects, attributes and balance

| Object | Main attributes and rules |
|---|---|
| Player (Noor) | Horizontal speed 5.3 units/s; jump impulse/speed 9.8 units/s; position, grounded state; one attempt ends on a fall, hazard collision or timeout. |
| Rotating lamp | Energy 0–100; initial angle −38° in the level; 90°/s rotation; aim range −75° to +75°; interaction radius 3.3 units; initial state off. |
| Obelisk | Fixed target; determines the correct beam direction. |
| Shadow bridge | Initially non-solid; becomes solid only while the lamp is lit, has positive energy and aims within 10° of the obelisk. Width 5.55 units. |
| Required crystal | Single-use pickup; increments crystal count and restores 25 energy units, capped at 100. |
| Exit | Requires at least the mission's required number of crystals. |
| Pit and Grey Warden sentinel | Falling into the pit or touching the sentinel ends the attempt. Hard sentinel patrols at center x = −0.25, amplitude 1.65 units, angular frequency 1.75 rad/s. |
| Optional collectibles | Secret crystal/lore reward and swinging energy orb support exploration and energy recovery; the orb's baseline reward is 20 energy units. |

### Starting values

| Mission / scene | Starting energy | Drain (energy/s) | Time limit (s) | Required crystals | Aim tolerance |
|---|---:|---:|---:|---:|---:|
| Tutorial / ShadowTutorial | 100 | 1 | 180 | 1 | 10° |
| Easy / ShadowStage1 | 80 | 8 | 120 | 1 | 10° |
| Medium / ShadowStage2 | 60 | 12 | 90 | 2 | 10° |
| Hard / ShadowStage3 | 45 | 16 | 75 | 2 | 10° |

**Energy calculation:** With no pickups, continuous lamp-on time is starting energy divided by drain rate: 100, 10, 5 and 2.81 seconds respectively. One crystal supplies up to 25/drain additional seconds: 25, 3.125, 2.08 and 1.56 seconds, unless the 100-energy cap clips the reward. Energy is consumed only while the lamp is lit. A 5.55-unit bridge takes approximately 5.55/5.3 = 1.05 seconds to traverse at full horizontal speed, before allowing for approach, aiming, jumps and hazards. A full crossing therefore costs approximately 8.38 energy on Easy, 12.57 on Medium and 16.75 on Hard. The Hard baseline allows a crossing but leaves substantially less room for mistakes. A crystal can also be collected before activating the lamp.

**Aiming calculation:** The lamp at (−5.7, −2.18) and target at (−4.05, −2.32) define an angle atan2(−0.14, 1.65) ≈ −4.85°. From the initial −38°, at 90°/s, reaching the edge of the ±10° tolerance takes about (33.15−10)/90 = 0.26 seconds. This is simple enough to learn but rewards accurate input.

**Preliminary balance:** Homework 7 recorded 18 bot trials. The advanced bot won all 14 of its trials; the simple bot won Tutorial and Easy, exceeded the Medium test budget, and lost Hard. On Easy both 60 and 80 starting energy won, but the 80-energy trial finished with 95.67 rather than 88.29 energy. On Medium raising crystal recharge from 10 to 25 increased measured final energy from 47.52 to 79.17. These are single-trial parameter comparisons, not proof of optimal settings. Keep the authored profiles for the initial human test; use human results to decide whether to shorten Medium's time limit or relax Hard.

## 2. Location of key objects and map

### Shared side-view level map (schematic, left to right, not to scale)

```text
                       OBELISK
 START  C1     LAMP        O
  P     *        L         |                                 EXIT
===========================[ SHADOW BRIDGE ]==================[E]
 Left stone bank             PIT (death zone)    Right stone bank
 x = -9 to -3.1             x ≈ -3.1 to 2.3       x ≈ 2.3 to 10
```

| Object | Scene coordinates (x, y), Unity units |
|---|---|
| Player spawn | (−8.25, −2.42) |
| First crystal spawner | (−7.1, −2.15) |
| Lamp | (−5.7, −2.18) |
| Obelisk | (−4.05, −2.32) |
| Left floor center / collider | (−6.05, −3.75); width 5.9 |
| Bridge center / collider | (−0.4, −3.135); width 5.55 |
| Pit death zone center | (−0.4, −5.15) |
| Right floor center / collider | (6.15, −3.75); width 7.7 |
| Exit | (8.3, −2.12) |

### Mission-specific maps

```text
Tutorial: P — C1 — L/O — [bridge] ——————————————— E
Easy:     P — step — C1 — L/O — [bridge] ———————— E
Medium:   P — C1 — L/O — [bridge] — lower → upper(C2) — E
Hard:     P — C1 — L/O — [bridge + patrol] — L1 → L2 → L3(C2) — E
```

| Mission | Additional placements |
|---|---|
| Easy | Practice step (−7.7, −2.7), width 1.6; optional secret collectible (−4.4, −1.95). |
| Medium | Lower step (3.5, −2.15), width 1.45; upper shelf (5.35, −1.25), width 1.65; second crystal (5.35, −0.65). |
| Hard | Three ledges (3.25, −2.15), (4.85, −1.25), (6.45, −0.35), widths 0.95, 0.85, 0.8; second crystal (6.45, 0.25); patrol at y = −2.57, x from −1.90 to 1.40; optional collectible (7.05, −1.95). |

Placing the first crystal and lamp on the starting bank lets the player learn resource collection and aiming before facing danger. The 5.4-unit gap between the floors is covered by the 5.55-unit bridge, so successful alignment creates a continuous route. The exit is on the opposite bank, preventing completion without travelling across the level. Medium adds an elevated objective; Hard narrows the ledges and adds a visible patrol, introducing timing and precision rather than random unavoidable damage. Coordinates come from the serialized scenes and the map installer. The diagrams show required progression, not every decorative object.

## 3. Dynamic objects, NPCs and emerging interactions

- **Lamp and bridge:** The lamp changes state through player input and continuous energy consumption. The bridge responds to the lamp's state-change event, enabling/disabling its collider. A lamp can be aligned while off; switching it on too early wastes energy. Leaving the lamp on after reaching the far bank is permitted, but drains the remaining reserve.
- **Crystals:** Each regular crystal bobs visually, can only be picked up once, and publishes a collection event. The lamp subscribes to recharge, and the game session increments the collected count. The exit checks the count before allowing victory.
- **Grey Warden (Hard):** The sentinel is not a chasing AI. Its horizontal position is x(t) = −0.25 + 1.65 sin(1.75t), with fixed y. Contact with the player triggers a loss. Its period is 2π/1.75 ≈ 3.59 seconds, giving a repeatable danger pattern. It has no health, damage upgrades or dialogue tree.
- **Physics:** Gravity, collision checks and jumping create timing-dependent movement. The bridge can disappear while the player is above the pit.
- **Narrative NPCs:** Noor, Maya and the Warden also appear in story/hint messages. Maya does not independently navigate the world; hints are script-driven.
- **Emergent outcomes:** Energy, route and patrol timing interact: a player who waits with the lamp on can lose the bridge despite correct aiming; a player who waits safely before activation and crosses after the sentinel passes conserves energy. Collecting a crystal before lighting the lamp can provide a safer energy reserve, though collecting at the cap wastes part of the recharge. Not every emergent pattern has been human-tested.

## 4. Economy and prices

The current game has no shop, trading, purchasable equipment, real-money purchases or market economy. Adding them would distract from the short puzzle/platforming loop. Instead it has an internal resource economy based on lamp energy and elapsed time.

| Resource / action | Current cost or value | Reason |
|---|---|---|
| Regular crystal | +25 energy, +1 objective count | Rewards exploration and lets the next crossing/aiming action remain feasible. |
| Swinging energy orb | +20 energy baseline | Optional reward smaller than a required crystal. |
| Lamp operation | 1/8/12/16 energy per second depending on mission | Introduces progressively higher opportunity cost. |
| Bridge crossing at speed | ~1.05 seconds; energy cost depends on drain | A meaningful resource cost without an artificial currency. |
| Hint | No energy charge; victory with a hint gives Bronze in campaign | Helps newcomers without making the best medal automatic. |

Campaign medals are rewards, not money: successful runs without hints receive Gold at ≥35 remaining energy, otherwise Silver; a hint gives Bronze. No monetary prices exist to set. If a future expansion needs a shop, an optional cosmetic system could be considered, but it is not implemented and is not necessary for balance.

## 5. Player information and viewpoint

The game uses a side-on 2D camera and visible level geometry. The HUD displays remaining lamp energy, current/required crystals and remaining time continuously. The beam changes color when aligned and the bridge changes appearance and collision state, making the cause and effect visible. Status messages explain an insufficient crystal count or bridge activation. The tutorial shows contextual instructions in order; campaign scenes offer manual hints (H), plus reminders after repeated failures. Result screens report completion, energy, time, attempts or campaign medals. The patrol is visible rather than represented by an invisible probability. The player does not see internal code, exact future input timing or bot routes; those are not required to solve the puzzle. The side view makes jumps and alignment understandable without camera-management complexity.

## 6. Control method

Control is **direct and real time**. A/D or arrows move the character; Space jumps; E toggles the lamp near it; J/L or mouse clicks aim the lamp; mobile controls use equivalent input; R restarts, Esc exits to the appropriate menu, and H offers a campaign hint. Player physics and energy drain run continuously, not in turns. Lamp input is an indirect environmental action with immediate visible feedback: aiming changes bridge solidity. This approach was selected because movement, jump timing and energy use are core skills; a turn-based system would remove the timing challenge. A briefing may pause campaign gameplay so reading instructions does not consume energy or time.

## 7. Decisions, strategies and winning outcomes

| Strategy | Benefit | Cost / limitation |
|---|---|---|
| Plan, collect and aim while lamp is off | Conserves energy and reduces aiming pressure | Requires learning the map and staying near the lamp. |
| Early activation and immediate crossing | Simple and fast on Tutorial or Easy | Wastes energy if alignment is slow; unsafe when the patrol blocks the crossing. |
| Observe Hard patrol then cross | Reduces collision risk | Waiting costs time; waiting with the lamp lit also costs energy. |
| Collect required crystals only | Fastest route candidate for a completion-time goal | May sacrifice optional rewards and energy margin. |
| Explore and collect extra rewards | Can improve energy, medals and story completion | Longer elapsed time and extra movement can increase risk. |
| Use a hint or retry | Improves learning and accessibility | A hint limits campaign victory medal to Bronze; retry resets the attempt. |

The win condition is reaching the exit after collecting the required crystals while the attempt is active. No single strategy has been proven dominant for every level and objective: a fast route can be best for time, while exploration and careful timing can be better for resource retention or medal collection. For the same route and identical timing, delaying lamp activation until after aiming weakly dominates burning energy unnecessarily before aiming (assuming the lamp is initially off and the player stays in range). Attempting to exit without enough crystals cannot win and is dominated by first collecting the required crystals, all else equal. Rare shortcuts must be tested rather than assumed.

The advanced bot's 4/4 baseline wins versus the simple bot's 2/4 suggest route planning and timing matter, especially on Medium and Hard. This does not prove dominance over human strategies. In the first human study we will record completion, time, remaining/minimum energy, failures, crystal count and bridge activations, distinguish team members from newcomers, and ask the five existing playtest questions.

## Source files and validation

- [LevelSettings](Assets/Data/LevelSettings.asset), [ShadowGameTuning](Assets/Scripts/ShadowCampaign/ShadowGameTuning.cs), [campaign runtime](Assets/Scripts/ShadowCampaign/ShadowCampaignRuntime.cs), [tutorial](Assets/Scripts/Homework6/ShadowTutorial.cs)
- [Lamp](Assets/Scripts/World/LampController.cs), [bridge](Assets/Scripts/World/ShadowBridge.cs), [player](Assets/Scripts/Player/PlayerController.cs), [patrol](Assets/Scripts/ShadowCampaign/ShadowPatrolHazard.cs), [session](Assets/Scripts/Game/GameSession.cs)
- [Map installer](Assets/Editor/Homework6MapInstaller.cs); [Tutorial](Assets/Scenes/ShadowTutorial.unity), [Easy](Assets/Scenes/ShadowStage1.unity), [Medium](Assets/Scenes/ShadowStage2.unity), [Hard](Assets/Scenes/ShadowStage3.unity)
- [Homework 7 questions](PLAYTEST_QUESTIONS.md), [bot feedback](BOT_FEEDBACK.md), [raw measurements](BOT_MEASUREMENTS.csv)

This is Part A's design. Cloud authentication, saves, published WebGL verification and human playtest evidence belong to Parts B and C and are not claimed completed here.
