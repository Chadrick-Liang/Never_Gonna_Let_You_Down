# Never Gonna Let You Down

A 2D game built in Unity within a 3 day solo game jam for SUTD's Game Development & Design course 50.033. The task prompt given was Rick Astley's *Never Gonna Give You Up*, which inspired the idea of a bodyguard who literally can't let his employer down. 

### Context

You are a bodyguard with a wealthy employer. Your boss has thrown his prized possessions out of his burning penthouse before jumping himself. Use a trampoline to catch him and soften the fall. He also expects you to save his belongings.

You have 60 seconds, three hearts and one trampoline. Keep your employer airborne and catch at least **$300,000** in valuables before time runs out.

![A bodyguard races across the pavement to bounce his employer back into the air as valuables fall from the penthouse](docs/media/gameplay.gif)

[![Download for Windows](https://img.shields.io/badge/Download_for_Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Chadrick-Liang/Never_Gonna_Let_You_Down/releases/latest/download/NeverGonnaLetYouDown_Windows.zip)

## How to play

Move with **A / D** or **<- / ->**. 

Catch your boss in the middle of the trampoline to send him straight up. Catch him near either edge to send him off at an angle. A well-placed bounce buys you time to chase a falling valuable.

| What falls | What happens |
| --- | --- |
| Pottery | Catch it for $10,000. |
| Champagne | Bank $50,000, then move at 40% speed for six seconds. |
| Brick | Take a hit and lose a heart. |
| Your boss | Let him hit the ground and lose a heart. |

Even if you hit the target early, you still have to survive until the clock runs out.

## Gameplay

| Main menu | On the job |
| --- | --- |
| ![Title screen with a high score and Play button](docs/media/main_menu.png) | ![The bodyguard lines up a catch with one heart left](docs/media/gameplay.png) |
| **A successful rescue** | **A missed catch** |
| ![Victory screen with $440,000 saved](docs/media/victory_screen.png) | ![Failure screen after dropping the employer](docs/media/failure_screen.png) |

## Run the game

**Windows build**: If you have the Windows build ZIP, extract the entire archive and run `game_jam.exe`. Keep the executable alongside `game_jam_Data`, `UnityPlayer.dll` and the other extracted files. Unity is only needed to run the project from source.

**From source**

1. Clone this repository or extract GitHub's source ZIP.
2. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it with Unity **6000.3.24f1**.
3. Open [StartMenu.unity](Assets/Game/Scenes/StartMenu.unity) and press **Play** in the editor.

## Inside the project

The game uses Unity 2D and C#. Three places to start exploring the code are

- [TrampolineBounce.cs](Assets/Game/Scripts/Gameplay/TrampolineBounce.cs) converts the collision point into a position relative to the trampoline's centre, then sets the employer's horizontal and vertical velocity.
- [GameSession.cs](Assets/Game/Scripts/Gameplay/GameSession.cs) tracks the round, checks the win condition and sends score and health updates to the HUD through [event channels](Assets/Game/Scripts/Architecture/GameEvent.cs).
- [`GameEvent<T>`](Assets/Game/Scripts/Architecture/GameEvent.cs) uses C# generics and a listener interface to create strongly typed ScriptableObject event channels. Gameplay code can raise events decoupled from UI and audio systems.
- [GameBalance.asset](Assets/Game/Data/GameBalance.asset) stores the round length, bounce speeds, spawn rates and champagne penalty in a ScriptableObject so they can be tuned in the Inspector.
