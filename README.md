# 📦 Box Collection Prototype

A prototype built during on-job training at **XO Visions**. Guide a floating box across a field to collect spawning targets and rack up points — but avoid the grey wrapped box or the game ends immediately.

---

## 🎮 Gameplay Overview

Targets launch upward from below the field and arc through the air. Move your box into them to collect and score. Each target type carries a different point value, and the difficulty you pick at the start controls how fast they spawn.

- **Move** your box left and right across the field to intercept targets
- **Collect targets** to earn points — each type is worth a different amount
- **Avoid the grey wrapped box** — touching it ends the game instantly
- **Choose your difficulty** at the title screen to set the spawn pace

---

## ⚙️ Core Systems

### Game Flow & Difficulty (`GameManager.cs`, `DifficultyButton.cs`)
The title screen presents difficulty buttons (Easy / Medium / Hard). Each button carries an integer difficulty value — `startGame()` divides the base spawn rate of 1.5 seconds by that value, so higher difficulty means faster spawns. The title screen hides, the score resets, and the spawn coroutine kicks off. Game over shows a text overlay and a restart button; restart reloads the active scene from scratch.

### Target Spawning & Physics (`GameManager.cs`, `Target.cs`)
Targets are picked randomly from a list of prefabs and instantiated on a timed coroutine. On spawn, each target gets a random upward impulse force (between 18–24 units), random torque on all three axes for tumbling, and a randomised X position along the field. A particle effect fires at the spawn position. When collected, another particle burst plays at the point of contact and the target's `pointValue` is added to the score.

### Game Over Condition (`Target.cs`)
Any target tagged `"Bad"` triggers `GameOver()` on collision regardless of its point value. Everything else scores normally. The check is order-sensitive in code — the score updates first, then the bad-tag check fires — so if needed, the bad box could carry a point value without conflict.

### Player Movement (`PlayerController2.cs`)
The player box moves along the X-axis using Unity's legacy `Input.GetAxis("Horizontal")`, translated as `Vector3.forward` scaled by speed and `Time.deltaTime`. Hard X clamps at ±20 units keep the box inside the field boundary.

### Collision Detection (`DetectCollisions.cs`)
A simple trigger component — anything that enters the trigger zone is destroyed. Attached to the player box to clean up collected targets.

### Animal Spawner (`SpawnManager.cs`)
A secondary spawner using `InvokeRepeating` that places animal prefabs at random X/Z positions across the field. Starts after a 2-second delay at 1.5-second intervals.

---

## 🛠️ Built With

- **Engine:** Unity
- **Language:** C#
- **Packages:** TextMesh Pro, Unity UI

---

## 📁 Scripts

```
Scripts/
├── GameManager.cs          # Game state, score, spawn coroutine, difficulty, restart
├── DifficultyButton.cs     # UI button that passes difficulty int to GameManager
├── Target.cs               # Physics launch, point value, bad-box game over trigger
├── PlayerController2.cs    # Horizontal movement with X-axis boundary clamp
├── DetectCollisions.cs     # Trigger-based target destruction on player contact
└── SpawnManager.cs         # Secondary animal prefab spawner across the field
```

---

## 🚀 How to Run

1. Clone or download the repo
2. Open the project in **Unity 2021.3+**
3. Open the main scene
4. Hit **Play** and select a difficulty to start

---

## 🔭 Notes

This was built as a training prototype at XO Visions to explore core Unity concepts: physics-based spawning, trigger collision handling, UI-driven game state, and difficulty scaling. It covers the fundamentals of a game loop end-to-end in a single scene.

---

*Developed by [Osama Alzoabi](https://github.com/Cuboon) — see more projects on [ArtStation](https://artstation.com/woobdub)*
