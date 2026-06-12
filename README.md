# 🧩 Block Blast Arcade

> A puzzle game built with C# and Windows Forms, bringing the classic Block Blast mechanic to desktop.

[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D6?style=flat&logo=windows)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/license-MIT-green?style=flat)](LICENSE)

---

## 🎮 Gameplay Video

<!-- Add gameplay GIF or screenshot here -->
> 📌 *Screenshots coming soon.*

---

## 🚀 Features

- 🟦 **Block placement** — drag and drop different shaped blocks onto the grid
- 💥 **Row/column clearing** — completed rows or columns are automatically cleared
- 🏆 **Scoring system** — earn points with every clear
- 💾 **High score saving** — your record is saved even after closing the app
- 🎯 **Full game experience** — main menu, game screen, and score screen

---

## 🛠️ Tech Stack

| Technology | Purpose |
|-----------|----------|
| C# | Application language |
| Windows Forms (WinForms) | Desktop UI framework |
| .NET Framework | Runtime environment |
| GDI+ | Game graphics and drawing operations |

---

## 📂 Project Structure

```
BlockBlastArcade/
├── WinFormsApp1/
│   ├── Form1.cs           # Main menu screen
│   ├── GameForm.cs        # Game screen — grid and block logic
│   ├── ScoreForm.cs       # Score screen
│   ├── Block.cs           # Block model and shape definitions
│   └── GameEngine.cs      # Game engine — placement and clearing logic
└── BlockBlastArcade.sln   # Visual Studio solution file
```

---

## ⚙️ Setup

### Requirements

- Visual Studio 2019 or later
- .NET Framework 4.7.2+
- Windows 10/11

### Steps

```bash
# 1. Clone the repo
git clone https://github.com/Mustafaerdm/BlockBlastArcade.git

# 2. Open BlockBlastArcade.sln in Visual Studio

# 3. Run (F5)
```

---

## 🎯 How to Play

```
1. Three block shapes appear at the bottom of the screen
2. Place a block onto any cell on the grid
3. When a row or column is completely filled, it clears and you earn points
4. The game ends when no block can fit on the grid
5. Your high score is saved automatically
```

---

## 🧠 What I Learned

Technical concepts I explored deeply while building this project:

- **2D grid logic** — managing the game board with multi-dimensional arrays
- **Drawing with GDI+** — using `Graphics`, `Rectangle`, and color operations
- **Event-driven programming** — block placement with mouse click/drag events
- **File I/O** — saving and reading the high score with `StreamWriter`/`StreamReader`
- **OOP principles** — modular structure with `Block` and `GameEngine` classes

---

## 🗺️ Future Plans

- [ ] Animated clearing effects
- [ ] Difficulty levels
- [ ] Online leaderboard
- [ ] Sound effects

---

## 👤 Developer

**Mehmet Mustafa Erdem**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=flat&logo=linkedin&logoColor=white)](https://linkedin.com/in/mehmet-mustafa-erdem-7073b4290)
[![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white)](https://github.com/Mustafaerdm)

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
