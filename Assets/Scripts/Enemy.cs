using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A cube that wanders through the maze corridors. Touching it sends you back to
/// the start and costs a few seconds. (Used from Level 4 onwards.)
/// </summary>
public class Enemy : MonoBehaviour
{
    const float Height = 0.5f;

    MazeData maze;
    int cx, cy;          // cell we are in
    int tx, ty;          // cell we are walking to
    int lastDir = -1;
    float speed;
    System.Random rng;

    public void Init(MazeData mazeData, int cellX, int cellY, float moveSpeed, int seed)
    {
        maze = mazeData;
        cx = cellX;
        cy = cellY;
        speed = moveSpeed;
        rng = new System.Random(seed);
        transform.position = maze.CellCenter(cx, cy, Height);
        ChooseNext();
    }

    void ChooseNext()
    {
        List<int> options = new List<int>();
        for (int d = 0; d < 4; d++)
            if (maze.CanMove(cx, cy, d)) options.Add(d);

        // Avoid turning straight back unless it is a dead end.
        if (options.Count > 1 && lastDir >= 0) options.Remove(lastDir ^ 1);

        int dir = options[rng.Next(options.Count)];
        lastDir = dir;
        tx = cx + MazeData.StepX(dir);
        ty = cy + MazeData.StepY(dir);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        transform.Rotate(0f, 120f * Time.deltaTime, 0f);

        Vector3 target = maze.CellCenter(tx, ty, Height);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if ((transform.position - target).sqrMagnitude < 0.0001f)
        {
            cx = tx;
            cy = ty;
            ChooseNext();
        }

        PlayerController p = gm.Player;
        if (p != null)
        {
            Vector3 d = p.transform.position - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.75f * 0.75f) gm.PlayerCaught();
        }
    }
}
