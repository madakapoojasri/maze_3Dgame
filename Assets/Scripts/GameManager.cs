using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// The brain of the game. It lives on one empty GameObject in the scene and does everything else
/// from code: builds the UI, builds each level, runs the timer, checks for win / lose.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Settings you can change in the Inspector")]
    public bool unlockAllLevels = false;      // tick this to test every level straight away
    public float playerSpeed = 6f;
    public float cellSize = 3f;               // width of each corridor
    public float caughtPenaltySeconds = 5f;   // time lost when an enemy touches you

    enum State { Menu, Ready, Playing, Won, Lost }

    const string UnlockedKey = "MazeAdventure_Unlocked";
    const string BestKeyPrefix = "MazeAdventure_Best_";

    State state = State.Menu;
    GameUI ui;
    CameraRig cameraRig;
    GameObject levelRoot;
    MazeData maze;
    PlayerController player;
    Vector3 goalPosition;
    int currentLevel;
    float timeLeft;
    float levelTimeLimit;
    float immuneUntil;

    public bool IsPlaying { get { return state == State.Playing; } }
    public PlayerController Player { get { return player; } }

    // ------------------------------------------------------------------ setup

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Time.timeScale = 1f;

        SetupCameraAndLight();
        ui = new GameUI(this);
        ui.Build();
        ShowMenu();
    }

    void SetupCameraAndLight()
    {
        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }
        cam.fieldOfView = 50f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(30, 39, 51, 255);
        cameraRig = cam.GetComponent<CameraRig>();
        if (cameraRig == null) cameraRig = cam.gameObject.AddComponent<CameraRig>();

        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light l = lightObject.AddComponent<Light>();
            l.type = LightType.Directional;
            l.shadows = LightShadows.Hard;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.65f);
    }

    // ------------------------------------------------------------------ screens

    public void ShowMenu()
    {
        ClearLevel();
        InputState.Clear();
        state = State.Menu;
        ui.ShowMenu(GetUnlockedCount());
    }

    public void RestartLevel()
    {
        StartLevel(currentLevel);
    }

    public void StartLevel(int index)
    {
        ClearLevel();
        InputState.Clear();

        currentLevel = Mathf.Clamp(index, 0, LevelConfig.All.Length - 1);
        LevelConfig cfg = LevelConfig.All[currentLevel];

        maze = new MazeData(cfg.cols, cfg.rows, cellSize, cfg.seed, cfg.loopFactor);
        levelRoot = MazeBuilder.BuildLevel(maze);
        player = MazeBuilder.CreatePlayer(maze, levelRoot.transform, playerSpeed);
        goalPosition = maze.CellCenter(maze.Cols - 1, maze.Rows - 1, 0.5f);
        SpawnEnemies(cfg);

        // Fair time limit = time for the fastest route x slack + extra seconds
        int[,] dist = maze.DistancesFrom(0, 0);
        int steps = dist[maze.Cols - 1, maze.Rows - 1];
        levelTimeLimit = Mathf.Ceil(steps * cellSize / playerSpeed * cfg.timeSlack + cfg.extraSeconds);
        timeLeft = levelTimeLimit;

        cameraRig.Setup(maze.Center, maze.Width, maze.Depth);

        state = State.Ready;
        player.canMove = true;
        ui.ShowHud(currentLevel + 1, LevelConfig.All.Length, BuildHint(cfg));
        ui.SetTimer(timeLeft);
    }

    string BuildHint(LevelConfig cfg)
    {
        string s = "Hold FRONT / BACK / LEFT / RIGHT to move.\nReach the red flag! Timer starts when you move.";
        if (cfg.enemies > 0)
            s += "\nAvoid the orange cubes (-" + caughtPenaltySeconds.ToString("0") + "s)!";
        return s;
    }

    void SpawnEnemies(LevelConfig cfg)
    {
        if (cfg.enemies <= 0) return;

        int[,] dist = maze.DistancesFrom(0, 0);
        int goalDist = dist[maze.Cols - 1, maze.Rows - 1];
        int minDist = Mathf.Max(5, goalDist / 4);

        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int x = 0; x < maze.Cols; x++)
            for (int y = 0; y < maze.Rows; y++)
                if (dist[x, y] >= minDist && !(x == maze.Cols - 1 && y == maze.Rows - 1))
                    candidates.Add(new Vector2Int(x, y));

        System.Random rng = new System.Random(cfg.seed + 7);
        for (int i = 0; i < cfg.enemies && candidates.Count > 0; i++)
        {
            int k = rng.Next(candidates.Count);
            Vector2Int c = candidates[k];
            candidates.RemoveAt(k);
            Enemy e = MazeBuilder.CreateEnemy(levelRoot.transform);
            e.Init(maze, c.x, c.y, cfg.enemySpeed, cfg.seed * 31 + i);
        }
    }

    void ClearLevel()
    {
        if (levelRoot != null)
        {
            levelRoot.SetActive(false);
            Destroy(levelRoot);
            levelRoot = null;
        }
        player = null;
    }

    // ------------------------------------------------------------------ game loop

    void Update()
    {
        ui.Tick();

        if (Input.GetKeyDown(KeyCode.Escape))      // also the Android "back" button
        {
            if (state == State.Menu) Application.Quit();
            else ShowMenu();
        }
        if (Input.GetKeyDown(KeyCode.R) && state != State.Menu) RestartLevel();

        if (state == State.Ready)
        {
            if (InputState.Read().sqrMagnitude > 0.01f)
            {
                state = State.Playing;
                ui.HideHint();
            }
        }

        if (state == State.Playing)
        {
            timeLeft -= Time.deltaTime;
            ui.SetTimer(timeLeft);

            Vector3 toGoal = player.transform.position - goalPosition;
            toGoal.y = 0f;
            if (toGoal.magnitude < 1.0f) Win();
            else if (timeLeft <= 0f) Lose();
        }
    }

    public void PlayerCaught()
    {
        if (state != State.Playing || Time.time < immuneUntil) return;
        immuneUntil = Time.time + 1.5f;
        timeLeft -= caughtPenaltySeconds;
        player.Respawn(maze.CellCenter(0, 0, 0.45f));
        ui.ShowToast("Caught! -" + caughtPenaltySeconds.ToString("0") + "s");
    }

    void Win()
    {
        state = State.Won;
        player.canMove = false;
        InputState.Clear();

        float elapsed = levelTimeLimit - timeLeft;
        float best = GetBestTime(currentLevel);
        bool newBest = best <= 0f || elapsed < best;
        if (newBest)
        {
            best = elapsed;
            PlayerPrefs.SetFloat(BestKeyPrefix + currentLevel, best);
        }

        int total = LevelConfig.All.Length;
        int unlocked = PlayerPrefs.GetInt(UnlockedKey, 1);
        if (currentLevel + 2 > unlocked) PlayerPrefs.SetInt(UnlockedKey, Mathf.Min(currentLevel + 2, total));
        PlayerPrefs.Save();

        string body = "Time: " + elapsed.ToString("0.0") + "s\nBest: " + best.ToString("0.0") + "s";
        if (newBest) body += "  (new record!)";

        if (currentLevel < total - 1)
        {
            ui.ShowMessage("Level Complete!", body,
                           "NEXT LEVEL", delegate { StartLevel(currentLevel + 1); },
                           "REPLAY", delegate { RestartLevel(); });
        }
        else
        {
            ui.ShowMessage("You Win!", "You finished all " + total + " levels!\n" + body,
                           "MENU", delegate { ShowMenu(); },
                           "REPLAY", delegate { RestartLevel(); });
        }
    }

    void Lose()
    {
        state = State.Lost;
        player.canMove = false;
        InputState.Clear();
        ui.SetTimer(0f);
        ui.ShowMessage("Time's Up!", "Don't give up - you can do it!",
                       "TRY AGAIN", delegate { RestartLevel(); },
                       "MENU", delegate { ShowMenu(); });
    }

    // ------------------------------------------------------------------ saved progress

    public int GetUnlockedCount()
    {
        int total = LevelConfig.All.Length;
        if (unlockAllLevels) return total;
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, total);
    }

    public float GetBestTime(int levelIndex)
    {
        return PlayerPrefs.GetFloat(BestKeyPrefix + levelIndex, 0f);
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        for (int i = 0; i < LevelConfig.All.Length; i++)
            PlayerPrefs.DeleteKey(BestKeyPrefix + i);
        PlayerPrefs.Save();
    }
}
