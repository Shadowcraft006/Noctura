# Coop Survival Game Prototype

This project is an early prototype of a cooperative survival game set on a remote island.  
Players team up to survive nights of increasingly dangerous enemies while progressing through crafting, magic abilities, farming, mining and shared base building.

> **Status:** Early prototype – focused on core systems such as networking, saving, inventory and basic combat.

---

## 🌍 Core Concept

The game is designed as a **coop-focused survival experience**, where teamwork is essential:

- Explore and survive together on a hostile island  
- Fight off nightly waves of enemies  
- Progress through magic abilities, weapons, and tools  
- Build, farm, mine and expand your base  
- Share responsibilities and develop different roles within the group  

---

## 🛠️ Implemented Features (Current Prototype)

### 🔗 **Online Coop Multiplayer**
- Players can connect to each other **over the internet**
- Custom connection logic (no Unity Relay)
- Sessions are persistent:  
  When loading a save, the game waits until the **same players** who created it join again

### 💾 **Save & Load System**
- Full savegame support  
- Saves player data, world state and other prototype data  
- Cooperative load system (both players load into the shared save simultaneously)

### 🧍 **Player Controller**
- Movement (WASD)
- Jumping
- Basic stamina and movement smoothing (prototype level)

### 🎒 **Custom Inventory System**
- Entirely self-designed  
- Item slots, stack handling, use/equip logic  
- Switching between tools & weapons  
- Preparations for crafting and resource collection

### ⚔️ **Combat Prototype**
- Basic test mobs  
- Player can equip a sword and attack  
- Enemies can be killed  
- Damage logic + hit detection

### 👾 **AI & Pathfinding**
- Test mobs use **Unity NavMesh** for navigation  
- Basic chase + wander behaviour  
- Adjustable parameters for difficulty testing

---

## 🔮 Planned Features (High-Level Vision)
_Not implemented yet — included to show direction._  
- Farming & resource cycles  
- Mining system  
- Crafting  
- Magic skill trees  
- Enemy waves & increased nighttime difficulty  
- Cooperative base building  
- More weapons and tools  
- Progression systems  
- Improved online architecture  

---

## 🧩 Technical Overview
- **Engine:** Unity  
- **Language:** C#  
- **Networking:** Custom socket-based connection logic / Unity API  
- **AI:** Unity NavMesh  
- **Architecture:** Modular systems (Inventory, Saving, Networking, Combat in separate modules)

---

## 📝 Notes
This repository represents a **work-in-progress prototype** uploaded for portfolio and learning purposes.  
Some systems are experimental and will be refactored or replaced during development.

---

## 📬 Contact
If you're interested in the project or want to see more of my work, feel free to reach out.
