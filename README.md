# Spider Flip

A 2D endless runner made in Unity for the Simple 2D Game group assignment. A spider stays on the left side of the screen while saws and logs scroll toward it, and you flip between the floor and the ceiling to get past them. The longer you survive, the higher your score.

## How to play

Left-click or press Space to flip gravity. The spider falls to the other surface and hangs upside down when it's on the ceiling. Clicking a UI button doesn't flip the spider.

Press Esc or the II button in the top left corner to pause.

Touching a saw ends the run. Logs are solid, so you can land on top of one (or under one, when it hangs from the ceiling), but running into the side of a log also ends the run.

## Score and difficulty

The score is your survival time in seconds multiplied by 1000, so surviving 6.8 seconds gives 6800. It's shown in the top right corner and stops counting while the game is paused.

The scroll speed starts at 6 units per second and goes up by 0.1 every second until it reaches 10. At the start, obstacles spawn 1.6 seconds apart. That gap shrinks as the game speeds up but never drops below 0.9 seconds, and each gap gets a random extra of up to 0.5 seconds. Every obstacle appears on either the floor or the ceiling at random, half hidden inside the platform.

## Scenes

| Scene | Contents | Buttons |
| --- | --- | --- |
| GameMenu | Title and rules | Play opens GameScene. Quit closes the game. |
| GameScene | The game, the live score and a pause panel | II pauses. The pause panel has Continue, Retry and Quit (back to GameMenu). |
| GameOver | Final score | Retry opens GameScene. Menu opens GameMenu. |

Pause is a panel inside GameScene rather than a separate scene, so Continue picks the run up where it stopped.

## Assignment requirements

UI elements: the title, the rules, the live score and the final score are TextMeshPro text on a Canvas. Play, Quit, Retry, Menu, Continue and II are UI buttons, and the pause menu is a UI panel.

Scene management: GameMenu and GameOver are new scenes. The game moves between all three scenes with `SceneManager.LoadScene`, and the final score reaches the GameOver scene through the static field `GameManager.Score`.

## Scripts

All scripts are in `Assets/Scripts`.

| Script | What it does |
| --- | --- |
| `PlayerController` | Reads click and Space input, flips gravity and the sprite, and loads GameOver when the spider hits a saw or the side of a log |
| `GameManager` | Counts the score, raises the speed over time, and handles pause and resume |
| `Spawner` | Spawns a random saw or log on the floor or the ceiling |
| `Obstacle` | Moves a saw or log to the left at the current speed and deletes it once it's off screen |
| `SceneLoader` | Methods the buttons call: `LoadGame()`, `LoadMenu()` and `QuitApp()` |
| `GameOverUI` | Shows the final score on the GameOver screen |

The saw and log prefabs are in `Assets/Prefabs`. Both use a kinematic Rigidbody2D. The saw has a trigger collider and the log has a solid one, which is how the player can stand on a log but not on a saw. The spider has a dynamic Rigidbody2D with gravity scale 4 and its X position frozen.

## Running the project

1. Install Unity 6000.3.8f1 through Unity Hub.
2. Clone this repository and add the folder to Unity Hub as a project.
3. Open `Assets/Scenes/GameMenu.unity` and press Play.

The project uses URP with the 2D renderer and the new Input System. The scene order in Build Profiles is GameMenu, GameScene, GameOver.

The Quit button on the menu only closes a built game. In the Editor it prints "Game quit" to the Console.
