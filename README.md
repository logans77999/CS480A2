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

## Linear Interpolation
### How it works:
- Added a player health bar
- Changed GameEnding criteria
- If player is within observer FOV and LOS, health drops smoothly and color changes as healthy decreases
- Game now ends when the healthbar is empty

## In-game
- The player now has a health bar that has been added to the UI in the top left of the screen
- While player is being detected by the observer:
    - The health bar drops a specified amount (40) over the transition duration (.5s)
        - Establishes a time value for the transition time (t = 0: health is still at 100, t = 0.5: health is at 80, t = 1: health is at 60. Transition stops if player is no longer being detected by the observer)
    - The color of the health bar changes as the bar decreases (healthRatio = 1.0 is full health = green, 0.1 = red)

## Heartbeat Sound System (in player script) 
### How it works:
- A counter increases when a player enters and observer's detection range
- It decreases when the player leaves the range

### In-game:
- Heartbeat starts when approaching the enemy in its danger zone
- Heartbeat stops when out of range
- There exists a "spooky" rectange that if you walk in front of it you will hear the heartbeat and get caught
- Although you can also walk inside in from behind and not get caught but still trigger the hearbeat from being near.

## Particle Effect (SweatParticles on John Lemon)
### How it works:
- A ParticleSystem called SweatParticles is attached to JohnLemon as a child object
- When health drops below 50%, the particle system is triggered by sweatEffect.Play()

### In-game:
- When JohnLemon's health drops to 50% or less, sweat beads begin to fly off his body.
- This gives the player a visual cue that they are at half health, aside from the health bar.
