# Maze Adventure – 3D Maze Game (Unity 2018.4.36f1)

A simple, beginner-friendly 3D maze game. Roll the blue ball through the maze to the red flag
before the timer runs out. Works with keyboard **and** on-screen touch buttons (FRONT / BACK / LEFT / RIGHT),
so it is ready for phones.

**Features:** countdown timer · goal flag · restart button · level menu · 8 levels with rising difficulty ·
moving enemies from level 4 · best times saved · portrait + landscape support · no paid assets, no downloads.

---

## STEP-BY-STEP: from ZIP to playing

### Step 1 – Unzip
Right-click `MazeAdventure_Unity2018.zip` → **Extract All** (Mac: double-click).
You get a folder called `MazeAdventure_Unity2018` containing `Assets` and `ProjectSettings`.
Move it somewhere simple, e.g. `C:\UnityProjects\` (avoid very long paths).

### Step 2 – Open it in Unity 2018.4.36f1
**With Unity Hub:** *Projects → Add* → pick the `MazeAdventure_Unity2018` folder → set the Unity version
to **2018.4.36f1** → click the project.
**Without Hub:** start Unity 2018.4.36f1 → *File → Open Project* (or *Open*) → choose the folder.

The first open takes a minute while Unity imports.

### Step 3 – Let the project set itself up (automatic)
When the import finishes, a script creates everything for you:
* the colour materials (`Assets/Resources`)
* the scene `Assets/Scenes/MazeGame.unity` (Camera + Light + GameManager)
* phone-friendly Player Settings (auto-rotate)

You will see this in the **Console**: `Maze Adventure: scene created ... Press Play!`
A new top menu **Maze Adventure** also appears (just like your screenshot).

> If the scene is not open: double-click `Assets/Scenes/MazeGame.unity`, or use
> **Maze Adventure → Open Game Scene**. If something looks wrong: **Maze Adventure → Create Game Scene**
> rebuilds it.

### Step 4 – Press Play ▶
1. Pick **LEVEL 1** in the menu.
2. Move with **W A S D / arrow keys**, or click-and-hold the on-screen **FRONT / BACK / LEFT / RIGHT** buttons.
3. The timer starts when you first move. Reach the red flag to win. **RESTART** restarts the level, **MENU** goes back.

Tip: to test the phone layout, open the **Game** tab → change the aspect dropdown to a portrait ratio like **9:16**.

### Step 5 – (Optional) Unlock every level for testing
Click **GameManager** in the Hierarchy → in the Inspector tick **Unlock All Levels**.
To clear saved progress: **Maze Adventure → Reset Saved Progress**.

---

## Levels

| Level | Maze size | Shortcuts | Time slack | Enemies |
|------:|:---------:|:---------:|:----------:|:-------:|
| 1 | 5 × 5   | many | very generous | 0 |
| 2 | 7 × 7   | some | generous | 0 |
| 3 | 9 × 9   | few  | normal | 0 |
| 4 | 10 × 10 | few  | tighter | 1 |
| 5 | 12 × 12 | rare | tight | 2 |
| 6 | 14 × 14 | rare | tight | 3 |
| 7 | 16 × 16 | none | very tight | 4 |
| 8 | 18 × 18 | none | hardest | 5 |

Time limit = (fastest route time × "slack") + bonus seconds, so every level is always fair.
An enemy (orange cube) sends you back to the start and costs 5 seconds.

**Want to change a level?** Open `Assets/Scripts/LevelConfig.cs` – each level is one line of numbers.
Add a line to add a level; the menu grows automatically (the menu layout fits 8 buttons).

---

## What each script does

| Script | Job |
|---|---|
| `GameManager.cs` | Main controller: menu, start level, timer, win / lose, saved progress |
| `LevelConfig.cs` | The list of levels (size, difficulty, enemies) |
| `MazeData.cs` | Generates a random-looking but always-solvable maze |
| `MazeBuilder.cs` | Turns the maze data into floor, walls, flag, ball, enemies |
| `PlayerController.cs` | Moves the ball |
| `Enemy.cs` | Patrolling enemy cube |
| `CameraRig.cs` | Frames the whole maze in portrait or landscape |
| `GameUI.cs`, `UIFactory.cs` | Builds all menus and buttons from code |
| `HoldButton.cs`, `InputState.cs` | Touch buttons + keyboard input |
| `GameMaterials.cs` | The game's colours |
| `Editor/MazeAdventureSetup.cs` | The **Maze Adventure** menu and automatic setup |

Everything is created from code, so there is nothing to drag and drop.

---

## Build for your phone

### Android
1. Install Unity's **Android Build Support** (Unity Hub → Installs → your 2018.4.36f1 → Add Modules → Android Build Support + SDK/NDK + OpenJDK).
2. **File → Build Settings → Android → Switch Platform**.
3. **Maze Adventure → Apply Mobile Settings** (auto-rotate + package name `com.mazeadventure.game`).
4. On the phone: Settings → About phone → tap *Build number* 7 times → enable **USB debugging**; plug it in.
5. **Build And Run**. (Or tick *Build App Bundle / choose Build* to get an `.apk` and copy it to the phone.)

### iOS
Build Settings → iOS → Switch Platform → Build → open the Xcode project and run it (needs a Mac).

### Windows / Mac / WebGL
Build Settings → choose the platform → Build.

---

## Troubleshooting

| Problem | Fix |
|---|---|
| Empty scene after opening | Double-click `Assets/Scenes/MazeGame.unity` |
| No scene file / no "Maze Adventure" menu | Wait for the import spinner to finish; if it's still missing, check the Console for red errors |
| Pink objects in a phone build | **Maze Adventure → Create Game Scene**, then build again (materials must exist in `Assets/Resources`) |
| Buttons don't respond | Make sure an **EventSystem** exists (it is created automatically) and you are in the **Game** view |
| Ball feels too fast / slow | GameManager → **Player Speed** |
| Corridors too narrow / wide | GameManager → **Cell Size** |
| Want to start over | **Maze Adventure → Reset Saved Progress** |

Controls: **WASD / arrows** move · **R** restarts · **Esc / Android Back** returns to the menu.
