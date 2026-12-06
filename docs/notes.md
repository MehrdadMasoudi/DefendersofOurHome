/

---

```markdown
# TOWER DEFENSE — PROJECT SPEC (v1)

## 1. Pitch

Endless 2D survival tower defense: survive as many waves as possible on one map
by building and upgrading towers against scaling ground and air enemies.

## 2. Core Loop

Spawn wave → enemies (ground + air) advance → towers auto-target and fire →
kills grant gold → player builds/upgrades/sells → wave cleared →
next wave (stronger) → repeat until lives = 0. Score = waves survived.

## 3. Win / Lose

- No win state. Lose when lives reach 0.
- Score = highest wave reached (shown on game-over screen).

## 4. Scope (v1)

- 1 map, fixed waypoint path (ground) + straight-line path (air)
- 4 towers, upgrades economy-capped (cost 1.6^level, no hard cap)
- 5 enemies: Grunt, Runner, Tank (flat armor), Flyer, Swarm
- Endless procedurally scaled waves
- Early-call bonus: gold for starting next wave early
- Frost: refresh-only slow, capped 50%
- Tank: flat armor reduction (min 1 damage)
- No save, no meta-progression, no bosses, no extra maps

## 5. Explicitly Out of Scope

1. Multiple maps
2. Hand-authored wave tables
3. Boss enemies
4. Save/load, persistent upgrades
5. Online leaderboards
6. Tower synergies / auras

## 6. Player Verbs

Place tower, upgrade tower, sell tower, early-call next wave, pause, restart.

## 7. Feel Targets

- Placement preview (valid/invalid)
- Damage numbers, hit particles
- Screen shake on cannon splash
- Wave-incoming banner
- High-score display on game over

---

## 8. ENEMIES

| Enemy  | HP  | Speed (units/s) | Reward | Armor     | Leak dmg | Special                        | Unlock wave |
| ------ | --- | --------------- | ------ | --------- | -------- | ------------------------------ | ----------- |
| Grunt  | 100 | 1.0             | 8      | 0         | 1        | —                              | 1           |
| Runner | 60  | 2.0             | 7      | 0         | 1        | —                              | 3           |
| Tank   | 400 | 0.6             | 20     | 10 (flat) | 3        | Armor                          | 5           |
| Flyer  | 80  | 1.5             | 10     | 0         | 1        | Ignores path, straight to goal | 8           |
| Swarm  | 25  | 1.8             | 3      | 0         | 1        | Spawns in packs of 6–10        | 10          |

Scaling applied per wave (all enemies):

- HP = base*HP * (1 + 0.15 \_ (wave - 1))
- After wave 15: HP \*= 1.05 ^ (wave - 15)
- Speed: no scaling
- Reward: base_reward + floor(wave \* 0.5)

---

## 9. TOWERS

| Tower  | Cost | Damage | Range (units) | Fire rate (shots/s) | Proj speed | Targets air? | Role                         |
| ------ | ---- | ------ | ------------- | ------------------- | ---------- | ------------ | ---------------------------- |
| Arrow  | 50   | 10     | 3.0           | 2.0                 | 12         | YES          | Single-target, cheap         |
| Cannon | 100  | 30     | 2.5           | 0.6                 | 8          | NO           | Splash (radius 1.0)          |
| Frost  | 75   | 0      | 3.0           | 1.5                 | 10         | YES          | 50% slow, 1.5s, refresh-only |
| Sniper | 150  | 80     | 6.0           | 0.4                 | 20         | NO           | Long range, high dmg         |

Upgrade scaling per level (level starts at 1):

- Cost(level→level+1) = base_cost \* 1.6 ^ level
- Damage(level) = base_damage \* 1.25 ^ (level - 1)
- Range(level) = base_range \* 1.05 ^ (level - 1)
- FireRate(level) = base_fire_rate \* 1.1 ^ (level - 1)
- No hard cap — economy limits it naturally.

Sell refund: 70% of total invested (base + all upgrades).

---

## 10. ECONOMY

| Parameter        | Value                             |
| ---------------- | --------------------------------- |
| Starting gold    | 150                               |
| Starting lives   | 20                                |
| Wave-clear bonus | 50 + wave \* 10                   |
| Early-call bonus | remaining_spawn_seconds \* 2 gold |
| Kill reward      | per-enemy table (section 8)       |

---

## 11. WAVE GENERATOR
```

wave = current wave number (starts at 1)
enemy_count = 5 + floor(wave _ 0.6)
spawn_interval = max(0.4, 1.2 - wave _ 0.02) // seconds between spawns
wave_break = 5.0 // seconds between waves

```

Enemy composition per wave (priority order):

```

if wave >= 10: 60% Swarm, 20% Grunt, 10% Runner, 5% Tank, 5% Flyer
elif wave >= 8: 30% Grunt, 25% Runner, 20% Tank, 25% Flyer
elif wave >= 5: 45% Grunt, 25% Runner, 30% Tank
elif wave >= 3: 70% Grunt, 30% Runner
else: 100% Grunt

```

(Percents of enemy_count, rounded, minimum 1 of each listed type.)

---

## 12. TARGETING RULES

- Default targeting: First (closest to goal)
- Player can cycle: First / Last / Strongest / Nearest (Sniper defaults to Strongest)
- Flyers: only Arrow and Frost can target them

---

## 13. STATUS EFFECTS

| Effect         | Value                                 | Stacking                          |
| -------------- | ------------------------------------- | --------------------------------- |
| Frost slow     | 50% speed reduction                   | Refresh duration only, capped 50% |
| Frost duration | 1.5s                                  | —                                 |
| Cannon splash  | radius 1.0, 50% damage to non-primary | —                                 |
| Tank armor     | flat 10, min 1 damage dealt           | —                                 |

---

## 14. TECHNICAL ARCHITECTURE

### Engine

Unity 2022.3 LTS, 2D (Built-in render pipeline for simplicity).
Packages: TextMeshPro, 2D Tilemap. No third-party assets in v1.

### Folder Structure

```

Assets/
Scripts/
Core/ GameManager, WaveManager, EconomyManager
Enemies/ Enemy, EnemySpawner, EnemyType (SO)
Towers/ Tower, TowerType (SO), TargetingSystem, Projectile
Path/ PathFollower, Waypoints
UI/ HUD, BuildMenu, GameOverScreen
Data/ ScriptableObjects for enemy & tower stats
Prefabs/
Enemies/ Towers/ Projectiles/ UI/
Scenes/
MainMenu, Game

```

### Data-Driven Design

- EnemyType : ScriptableObject — HP, speed, reward, armor, prefab, isFlying
- TowerType : ScriptableObject — cost, damage, range, fireRate, projPrefab, targetsAir
- WaveConfig: computed at runtime by WaveManager from the formula (no asset)
- Tune balance by editing SOs, never code.

### Scene Object Graph (Game scene)

```

GameManager (singleton)
├─ EconomyManager (gold, lives, events)
├─ WaveManager (spawns, wave state, early-call)
├─ BuildManager (placement, selection, sell/upgrade)
├─ Path (waypoint list for ground; goal transform for air)
└─ UI Canvas
├─ HUD (gold, lives, wave, early-call button)
├─ BuildMenu (tower buttons, upgrade/sell panel)
└─ GameOverPanel

```

### Key Interfaces / Contracts

- ITargetable { Transform transform; float ProgressToGoal(); bool IsFlying; }
- Tower.Update(): query TargetingSystem → fire at target
- Enemy.TakeDamage(float dmg): apply armor, fire OnDeath → EconomyManager.AddGold
- Enemy reaches goal → EconomyManager.LoseLife(leakDmg)

### Pathing

- Ground: List<Vector2> waypoints; PathFollower lerps along them.
- Air: straight line spawn → goal transform (no waypoints).

### Events (C# Action)

- OnGoldChanged(int), OnLivesChanged(int), OnWaveChanged(int)
- OnEnemyKilled(Enemy), OnGameOver(int finalWave)

### Save System

None (v1). Score kept in memory; game-over screen reads WaveManager.CurrentWave.

---

## 15. DEFINITION OF DONE

The game is done when a player can launch it, place/upgrade/sell all 4 tower
types, survive endless waves of 5 enemy types (including flyers) with scaling
difficulty, earn and spend gold with early-call bonuses, lose at 0 lives, see
their wave score on a game-over screen, and restart — with no crashes, missing
UI, or placeholder-only art breaking the experience.

```

---

```

```
