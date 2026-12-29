# Rolling Dice RPG

A console RPG written in C#. You choose a class, roll two dice to move forward, fight enemies, level up, buy equipment in the shop and try to reach level 20 to face the final boss.

**Version:** 0.0.2
**Status:** Refactoring in progress

## About this refactoring

In the original code, almost everything was inside one `Program` class: game flow, character setup, combat, shop, inventory and item data. I am reorganizing it by applying the **SOLID** principles, so it is easier to read, maintain and extend. This work is not finished yet.

## What I have done so far

### 1. Single Responsibility Principle (SRP)

I started moving each responsibility to its own place:

| Part | Namespace | Responsibility |
|---|---|---|
| `Person` | `RDRPG.characters` | Holds the player's data |
| `PersonManager` | (inventory logic) | Adds and removes the player's items |
| `ShopManager` | `RDRPG.Logic` | Handles buying items |
| `SetUpGame` | `RDRPG.Data` | Holds the game name and version, and prepares the game at start |
| `Data` | `RDRPG.Data` | Stores the list of items |
| `Program` | `RDRPG` | Runs the menus and the game flow |

### 2. Interfaces (first step toward Dependency Inversion)

I added `IPersonManager` and `IShopManager`, so the code can depend on a contract instead of a specific class. The classes are still created directly with `new`, so this principle is only partly applied.

### 3. Item data in one place (preparing for Open/Closed)

Items are now defined in a dictionary inside the `Data` class, where each item has an ID. The goal is to add new items without changing the game logic. Some methods still check item IDs and names one by one, so this is not complete.

### 4. Better data models

I replaced several separate arrays with classes that group related information:

- `InventoryItems`: an item in the player's bag
- `PartsWearable`: an equipment slot and what is worn in it
- `ItemsShop`: an item sold in the shop
- `DicProperties`: the values of the two dice

I also added a `Class` enum (`Warrior`, `Rogue`, `Monk`, `Cheat`) to replace the class numbers.

## Next steps

- Update `Program` to use the new models
- Move combat, inventory, equipment and level up logic into their own classes
- Pass dependencies through constructors (Dependency Injection)
- Replace the repeated equip methods with one general design (Open/Closed)
- Replace the repeated class setup code with one shared method