# Project Trash 3D - Code Reading and Implementation Guide

This guide explains how to understand the current gameplay scripts and how to add player combat, automatic facing, enemy pursuit, and enemy-specific abilities without coupling every feature into one controller.

The architecture below is the intended direction, not a claim that all systems already exist. The current project is a small Unity prototype; check the scripts before relying on any behavior described as planned.

Related gameplay rules are documented in [GameDesign.md](./GameDesign.md).

## 1. Current code map

| File | Current responsibility | Current limitations |
| --------- | --- | --- |
| `Assets/Script/Controller/PlayerController.cs` | Reads `Player/Move` and `Player/Attack`, moves the Rigidbody in `FixedUpdate`, and coordinates targeting, facing, and combat. | Movement is camera-relative; verify the camera is tagged `MainCamera`. There are no combat animations yet. |
| `Assets/Script/Controller/EnemyController.cs` | Finds the player, tracks idle/chase/attack/recovery/dead behavior, and runs an available ability. | Requires an enemy GameObject with a Rigidbody, Health, EnemyMovement, and at least one concrete EnemyAbility component. |
| `Assets/Script/Controller/CameraController.cs` | Follows a player transform using a position offset. | Does not consume the `Look` action or implement camera collision. |
| `Assets/Script/Combat/Health.cs` | Shared health, team, healing, damage, and death event. | Does not yet handle armor, invulnerability frames, or UI. |
| `Assets/Script/Combat/TargetingComponent.cs` | Selects the nearest valid opposing Health within range, with a small switching hysteresis. | Uses the configured layer mask; default mask searches all layers but only accepts Player/Enemy teams. |
| `Assets/Script/Combat/PlayerCombat.cs` | Performs a one-hit-per-target melee swing when the Attack action fires. | Uses a timed physics overlap in place of animation events and weapon hitboxes. |
| `Assets/Script/AI/EnemyMovement.cs` | Moves an enemy toward a destination and rotates it toward its target. | Uses direct Rigidbody movement; obstacle navigation/NavMesh is not implemented. |
| `Assets/Script/Abilities/EnemyMeleeAbility.cs`, `EnemyDashAbility.cs` | Provide distinct windup, attack, damage, and cooldown behavior that can be composed on enemy prefabs. | Dash is a prototype movement ability and has no dedicated animation/VFX. |
| `Assets/InputSystem_Actions.inputactions` | Defines the `Player` action map, including `Move`, `Look`, and `Attack`. | Gameplay scripts must read actions by name and should not hard-code keyboard keys. Confirm bindings in this asset before changing controls. |

The action asset already has input actions for movement, looking, and attacking. An action existing in the asset does not mean a script currently uses it.

## 2. Unity scene setup

### Player

The test scene already has a `Player` tagged object with `PlayerController` and the Input Actions asset assigned. On startup, `PlayerController` adds `Health`, `TargetingComponent`, `FacingController`, or `PlayerCombat` if any are missing. It assigns the Player team to its Health component, uses horizontal Rigidbody velocity for dynamic movement, and unlocks yaw while keeping the player upright.

Keep a non-kinematic Rigidbody and a collider on the player. The player faces the nearest enemy in range; with no valid target it faces the current movement direction, and when stationary it keeps its facing. Movement remains independent from facing.

### Enemy

The current test scene does not contain a configured enemy. To test combat, create an enemy GameObject or prefab with:

1. A non-kinematic Rigidbody and a collider.
2. `Health`, `EnemyController`, and `EnemyMovement`.
3. At least one concrete ability:
   - Add `EnemyMeleeAbility` for a telegraphed close-range hit.
   - Add `EnemyDashAbility` for a windup followed by a forward dash.
4. Place it within the player's targeting radius and the enemy's detection range.

`EnemyController` assigns the Enemy team at runtime and finds the active `PlayerController`. Ability `Range`, `Cooldown`, `Priority`, and attack-specific values can be tuned in the Inspector. To create a different enemy, combine a different set of ability components; do not add enemy-type checks to `EnemyController`.

The Input Actions asset maps `Attack` to the left mouse button for keyboard/mouse. The player attack has a short windup, a forward arc, and a cooldown. A target outside the attack arc or range is not hit.

## 3. Architecture principles

1. **Keep controllers small.** A controller coordinates input or AI decisions; it should not also contain health, hit detection, animation timing, loot, and every enemy skill.
2. **Prefer components over enemy-type conditionals.** Build enemy prefabs by combining reusable movement, health, and ability components. Do not grow a chain of `if (enemyType == ...)` checks.
3. **Use one shared damage contract.** Player attacks and enemy abilities should damage any valid target through the same interface.
4. **Separate configuration from runtime state.** `ScriptableObject` assets hold reusable settings; cooldowns, current health, and other changing state belong to each spawned instance.
5. **Keep movement and facing independent.** A character can move in one direction while looking at a target.
6. **Make combat readable.** Attacks have a clear windup/telegraph, active hit window, and recovery.
7. **Use layers and explicit references.** Target searches should use a configured `LayerMask`, not scene-wide tag/string searches on every frame.

## 4. Component boundaries

Suggested folders (create them when implementation starts):

```text
Assets/Script/
  Controller/       Player input and high-level enemy decisions
  Combat/           Health, damage data, targeting, attack hit detection
  AI/               Enemy state and movement
  Abilities/        Reusable ability behavior and runtime coordination
  Data/             ScriptableObject configuration assets
```

### Shared combat

- `IDamageable`: exposes whether the target is alive and accepts a `DamageInfo`.
- `DamageInfo`: carries damage amount and source (and can later carry damage type or knockback).
- `Health`: owns current/max health, rejects damage when dead or invulnerable, and raises a death event once.
- `AttackHitbox` or an attack-specific hit query: finds targets during the active hit window and prevents the same target receiving damage multiple times from one attack.

Keep the damage contract small. Do not make a weapon or ability depend on `EnemyController` specifically.

### Player

- `PlayerController`: reads Input System actions and coordinates movement/combat requests.
- `PlayerMovement`: converts movement input to camera-relative movement and handles Rigidbody/character movement.
- `TargetingComponent`: selects a valid nearby enemy.
- `PlayerCombat`: starts the current weapon attack and supplies the selected target or facing direction.
- `FacingController`: smoothly rotates toward a desired world-space direction.

These can initially be fewer files if the implementation remains clear, but their responsibilities should stay separate.

### Enemy

- `EnemyBrain`: owns the enemy state and decides whether to chase, attack, recover, or react to stun/death.
- `EnemyMovement`: follows the player and stops at an appropriate attack distance.
- `AbilityController`: considers the abilities attached to that enemy and asks one to activate.
- Individual ability components: implement the behavior unique to a move, such as melee, dash, or ranged attack.
- `Health`: shared with the player where the rules are the same.

An enemy prefab is a composition of these components. Different enemy types can have different stats and ability sets without a different all-in-one controller for every type.

## 5. Player facing and target selection

### Targeting rules

`TargetingComponent` should:

1. Query colliders within a serialized target radius using an enemy `LayerMask`.
2. Resolve a combat target from each collider (for example, with `GetComponentInParent<IDamageable>()`).
3. Exclude dead, disabled, or otherwise invalid targets.
4. Choose the closest valid target by squared distance.
5. Retain the current target while it remains valid, unless a new candidate is meaningfully closer. This prevents rapid target switching between similarly distant enemies.
6. Re-check several times per second rather than performing a full query every rendered frame.

If query results can exceed the chosen buffer size, detect buffer saturation and use a safe follow-up strategy; do not silently assume the query returned every enemy.

### Facing priority

The desired facing direction follows this priority:

```text
Valid nearby enemy target -> face target
No valid target, but movement input exists -> face movement direction
Neither exists -> keep the current facing direction
```

The player is allowed to move independently from facing. Use a smoothed rotation (`Quaternion.RotateTowards` or `Quaternion.Slerp`), not an instantaneous snap. If using a `Rigidbody`, perform physics-related rotation consistently with the physics update.

The `Look` action already exists in the input asset. The initial behavior requested here gives nearby enemies priority and uses movement as the fallback; mouse/gamepad aiming can be added later as a clearly defined override rather than being mixed into target selection accidentally.

## 6. Player attack flow

When `Player/Attack` is pressed:

1. `PlayerController` forwards the input to `PlayerCombat`.
2. `PlayerCombat` checks attack cooldown/state and obtains the selected target.
3. If there is a valid target in weapon range, face it; otherwise attack in the current facing direction.
4. Start the attack animation/state.
5. Open the attack hit window at the correct animation event or configured timing.
6. Apply damage through `IDamageable` only to targets actually intersected by the hitbox/query.
7. Track targets hit by this attack so repeated overlap callbacks cannot apply damage repeatedly.
8. Close the hit window and enter recovery/cooldown.

Do not apply damage continuously every frame merely because an enemy remains inside a trigger. The active hit window should be explicit and each target should be hit at most once per attack unless a multi-hit move explicitly says otherwise.

## 7. Enemy pursuit and state transitions

Use one explicit state (enum or state objects), instead of many booleans that can contradict one another.

Suggested first-pass state flow:

```text
Idle/Patrol -> Chase -> Ability/Attack -> Recovery -> Chase
                         |                         |
                         +-------> Stunned <-------+
Any living state -> Dead
```

- **Idle/Patrol:** no player target or player is outside detection range.
- **Chase:** move toward the player; stop within the chosen ability's usable range.
- **Ability/Attack:** face the player, telegraph, execute the ability, then finish the active window.
- **Recovery:** do not immediately restart the same attack; wait for its recovery/cooldown.
- **Stunned:** interrupt or cancel the current ability according to its rules.
- **Dead:** stop movement and abilities; notify loot/drop systems once.

Use `NavMeshAgent` when the scene has a baked NavMesh and navigation around obstacles is required. Otherwise, use the project's chosen movement component. Keep the decision to chase separate from the method used to move.

## 8. Extensible enemy abilities

Use data plus per-enemy runtime behavior:

- `EnemyAbilityDefinition : ScriptableObject` contains reusable configuration such as range, damage, cooldown, windup, recovery, and effect references.
- An `EnemyAbility` runtime component references a definition and owns mutable state such as its current cooldown.
- `AbilityController` evaluates abilities attached to its own enemy, selects one that is ready and valid for the current distance/state, and asks it to execute.
- An ability owns its telegraph, active effect, interruption rules, and completion result.

Example prefab compositions:

```text
Trashling: EnemyBrain + EnemyMovement + Health + MeleeAbility
Circuit Rat: EnemyBrain + EnemyMovement + Health + DashAbility
Boss: EnemyBrain + EnemyMovement + Health + DashAbility + DischargeAbility
```

Adding a new enemy should normally require configuring a prefab and attaching/configuring an ability, not editing a large enemy-type switch statement. Add a new behavior component only when the move has genuinely different behavior; avoid one generic ability script filled with special-case flags.

Do not store cooldown or other per-instance runtime state in a shared `ScriptableObject`, because multiple enemies may reference the same asset.

## 9. Input System and Unity update rules

- Find actions from the existing `Player` map by action name (`Move`, `Look`, `Attack`).
- Validate the action asset and required actions during initialization; report a clear Unity error if a required action is missing.
- Enable/disable the action map with the component lifecycle and unsubscribe callbacks when disabled.
- Do not use `Input.GetKey` alongside the Input System for gameplay actions.
- Read input in `Update`; apply Rigidbody forces, velocity changes, and physics rotation in `FixedUpdate` when appropriate.
- Use serialized fields for designer-tuned values such as move speed, target radius, attack range, and turn speed.
- Clamp/validate configuration where invalid values would break gameplay, and log misconfigured components with the affected object as context.

## 10. Implementation order

Implement and verify in small steps:

1. **Movement and facing:** preserve current movement behavior, move physics work to the correct update loop, add smooth movement-facing fallback.
2. **Targeting:** add enemy layer, nearest valid target selection, dead-target filtering, and target-retention behavior.
3. **Player attack:** wire the existing `Attack` action, add a hit window, shared damage contract, and one-hit-per-target protection.
4. **Enemy chase:** add the chase/attack/recovery state flow and verify an enemy can follow and damage the player.
5. **Ability composition:** create a second distinct ability and configure a second enemy prefab without modifying shared combat flow.
6. **Feedback:** add animation, telegraphs, hit reaction, cooldown indicators, and death/loot events.

Avoid implementing inventory, crafting, boss phases, or unrelated features as part of these combat steps unless they are required to test the combat behavior.

## 11. Verification checklist

- With no enemy nearby, the player smoothly faces movement direction; while stationary, facing remains stable.
- With a valid enemy nearby, the player faces the nearest target without losing independent movement control.
- Dead or disabled enemies are never selected; target switching does not flicker between near-equal candidates.
- An attack without a target still uses the player's facing direction.
- One attack does not apply repeated damage to the same target while colliders overlap.
- Enemies pursue the player, stop at attack range, face the player, telegraph, attack, and recover.
- An enemy cannot start another ability while dead, stunned, or in a non-interruptible attack state.
- Two enemy prefabs can use different abilities without enemy-type checks in a shared controller.
- Missing action references, layers, or ability configuration produce a clear diagnostic rather than a silent no-op.
- Test target loss, multiple nearby targets, player death, enemy death during an attack, and scene reload.
