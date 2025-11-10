In this folder are 2 scripts for character moving by swipes. Scripts are from runner game where character move only by X and Y axies.

Swipe detection is made by using the new Unity input system.
The code detects the start and end positions of a swipe, then calculates the direction in which the player wants to move the character.

Character can move between nine predefined positions, arranged in a 3x3 grid.
These positions are stored in a Dictionary, where each key represents a cell in the grid, 
and each value contains the corresponding world position as a Vector2.

A separate boolean matrix "movementMatrix" defines which cells are accessible or blocked.
When the player swipes, the character’s current position is checked against the matrix to determine whether movement in the chosen direction is possible.

If movement is allowed, the character smoothly transitions to the new target position.
Otherwise, a short rotation animation is triggered to indicate that movement in that direction is not possible.

After a short delay, the character automatically returns to the central position.