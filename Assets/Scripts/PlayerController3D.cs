using UnityEngine;
using System.Collections;

public class PlayerController3D : MonoBehaviour
{
    [Header("Grid / Hop")]
    public float stepSize = 1f;
    public float hopDuration = 0.1f;
    public float yHopHeight = 0.4f;
    public float minZ = -2f;
    public float maxZ = 60f;

    [Header("Status")]
    public int lives = 3;

    bool isMoving = false;
    Rigidbody rb;
    Vector3 rideVelocity;
    public bool IsOnLog => rideVelocity != Vector3.zero;

    void Awake() => rb = GetComponent<Rigidbody>();

    void Update()
    {
        if (isMoving) return;

        Vector3 dir = Vector3.zero;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) dir = Vector3.forward;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) dir = Vector3.back;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) dir = Vector3.left;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) dir = Vector3.right;

        if (dir != Vector3.zero)
        {
            Vector3 target = transform.position + dir * stepSize;
            target.z = Mathf.Clamp(target.z, minZ, maxZ);
            StartCoroutine(HopTo(target));
        }
    }

    IEnumerator HopTo(Vector3 target)
    {
        isMoving = true;
        Vector3 start = transform.position;
        float t = 0f;
        while (t < hopDuration)
        {
            t += Time.deltaTime;
            float u = t / hopDuration;
            float height = 4f * yHopHeight * u * (1f - u);
            Vector3 pos = Vector3.Lerp(start, target, u);
            pos.y = 0.5f + height;
            rb.MovePosition(pos);
            yield return null;
        }
        rb.MovePosition(new Vector3(target.x, 0.5f, target.z));
        isMoving = false;
    }

    public void SetRideVelocity(Vector3 v) => rideVelocity = v;

    void FixedUpdate()
    {
        if (!isMoving && rideVelocity != Vector3.zero)
        {
            rb.MovePosition(rb.position + rideVelocity * Time.fixedDeltaTime);
        }
    }

    public void Die()
    {
        lives--;
        transform.position = new Vector3(0f, 0.5f, 0f);
        rideVelocity = Vector3.zero;
        if (lives <= 0)
        {
            Debug.Log("Game Over");
        }
    }
}
