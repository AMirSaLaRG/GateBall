---
tags:
  - gateball
  - gdd
  - unity
---
---
tags:
  - gateball
  - gdd
  - unity
---

# Gateball — Game Design Document

## Core Concept
A 3D stylized arcade pinball tower defense game for mobile (**9:16 portrait**) built in **Unity (URP)**. Set on a constant, handcrafted medieval pinball-castle table, players start waves on demand, gather resources inside their castle walls, upgrade their **Castle Spirit** into a **Possessed Knight** ball, and build/evolve both **pinball-triggered board towers** and **auto-firing castle wall units** to hold back escalating enemy waves.

---

## Core Game Loop & Progression
1. **Constant Map + On-Demand Waves:**
   - The playfield layout remains constant so players master angles, ricochets, and lane geometry.
   - Players press a **Start Wave** button when ready; each wave scales in difficulty and enemy composition.
2. **Castle Economy (Inside the Walls):**
   - Interior castle buildings—including a **Mine** (Gold/Ore) and **Timber Mill** (Wood)—generate resources used to unlock slots, summon castle units, and upgrade towers and the ball.
   - *Design Note:* Tie resource ticks primarily to active waves or wave-completion payouts + combo bonuses to avoid idle waiting between waves.
3. **Ball / Hero Evolution:**
   - **Stage 1 — Castle Spirit:** Starting ball state; deals no direct body-slam damage and relies on triggering board bumpers/slingshots to attack.
   - **Stage 2+ — Possessed Knight:** Upgrading the ball allows the spirit to possess the Knight (`Ball` Rigidbody -> `BallsVisual` upright tracker -> `Knight_Character` animated mesh), enabling direct physical body-slam attacks against enemies in addition to triggering bumpers.

---

## Dual-Layer Tower Architecture

### 1. Board Towers (Pinball-Triggered)
Placed inside the playfield (`1.5m × 0.55m`) where space is tight (~3–5 bumper slots + side slingshots). Every physical collision with the ball triggers the tower's effect:

- **Bumper Tower Slots (3 Basic Bumpers on Map):**
  Each basic bumper can upgrade into **4 specialized branches**:
  1. **Hunter / Archer Tower (Single-Target):** Fast, reliable single-target projectiles aimed at priority enemies (replaces early single-shot Arcane concept).
  2. **Wizard Tower (Advanced Chain Lightning):** Unleashes chain lightning that arcs across multiple clustered enemies on bumper hit.
  3. **Cannon Tower (Heavy AoE):** Fires explosive shells dealing high splash damage in a radius.
  4. **Poison Tower (DoT / Area Control):** Applies stacking poison damage-over-time and/or venomous clouds.
- **Slingshot Tower Slots:**
  - Upgrade into **AoE Crowd-Control / Slow Towers** (e.g., **Earthquake Tower**), emitting shockwaves that damage, knock back, and slow enemies in the lanes.

### 2. Castle Wall Towers (Auto-Firing Unit Stands)
- Unlockable stands mounted along the **castle walls** outside the ball's path (zero playfield clutter).
- Players recruit and place special units on top of unlocked stands—such as **Archers**, **Mages**, and **Druids**.
- **Behavior:** Automatically target and shoot advancing enemies without needing ball triggers, with optional **manual click active abilities** (cooldown-based) for tactical bursts.

---

## Visuals & Shader Pipeline
- **Art Style:** Stylized medieval miniature tabletop using **KayKit** character/environment assets and custom meshes.
- **Playfield Grass Shader (`SG_StylizedGrass`):**
  - World-space `XZ` `Simple Noise` blended via `Smoothstep` + `Lerp` for crisp two-tone stylized grass patches with zero UV stretching.
  - Procedural world-space sine ripple for subtle wind waves across the compact table, matte finish (`Smoothness ~0.05`).
- **Editor Performance Optimization:**
  - `GrassEditModeOptimizer` (`[ExecuteAlways]`) swaps the grass renderer to a lightweight static material in Edit Mode and activates the full animated shader in Play Mode.
- **Character Visual Rig:**
  - `Ball` (Physics Rigidbody) -> `BallsVisual` (decoupled upright orientation + movement tilt) -> `Knight_Character` (Animator synced via `Speed` and `RunSpeedMultiplier`).

---

## Technical & Physics Constants
- **Engine:** Unity (URP), C# + New Input System
- **Scale:** 1 Unity unit = 1 meter (`1:1` real-world scale)
- **Playfield Dimensions:** ~`1.5m (L) × 0.55m (W)`; playfield floor slab at `0.55m × 1.0m × 0.01m` (`0.01m` thickness, top surface seated cleanly at `+0.005m` from slab center under a `(1, 1, 1)` `PlayfieldFloor_Root` with applied scale `Ctrl + A > Scale` in Blender and FBX Scale Factor = `1`)
- **Playfield Slope:** `6.5°` (Simulated via Gravity: `X: 0, Y: -9.75, Z: -1.11`)
- **Ball Specifications:** ~`0.027m` diameter (uniform scale), `0.08 kg` mass, `Continuous Dynamic` collision detection
- **Controls:** Left Flipper (`A` / Left Touch), Right Flipper (`S` / Right Touch), Launch/Test (`Space`)

---

## Pinball Physics & Material Calibration
- **Project Physics Settings (`Edit > Project Settings > Physics`):**
  - **Gravity:** `X: 0, Y: -9.75, Z: -1.11` (simulates a `6.5°` inclined playfield)
  - **Bounce Threshold:** `0.05` (prevents low-speed impacts on a `0.027m` ball from dead-stopping without causing slow-roll jitter)
  - **Solver Iterations:** `12–16` default solver iterations and `4–8` solver velocity iterations to keep fast `HingeJoint` flippers and small-scale contacts stable
- **Physics Material (`PinballBounce`):**
  - **Bounciness:** `0.6 – 0.65`
  - **Dynamic Friction / Static Friction:** `0`
  - **Bounce Combine:** `Maximum`
  - **Friction Combine:** `Minimum`
- **Borders, Curves & Plunger (`PinballPlunger`):**
  - **Playfield Borders (`Playfield_Border`):** Grouped under a `(1, 1, 1)` root with `PinballBounce` (zero friction), moderate bevels (~2–4 segments), non-convex `MeshCollider`s on static curved walls/rails, and `0.035m–0.04m+` clearance in the shooter lane and inner bends.
  - **Plunger:** Kinematic Rigidbody (`isKinematic = true`, `Interpolate`) driven via `rb.MovePosition` along the launch axis with `maxStepDistance` capped at `0.012f` (below the `0.027m` ball diameter) to prevent high-speed tunneling past the ball.
  - **Slingshots:** Asymmetric right-triangle slingshots (`0.14m` and `0.09m`) with separated static back-walls and non-trigger kinematic front-faces (`Is Trigger` disabled) so the ball gets clean physical `OnCollisionEnter` bounce/kick behavior.

---

## Flipper System
- **Physical Setup:** ~`0.085m` (`8.5 cm`) length, non-kinematic Rigidbody, Unity 3D `HingeJoint`, rotation limits `-30°` to `+40°`, spring `20` with target position `-20°`, motor force `1 Nm`.
- **Tuning:** Motor target velocity around `2000°/s–2500°/s` (tested across `1800°/s–3500°/s`) for snappy paddle response without excessive single-frame step displacement.
- **Input & Behavior:** Driven via Unity's New Input System (`performed` / `canceled`) on `A`/Left Touch (Left Flipper) and `S`/Right Touch (Right Flipper). Pressing drives the motor toward the active upper limit; releasing lets the spring snap back to `-20°`. Independent control per flipper.
- **Next Layout Step:** Add angled guide rails/outlanes above the flippers (and flush guide lines / "river lanes" with zero floor overlap and zero friction) to funnel balls cleanly toward the paddles.

---

## Code Architecture — Towers, Enemies & Death Physics

### Bumper & Tower Hierarchy
- **Hierarchy & Root Rule:** Tower prefabs use a `(1, 1, 1)` scale empty root holding the tower script and visuals/VFX origins, with `PinballBumper` placed on a child collider object (~`0.06m–0.07m` footprint seated flush on the playfield).
- **`PinballBumper`:** Handles ball impulse/kick (`kickSpeed`, e.g., `1.5 m/s–3.5 m/s`, with optional speed override vs. impulse), ball tag/rigidbody check, `transform.lossyScale` scene gizmos, and broadcasts `OnBumperHit(PinballBumper, Collision)` (reused on slingshots as well).
- **`Tower` (Abstract Base Class):** Finds the child/parent `PinballBumper`, subscribes/unsubscribes to `OnBumperHit`, supports `EveryHit` or `ChargeHits` (`hitsRequired`), emits `OnChargeChanged` and `OnTowerTriggered`, and calls `protected abstract void ActivateTower(Vector3 origin)`.
- **Modular Tower Subclasses:**
  - `HunterTower`: Single-target projectile aimed at the `TDEnemy` closest to the gate within `attackRange` (`QueryTriggerInteraction.Collide` in `OverlapSphere`), using `1:1`-scaled `TrailRenderer` (`minVertexDistance ~0.002–0.005`, `trail.Clear()` on spawn).
  - `WizardTower`: Chain-lightning attack jumping across multiple enemies within `chainRadius` using non-allocating sphere checks and transient `LineRenderer` bolts.
  - `CannonTower`: Explosive projectile dealing splash damage within an impact radius.
  - `PoisonTower`: Applies lingering DoT / venomous area effects.
  - `EarthquakeTower` (Slingshot Upgrade): Uses a `HashSet<TDEnemy>` to avoid duplicate multi-collider hits within `shockwaveRadius`, applies knockback (`AwayFromTower` or `UpPlayfield +Z`), slows, and deals AoE damage.

### Enemy & Death Physics (`TDEnemy` + `EnemyDetector`)
- **Hierarchy:** Parent object at `(1, 1, 1)` scale holds `TDEnemy` and a Rigidbody (`kinematic` while moving along waypoints; switched to `non-kinematic` on death). Child object holds collider geometry (`0.035` scale capsule) and `EnemyDetector`, forwarding `OnTriggerEnter` to `TDEnemy.HandleChildTriggerEnter(Collider other)`.
- **Collision & Damage Gate:** Ball-to-enemy trigger detection uses the `Ball` tag, a short hit cooldown (~`0.15s`), and checks whether the ball is in **Possessed Knight** state (or higher upgrade tier) to apply body-slam damage. A separate non-trigger collider on a layer with collision disabled against the `Ball` layer catches falling corpses on the playfield floor without absorbing ball momentum.
- **Knockback & Corpse Ragdoll:**
  - Living enemies support brief `ApplyKnockback(direction, distance, duration)` shoves that pause forward waypoint movement slightly without popping into the air.
  - On `0 HP` (`Die()`), `_isDead` stops waypoint movement, disables the trigger hit collider, and switches the Rigidbody to `non-kinematic` with gravity (`ForceMode.Acceleration` at `9.81 m/s²`), applying a knockback + upward impulse and random torque before `Destroy(gameObject, corpseLifetime)` (~`1.5s`).

---

## Development Roadmap & Open Questions
- **Immediate Next Steps:**
  1. Refactor tower architecture into clean modular branches (`Hunter`, `Wizard` chain lightning, `Cannon`, `Poison`) + `Earthquake` slingshot upgrade, and build/tweak meshes.
  2. Refactor enemy waves, archetypes, and `Castle Spirit` -> `Possessed Knight` damage gating.
  3. Add combat "juice" (hit-stop/hit animations, impact VFX, camera shake, bumper pulse feedback).
  4. Implement **UI Toolkit** HUD (wave controls, Gold/Timber counters, tower/unit upgrade menus) and optional day/night lighting pass.
- **Open Design Questions:**
  - **Drain Penalty:** What happens when the ball drains past the flippers (gate HP loss, respawn cooldown timer, or resource cost)?
  - **Economy Pacing:** Exact balance between passive Mine/Timber production during waves vs. end-of-wave resource payouts.