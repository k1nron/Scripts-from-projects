In this folder is 1 script for knockbacking object after air spell hit.

The AdjustKnockback function is responsible for calculating the direction in which the object should be knocked back.

It calculates the spell direction based on the difference between the spell’s start and end positions.

Next, it calls the "AngleCosCalculations" function to determine the angle between the spell’s direction and the nearest enemy.
This function, in turn, uses "FindNearestEnemy", which scans for all nearby colliders with the "Enemy" tag and identifies the closest one.

If the calculated angle is less than 31 degrees, the object is knocked back toward the enemy’s direction.
Otherwise, the knockback follows the original spell direction.

