using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pure data + maze generation (no GameObjects here).
/// The maze is a grid of cells. Walls live BETWEEN cells:
///   HWall[x, y] = horizontal wall along the bottom edge of cell (x, y)
///   VWall[x, y] = vertical wall along the left edge of cell (x, y)
/// Start cell is (0,0) (bottom-left). Goal cell is (Cols-1, Rows-1) (top-right).
/// </summary>
public class MazeData
{
    public readonly int Cols;
    public readonly int Rows;
    public readonly float CellSize;
    public readonly bool[,] HWall;   // [Cols, Rows + 1]
    public readonly bool[,] VWall;   // [Cols + 1, Rows]

    // Directions: 0 = right (+x), 1 = left (-x), 2 = front (+z), 3 = back (-z)
    static readonly int[] DX = { 1, -1, 0, 0 };
    static readonly int[] DY = { 0, 0, 1, -1 };

    public MazeData(int cols, int rows, float cellSize, int seed, float loopFactor)
    {
        Cols = cols;
        Rows = rows;
        CellSize = cellSize;
        HWall = new bool[cols, rows + 1];
        VWall = new bool[cols + 1, rows];

        for (int x = 0; x < cols; x++)
            for (int y = 0; y <= rows; y++)
                HWall[x, y] = true;
        for (int x = 0; x <= cols; x++)
            for (int y = 0; y < rows; y++)
                VWall[x, y] = true;

        System.Random rng = new System.Random(seed);
        Carve(rng);
        RemoveExtraWalls(rng, loopFactor);
    }

    public float Width { get { return Cols * CellSize; } }
    public float Depth { get { return Rows * CellSize; } }
    public Vector3 Center { get { return new Vector3(Width * 0.5f, 0f, Depth * 0.5f); } }

    public static int StepX(int dir) { return DX[dir]; }
    public static int StepY(int dir) { return DY[dir]; }

    /// <summary>World position of the middle of a cell.</summary>
    public Vector3 CellCenter(int x, int y, float height)
    {
        return new Vector3((x + 0.5f) * CellSize, height, (y + 0.5f) * CellSize);
    }

    /// <summary>True if there is NO wall when walking from cell (x,y) in direction dir.</summary>
    public bool CanMove(int x, int y, int dir)
    {
        switch (dir)
        {
            case 0: return !VWall[x + 1, y];
            case 1: return !VWall[x, y];
            case 2: return !HWall[x, y + 1];
            default: return !HWall[x, y];
        }
    }

    void SetWall(int x, int y, int dir, bool value)
    {
        switch (dir)
        {
            case 0: VWall[x + 1, y] = value; break;
            case 1: VWall[x, y] = value; break;
            case 2: HWall[x, y + 1] = value; break;
            default: HWall[x, y] = value; break;
        }
    }

    // Depth-first "recursive backtracker": always creates a maze that can be solved.
    void Carve(System.Random rng)
    {
        bool[,] visited = new bool[Cols, Rows];
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        List<int> options = new List<int>();

        visited[0, 0] = true;
        stack.Push(new Vector2Int(0, 0));

        while (stack.Count > 0)
        {
            Vector2Int c = stack.Peek();
            options.Clear();
            for (int d = 0; d < 4; d++)
            {
                int nx = c.x + DX[d];
                int ny = c.y + DY[d];
                if (nx >= 0 && nx < Cols && ny >= 0 && ny < Rows && !visited[nx, ny])
                    options.Add(d);
            }

            if (options.Count == 0)
            {
                stack.Pop();
                continue;
            }

            int pick = options[rng.Next(options.Count)];
            SetWall(c.x, c.y, pick, false);
            Vector2Int n = new Vector2Int(c.x + DX[pick], c.y + DY[pick]);
            visited[n.x, n.y] = true;
            stack.Push(n);
        }
    }

    // Knocks down a few random inner walls to create shortcuts (makes early levels easier).
    void RemoveExtraWalls(System.Random rng, float loopFactor)
    {
        int count = Mathf.RoundToInt(Cols * Rows * loopFactor);
        for (int i = 0; i < count; i++)
        {
            if (rng.Next(2) == 0)
            {
                int x = rng.Next(1, Cols);
                int y = rng.Next(0, Rows);
                VWall[x, y] = false;
            }
            else
            {
                int x = rng.Next(0, Cols);
                int y = rng.Next(1, Rows);
                HWall[x, y] = false;
            }
        }
    }

    /// <summary>Number of steps from (sx,sy) to every cell (breadth-first search).</summary>
    public int[,] DistancesFrom(int sx, int sy)
    {
        int[,] dist = new int[Cols, Rows];
        for (int x = 0; x < Cols; x++)
            for (int y = 0; y < Rows; y++)
                dist[x, y] = -1;

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        dist[sx, sy] = 0;
        queue.Enqueue(new Vector2Int(sx, sy));

        while (queue.Count > 0)
        {
            Vector2Int c = queue.Dequeue();
            for (int d = 0; d < 4; d++)
            {
                if (!CanMove(c.x, c.y, d)) continue;
                int nx = c.x + DX[d];
                int ny = c.y + DY[d];
                if (dist[nx, ny] >= 0) continue;
                dist[nx, ny] = dist[c.x, c.y] + 1;
                queue.Enqueue(new Vector2Int(nx, ny));
            }
        }
        return dist;
    }
}
