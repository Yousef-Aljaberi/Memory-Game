<div align="center">

# 🧠🃏 Memory Game

**A simple desktop card-matching puzzle game built with C# and Windows Forms, featuring a dynamic code-generated 4×4 grid, randomized card shuffling, a live timer, and a hint system.**

![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Framework-Windows_Forms-0078D7?style=for-the-badge&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/IDE-Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

[Overview](#overview) • [Screenshots](#screenshots) • [Features](#features) • [Technologies](#technologies) • [Getting Started](#getting-started) • [How It Works](#how-it-works) • [Author](#author)

---

</div>

## Overview

**Memory Game** is a classic desktop puzzle game created to practice C# and Windows Forms fundamentals. The player needs to find 8 matching pairs of hidden fruit and food cards on a 4×4 grid. At the start of each round, all cards are briefly revealed for 1.5 seconds before flipping face-down, challenging the player to remember their positions and match them all.

---

## Screenshots

|            Game Board            |            Game Result            |
| :------------------------------: | :-------------------------------: |
| ![Game Board](Screenshots/1.png) | ![Game Result](Screenshots/2.png) |

---

## Features

- **Dynamic Code-Built UI:** All controls—including the container panel, the 4×4 card grid, labels, and custom circular buttons—are created and positioned purely in C# code without relying on the Visual Studio Form Designer.
- **4×4 Card Grid:** 16 interactive cards representing 8 unique pairs.
- **Random Card Shuffling:** Duplicates the base image list and shuffles the cards randomly at the beginning of every round.
- **Initial Preview:** Shows all cards for 1.5 seconds when the game starts so the player can memorize their spots.
- **Elapsed Time Counter:** Tracks how long the player takes to finish the round (`Minutes : Seconds`), starting on the first click.
- **One-Time Hint Button:** Reveals all remaining unmatched cards for 1 second, then hides the button for the rest of the round.
- **Card Matching & Validation:** Compares every two selected cards, disables matched pairs, and flips mismatched ones back automatically.
- **Restart & Play Again:** Includes a restart button to reset the board anytime and a prompt to start a new round after winning.

---

## Technologies

| Technology        | Usage                                                      |
| :---------------- | :--------------------------------------------------------- |
| **C#**            | Game logic, dynamic controls, shuffling logic, and timers  |
| **Windows Forms** | Desktop graphical user interface (GUI) and custom controls |
| **Visual Studio** | Integrated Development Environment (IDE)                   |

---

## Getting Started

### Prerequisites

- Windows OS
- Visual Studio with the **.NET Desktop Development** workload
- The .NET Framework or .NET version targeted by the project

### Installation & Running

1. Clone the repository:

```bash
git clone [https://github.com/Yousef-Aljaberi/Memory-Game.git](https://github.com/Yousef-Aljaberi/Memory-Game.git)

```

2. Open the solution file (`.sln`) in **Visual Studio**.
3. Build the solution using `Ctrl + Shift + B`.
4. Press `F5` to run the game.

---

## How It Works

### 1. Building the UI via Code

Instead of manually placing 16 `PictureBox` controls in the Form Designer, the `InitializeGameControls` and `InitializeImageBoxes` methods generate the panel, buttons, labels, and the 4×4 grid dynamically using loops and coordinate calculations.

### 2. Duplicating & Shuffling the Cards

At the start of every round (`StartGame`), the board is prepared in three simple steps:

- **Creating Pairs:** A temporary `List<Image>` calls `AddRange(AllImages)` twice on the 8 base images to form a list of 16 images (8 pairs).
- **Randomizing Positions:** A loop iterates through the list and swaps each image with another at a random index (`Random.Next`), scattering the pairs across the board.
- **Assigning to Cards:** Each shuffled image is stored inside the card's `Tag` property while its visible `BackgroundImage` is set to the question mark icon (`Q`).

### 3. Managing Flow with Timers & State

- **Game State (`GameInfo`):** A `struct` keeps track of total pairs, matched pairs, and the two currently selected cards (`FirstPictureBox` and `SecendPictureBox`).
- **Coordinated Timers:** Four `Timer` objects handle the initial preview (`StartGameTimer`), the mismatch flip-back delay (`SwichImagesTimer`), the hint duration (`HinitsTimer`), and the stopwatch (`GameTimeTimer`).
- **Click Prevention:** Input is ignored while preview, hint, or mismatch timers are running so the player cannot flip extra cards out of turn.

---

## Author

<div align="center">

**Yousif Aljaberi**

<a href="https://www.linkedin.com/in/yousif-aljaberi-004278408/" target="_blank">
  <img src="https://img.shields.io/badge/LinkedIn-Connect-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/>
</a>
&nbsp;
<a href="https://github.com/Yousef-Aljaberi" target="_blank">
  <img src="https://img.shields.io/badge/GitHub-Follow-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/>
</a>

</div>
