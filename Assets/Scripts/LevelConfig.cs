using UnityEngine;

/// <summary>
/// The list of levels. Each level is harder than the one before:
/// bigger maze, fewer shortcuts, less spare time, more moving enemies.
/// Edit the numbers in the "All" list to design your own levels.
/// </summary>
public class LevelConfig
{
    public int cols;            // maze width in cells
    public int rows;            // maze height in cells
    public int seed;            // same seed = same maze every time
    public float loopFactor;    // 0 = one single path (hard), higher = extra shortcuts (easy)
    public float timeSlack;     // time limit = fastest route time x this number (lower = harder)
    public float extraSeconds;  // bonus seconds added to the time limit
    public int enemies;         // number of patrolling enemy cubes
    public float enemySpeed;    // enemy speed (player speed is 6)

    public LevelConfig(int cols, int rows, int seed, float loopFactor,
                       float timeSlack, float extraSeconds, int enemies, float enemySpeed)
    {
        this.cols = cols;
        this.rows = rows;
        this.seed = seed;
        this.loopFactor = loopFactor;
        this.timeSlack = timeSlack;
        this.extraSeconds = extraSeconds;
        this.enemies = enemies;
        this.enemySpeed = enemySpeed;
    }

    public static readonly LevelConfig[] All = new LevelConfig[]
    {
        //                 cols rows seed  loops slack extra enemies speed
        new LevelConfig(    5,   5,  101, 0.30f, 6.0f, 10f,  0,   0f),   // Level 1 - tiny, shortcuts
        new LevelConfig(    7,   7,  202, 0.20f, 5.0f, 10f,  0,   0f),   // Level 2
        new LevelConfig(    9,   9,  303, 0.12f, 4.2f, 10f,  0,   0f),   // Level 3
        new LevelConfig(   10,  10,  404, 0.08f, 3.8f, 10f,  1, 2.5f),   // Level 4 - first enemy
        new LevelConfig(   12,  12,  505, 0.05f, 3.4f, 12f,  2, 2.8f),   // Level 5
        new LevelConfig(   14,  14,  606, 0.03f, 3.1f, 12f,  3, 3.1f),   // Level 6
        new LevelConfig(   16,  16,  707, 0.00f, 2.8f, 12f,  4, 3.4f),   // Level 7 - no shortcuts
        new LevelConfig(   18,  18,  808, 0.00f, 2.6f, 15f,  5, 3.7f),   // Level 8 - final maze
    };
}
