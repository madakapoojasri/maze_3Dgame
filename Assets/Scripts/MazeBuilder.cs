using UnityEngine;

/// <summary>
/// Turns a MazeData into real 3D objects: floor, walls, start pad, goal flag, player, enemies.
/// Everything is made from Unity's built-in cubes/spheres - no art files needed.
/// </summary>
public static class MazeBuilder
{
    public const float WallHeight = 1.6f;
    public const float WallThickness = 0.35f;

    public static GameObject BuildLevel(MazeData m)
    {
        GameObject root = new GameObject("Level");
        float cs = m.CellSize;
        float t = WallThickness;
        float h = WallHeight;

        // Green floor (a little bigger than the maze)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(root.transform, false);
        ground.transform.localScale = new Vector3(m.Width + 2f, 0.4f, m.Depth + 2f);
        ground.transform.localPosition = new Vector3(m.Width * 0.5f, -0.2f, m.Depth * 0.5f);
        SetMaterial(ground, "Ground");

        // Walls
        GameObject walls = new GameObject("Walls");
        walls.transform.SetParent(root.transform, false);

        for (int x = 0; x < m.Cols; x++)
            for (int y = 0; y <= m.Rows; y++)
                if (m.HWall[x, y])
                    AddWall(walls.transform,
                            new Vector3((x + 0.5f) * cs, h * 0.5f, y * cs),
                            new Vector3(cs + t, h, t));

        for (int x = 0; x <= m.Cols; x++)
            for (int y = 0; y < m.Rows; y++)
                if (m.VWall[x, y])
                    AddWall(walls.transform,
                            new Vector3(x * cs, h * 0.5f, (y + 0.5f) * cs),
                            new Vector3(t, h, cs + t));

        // Start pad and goal pad + red flag
        AddPad(root.transform, m.CellCenter(0, 0, 0.02f));
        Vector3 goal = m.CellCenter(m.Cols - 1, m.Rows - 1, 0.02f);
        AddPad(root.transform, goal);
        AddFlag(root.transform, goal);

        return root;
    }

    public static PlayerController CreatePlayer(MazeData m, Transform parent, float speed)
    {
        GameObject p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        p.name = "Player";
        p.transform.SetParent(parent, false);
        p.transform.localScale = Vector3.one * 0.8f;
        p.transform.position = m.CellCenter(0, 0, 0.45f);
        SetMaterial(p, "Player");

        // Slippery so the ball slides along walls instead of sticking
        PhysicMaterial slide = new PhysicMaterial("Slide");
        slide.dynamicFriction = 0f;
        slide.staticFriction = 0f;
        slide.frictionCombine = PhysicMaterialCombine.Minimum;
        p.GetComponent<SphereCollider>().sharedMaterial = slide;

        PlayerController pc = p.AddComponent<PlayerController>();
        pc.speed = speed;
        return pc;
    }

    public static Enemy CreateEnemy(Transform parent)
    {
        GameObject e = GameObject.CreatePrimitive(PrimitiveType.Cube);
        e.name = "Enemy";
        e.transform.SetParent(parent, false);
        e.transform.localScale = Vector3.one * 0.8f;
        SetMaterial(e, "Enemy");
        Object.Destroy(e.GetComponent<Collider>());   // enemies don't push the ball, they just "catch" it
        return e.AddComponent<Enemy>();
    }

    static void AddWall(Transform parent, Vector3 position, Vector3 scale)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = "Wall";
        w.transform.SetParent(parent, false);
        w.transform.localPosition = position;
        w.transform.localScale = scale;
        SetMaterial(w, "Wall");
    }

    static void AddPad(Transform parent, Vector3 position)
    {
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = "Pad";
        pad.transform.SetParent(parent, false);
        pad.transform.localPosition = position;
        pad.transform.localScale = new Vector3(1.8f, 0.02f, 1.8f);
        SetMaterial(pad, "Pad");
        Object.Destroy(pad.GetComponent<Collider>());
    }

    static void AddFlag(Transform parent, Vector3 goalPosition)
    {
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "FlagPole";
        pole.transform.SetParent(parent, false);
        pole.transform.localPosition = new Vector3(goalPosition.x, 1f, goalPosition.z);
        pole.transform.localScale = new Vector3(0.08f, 1f, 0.08f);
        SetMaterial(pole, "Pole");
        Object.Destroy(pole.GetComponent<Collider>());

        GameObject flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
        flag.name = "Flag";
        flag.transform.SetParent(parent, false);
        flag.transform.localPosition = new Vector3(goalPosition.x + 0.45f, 1.65f, goalPosition.z);
        flag.transform.localScale = new Vector3(0.9f, 0.5f, 0.05f);
        SetMaterial(flag, "Flag");
        Object.Destroy(flag.GetComponent<Collider>());
    }

    static void SetMaterial(GameObject go, string materialName)
    {
        go.GetComponent<Renderer>().sharedMaterial = GameMaterials.Get(materialName);
    }
}
