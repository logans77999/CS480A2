# 480 Assignment 2 
## Team Members: Logan Sommerville, Tristyn Lindsay, Harrison Ramos

### Work Division
- Logan: Linear interpolation
- Tristyn: Particle
- Harrison: Dot Product + Sound

## Dot Product (in observer script)
### How it works:
- Observer (Ghost/Gargoyle POV object) calculate the direction to the player
- Dot product compares observer's forward direction with player's direction
- If player is within observer FOV (Field of View), raycast is used to check LOS (Line of Sight)
- If both occur, player is considered caught and the game ends

### In-game: 
- The observer only detects the player in relation to the compare logic (dot > ?) Default being 0.5
- 1.0	| directly in front
- 0.7	| slightly in front
- 0.5	| wide front cone
- 90° | side
- < 0 | behind
- In the default setting the player is not detected from behind or outside the FOV

## Heartbeat Sound System (in player script) 
### How it works:
- A counter increases when a player enters and observer's detection range
- It decreases when the player leaves the range

### In-game:
- Heartbeat starts when approaching the enemy in its danger zone
- Heartbeat stops when out of range
- There exists a "spooky" rectange that if you walk in front of it you will hear the heartbeat and get caught
- Although you can also walk inside in from behind and not get caught but still trigger the hearbeat from being near.
