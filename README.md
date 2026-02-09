# Bandit-Survivor-Game

> A 2D survival game inspired by *Vampire Survivors*, built with **Unity** and **C#**.
> Featuring a data-driven upgrade system.

[![Gameplay Demo] https://youtu.be/AEYwRAMZMMk]

## 🎮 Game Overview
Survivors-like game where the player fights against constantly spawning 5 distinct enemy types. The goal is to survive as long as possible, collect gems, and upgrade character stats.

## ⚙️ Technical Features & Architecture

### 1. Data-Driven Upgrade System (Scriptable Objects)
Instead of hardcoding item stats, I utilized **Scriptable Objects** to decouple data from logic.
- **Modularity:** New weapons/upgrades can be added via Unity Inspector without modifying the codebase.
- **UI Binding:** The Shop UI automatically populates icons, descriptions, and costs from these data assets.

### 2. Save & Load System (Binary Serialization)
Implemented a robust persistence system using **BinaryFormatter** and **FileStream**.
- Saves player's high score, total kills, and currency.
- **Why Binary?** Chosen to handle low-level file stream operations and ensure data is not easily editable by the user (unlike plain JSON).

## 🛠️ Tech Stack
- **Engine:** Unity 2022.3 LTS
- **Language:** C#
- **Patterns:** Singleton (Managers), Observer (Events), Factory (Spawners)

---
*Developed by Mete Alkan. This project is part of my technical portfolio.*
