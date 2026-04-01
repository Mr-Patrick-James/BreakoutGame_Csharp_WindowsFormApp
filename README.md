# 🧱 Breakout Game

A classic Breakout arcade game built with **C# Windows Forms (.NET Framework 4.7.2)**.

Smash through bricks, survive 3 increasingly brutal levels, and chase the high score before you run out of lives.

---

## 🎮 Gameplay

- Control a paddle to bounce a ball and destroy all bricks on screen
- Clear all bricks to advance to the next level
- 3 levels total — each one faster and with more brick rows
- You have **3 lives** — lose them all and it's game over

### Controls

| Key | Action |
|-----|--------|
| ← Left Arrow | Move paddle left |
| → Right Arrow | Move paddle right |

---

## ⚡ Level Progression

| Level | Ball Speed | Brick Rows | Paddle Width |
|-------|-----------|------------|--------------|
| 1 | Normal | 3 | 150px |
| 2 | 2x | 4 | 130px |
| 3 | 4x | 5 | 110px |

Each level the ball doubles in speed and the paddle shrinks — good luck.

---

## 🏆 Scoring

- +1 point per brick destroyed
- Final score and elapsed time shown on game over / victory screen

---

## 🛠️ Requirements

- Windows
- Visual Studio 2019+ (or any IDE supporting .NET Framework)
- .NET Framework 4.7.2

### Asset Files (place in project root / build output)

| File | Description |
|------|-------------|
| `background.png` | Game background image |
| `player1_block.png` | Paddle sprite |
| `bricks.png` | Brick texture |

---

## 🚀 Running the Game

1. Clone or download the repo
2. Open `BreakoutGame.sln` in Visual Studio
3. Make sure the image assets are in the same directory as the executable
4. Hit **F5** to build and run

---

## 📁 Project Structure

```
BreakoutGame/
├── Form1.cs              # Game logic (ball, paddle, bricks, levels)
├── Form1.Designer.cs     # WinForms designer code
├── Program.cs            # Entry point
├── background.png        # Background asset
├── player1_block.png     # Paddle asset
└── bricks.png            # Brick asset
```

---

> Built with C# + GDI+ rendering. No external game engines — just raw Windows Forms and a love for retro games.
