# Rolling Dice RPG

Rolling Dice RPG is a console RPG written in C#. The player chooses a character class, rolls two dice, travels through a tile map, fights enemies, gains gold and experience, buys or sells equipment, and advances toward level 20 and the final boss.

**Version:** 0.0.2  
**Framework:** .NET Framework 4.8  
**Status:** SOLID refactoring in progress

## Project structure

| Folder | Purpose |
|---|---|
| `RDRPG-master-original/` | Original code before refactoring |
| `Refactored/` | Current refactoring attempt |
| `Refactored/Test game/` | Refactored console application |

The original implementation placed most of the game flow and business logic in `RDRPG-master-original/Test game/Program.cs`. The refactoring separates that code into data, character, logic and behaviour-related classes.

## Current features

- Main menu and rules menu
- Character name and class selection
- Warrior, Rogue, Monk and Cheat classes
- Dice movement and tile events
- Enemy encounters and combat actions
- Gold, experience and level progression
- Shop, inventory and equipment menus
- Healing potions and intelligence books
- Rare chest and mimic encounters
- Final boss at level 20

## SOLID changes already made

### Single Responsibility Principle

The data and behavior for separate parts of the game have started moving out of `Program`:

| Part | Namespace | Responsibility |
|---|---|---|
| `Person` | `RDRPG.characters` | Stores player state and grouped item/equipment models |
| `PersonManager` | `RDRPG.Logic` | Adds and removes inventory items |
| `ShopManager` | `RDRPG.Logic` | Processes item purchases |
| `Equipements` | `RDRPG.Logic` | Handles equipping, unequipping and item use |
| `CharacterClass` | `RDRPG.Logic` | Applies class-specific player values |
| `SetUpGame` | `RDRPG.Data` | Holds game title/version setup |
| `Data` | `RDRPG.Data` | Stores shop items and equipment mappings |

### Interface Segregation and Dependency Inversion

The inventory and shop operations use the `IPersonManager` and `IShopManager` contracts. `PersonManager` implements `IPersonManager`, and `ShopManager` implements `IShopManager`.

This is a partial Dependency Inversion step: contracts exist, but some classes still create their dependencies directly with `new`.

### Open/Closed Principle

The shop catalog is now centralized in the `Data.ItemsInShop` dictionary. Equipment names and defence values are also stored in dictionaries. This reduces duplicated item data and makes the catalog easier to update.

`ItemShopTypeEnum`, `EquipeType`, `ClassEnum` and the grouped item models replace several original numeric flags and separate arrays.

