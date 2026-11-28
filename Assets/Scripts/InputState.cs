using UnityEngine;

public enum MoveDirection { Front, Back, Left, Right }

/// <summary>
/// One place that knows what the player wants to do.
/// Keyboard (WASD / arrows) and the on-screen buttons both end up here.
/// </summary>
public static class InputState
{
    static bool front, back, left, right;

    public static void Set(MoveDirection dir, bool pressed)
    {
        switch (dir)
        {
            case MoveDirection.Front: front = pressed; break;
            case MoveDirection.Back: back = pressed; break;
            case MoveDirection.Left: left = pressed; break;
            case MoveDirection.Right: right = pressed; break;
        }
    }

    public static void Clear()
    {
        front = false;
        back = false;
        left = false;
        right = false;
    }

    /// <summary>x = left/right, y = back/front, each from -1 to 1.</summary>
    public static Vector2 Read()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        if (left) x -= 1f;
        if (right) x += 1f;
        if (front) y += 1f;
        if (back) y -= 1f;

        Vector2 v = new Vector2(Mathf.Clamp(x, -1f, 1f), Mathf.Clamp(y, -1f, 1f));
        if (v.sqrMagnitude > 1f) v.Normalize();
        return v;
    }
}
