using UnityEngine;

/// <summary>
/// Moves the blue ball. Walls stop it because of physics colliders.
/// Front = +Z (up the screen), Right = +X.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public bool canMove = false;

    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void FixedUpdate()
    {
        Vector2 input = canMove ? InputState.Read() : Vector2.zero;
        Vector3 v = new Vector3(input.x * speed, body.velocity.y, input.y * speed);
        body.velocity = v;
    }

    public void Respawn(Vector3 position)
    {
        body.velocity = Vector3.zero;
        body.position = position;
        transform.position = position;
    }
}
