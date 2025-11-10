Scripts in this folder handle object interactions, physics reactions, and environmental effects in the game.
They define how objects burn, explode, break, transfer force, or deal damage when hit by spells or other objects.

ObjectInteractionManager.cs — main controller for fire, air, light, and water spell effects.

ThrowableObject.cs — handles object knockback and collision damage.

DestructionObject.cs — controls explosions and object destruction.

LocalKnockback.cs — applies knockback to separated parts after explosions.

ObjectBurning.cs — manages burning, fire spread, and fire damage.

InteractibleObjectStats.cs — stores object stats like HP, size, and element resistance.

VelocityDamage.cs — calculates damage from object velocity during collisions.

VelocityTransfer.cs — transfers momentum between colliding objects.