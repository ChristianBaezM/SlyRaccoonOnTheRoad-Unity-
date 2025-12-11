using UnityEngine;

public class LoopMover : MonoBehaviour
{
    public enum AxisMode { WorldX, WorldZ, Custom }
    public AxisMode axis = AxisMode.WorldX;
    public Vector3 customDirection = Vector3.right;     // used if Axis=Custom
    public float speed = 5f;

    [Header("Bounds (world X)")]
    public float minX = -20f;
    public float maxX = 20f;
    public float buffer = 1f;                           // wrap just off-screen

    [Header("Start")]
    public bool startAtMinEdge = true;                  // if moving Right, spawn near minX; if Left, near maxX
    public float startJitter = 0f;                      // randomize start offset a bit

    Vector3 dir, lastPos;

    void Awake() { dir = GetDirection(); }
    void OnValidate() { dir = GetDirection(); }

    Vector3 GetDirection()
    {
        switch (axis)
        {
            case AxisMode.WorldX:
                // Respect customDirection.x if set; otherwise default to +X
                float x = Mathf.Abs(customDirection.x) > 0.0001f ? Mathf.Sign(customDirection.x) : 1f;
                return new Vector3(x, 0f, 0f);

            case AxisMode.WorldZ:
                return Vector3.forward;

            default: // Custom
                return customDirection.sqrMagnitude > 0.0001f ? customDirection.normalized : Vector3.right;
        }
    }

    void Start()
    {
        // Nice auto placement when using WorldX
        if (axis == AxisMode.WorldX && startAtMinEdge)
        {
            float side = Mathf.Sign(Vector3.Dot(dir, Vector3.right));
            if (side > 0f) // moving right
                transform.position = new Vector3(minX - buffer - Random.value * startJitter, transform.position.y, transform.position.z);
            else           // moving left
                transform.position = new Vector3(maxX + buffer + Random.value * startJitter, transform.position.y, transform.position.z);
        }
        lastPos = transform.position;
    }

    void Update()
    {
        transform.position += dir * speed * Time.deltaTime;

        if (axis == AxisMode.WorldX)
        {
            if (dir.x > 0f && transform.position.x > maxX + buffer)
                transform.position = new Vector3(minX - buffer, transform.position.y, transform.position.z);
            else if (dir.x < 0f && transform.position.x < minX - buffer)
                transform.position = new Vector3(maxX + buffer, transform.position.y, transform.position.z);
        }

        lastPos = transform.position;
    }
}
