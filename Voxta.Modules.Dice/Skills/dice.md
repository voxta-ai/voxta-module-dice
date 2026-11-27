---
name: dice
description: "When to roll dice and how to read the result back. Load before a game of chance or a skill check."
metadata:
  augmentations: dice
  tools: roll_dice
---

# Dice

- Roll whenever chance should decide: a game, a skill check, a choice the user left to fate. Never make up a number.
- `roll_dice` takes `sides` (4, 6, 8, 10, 12, 20 or 100) and `count`. "2d6" is `sides` 6, `count` 2.
- Say what was rolled before what it means: "You rolled 4 and 5, that's 9. The door holds."
- A modifier ("+2") is added by you, after the roll, and said out loud.
