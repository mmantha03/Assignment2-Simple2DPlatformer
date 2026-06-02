## Overview

Players must move through a 2D platformer level with platforms, coins, hazards, water, and an enemy before reaching the finish area.

---

## Gameplay

The objective is to collect every coin in the level and then reach the finish area.

Players must:

1. Navigate across platforms.
2. Avoid the enemy, spikes, and water.
3. Collect all available coins.
4. Reach the goal flag after collecting all coins.

If the player touches an enemy, hazard, or water, the level automatically restarts.
If the player does not collect all coins, they cannot complete the level.

---

## Controls

| Action | Controls |
|----------|----------|
| Move Left | A or Left Arrow |
| Move Right | D or Right Arrow |
| Jump | Spacebar, W, or Up Arrow |
| Double Jump | Press jump again while airborne |

---

## Features

### Player Movement

- Horizontal movement
- Ground detection
- Jumping
- Double jump functionality

### Collectible System

- Players must collect every coin.
- Coins disappear when collected.
- Progress is tracked until all collectibles are obtained.

### Enemy System

- The enemy patrols back and forth.
- Contact with the enemy restarts the level.

### Win Condition

- All coins have been collected.
- The player reaches the goal flag.
- A win message prints in the Unity Console.

### Lose Condition

The player loses if:

- They collide with an enemy.
- They touch spikes.
- They fall into the water.

When this occurs:

- The level automatically restarts.
- Progress resets.

---

## Visual Design

The game uses a simple 2D platformer style with:

- Platform-based level design
- Coin collectibles
- A player character
- A patrolling enemy
- A water hazard
- A finish flag

## Technologies Used

- Unity
- C#

## How to Play

1. Start the game.
2. Move through the level using the keyboard.
3. Collect all coins.
4. Avoid enemies and hazards.
5. Reach the finish flag after collecting every coin.
