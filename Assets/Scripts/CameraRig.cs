using UnityEngine;

/// <summary>
/// Puts the camera above the maze so the WHOLE maze is visible, in portrait or landscape.
/// Re-fits automatically when the phone is rotated.
/// </summary>
public class CameraRig : MonoBehaviour
{
    public float pitch = 68f;   // 90 = straight down, lower = more 3D angle

    Camera cam;
    Vector3 center;
    float mazeW, mazeD;
    int lastW, lastH;
    bool ready;

    void Awake() { cam = GetComponent<Camera>(); }

    public void Setup(Vector3 mazeCenter, float width, float depth)
    {
        if (cam == null) cam = GetComponent<Camera>();
        center = mazeCenter;
        mazeW = width + 2f;
        mazeD = depth + 2f;
        ready = true;
        Fit();
    }

    void LateUpdate()
    {
        if (ready && (Screen.width != lastW || Screen.height != lastH)) Fit();
    }

    void Fit()
    {
        lastW = Screen.width;
        lastH = Screen.height;

        float aspect = (float)Screen.width / (float)Screen.height;
        float vFov = cam.fieldOfView * Mathf.Deg2Rad;
        float hFov = 2f * Mathf.Atan(Mathf.Tan(vFov * 0.5f) * aspect);
        float halfW = mazeW * 0.5f;
        float halfD = mazeD * 0.5f;
        float p = pitch * Mathf.Deg2Rad;

        float distH = halfW / Mathf.Tan(hFov * 0.5f) + halfD * Mathf.Cos(p);
        float distV = (halfD * Mathf.Sin(p) + 1.6f * Mathf.Cos(p)) / Mathf.Tan(vFov * 0.5f) + halfD * Mathf.Cos(p);
        float dist = Mathf.Max(distH, distV) * 1.08f;

        // Slide the maze away from the on-screen buttons.
        Vector3 target = center;
        if (aspect < 1f)
        {
            float spare = dist * Mathf.Tan(vFov * 0.5f) - (halfD * Mathf.Sin(p) + 1.6f * Mathf.Cos(p));
            target.z -= Mathf.Max(0f, spare * 0.45f / Mathf.Sin(p));   // phone upright: maze moves up
        }
        else
        {
            float spare = dist * Mathf.Tan(hFov * 0.5f) - halfW;
            target.x += Mathf.Max(0f, spare * 0.4f);                   // phone sideways: maze moves left
        }

        Quaternion rot = Quaternion.Euler(pitch, 0f, 0f);
        transform.rotation = rot;
        transform.position = target - rot * Vector3.forward * dist;
    }
}
