using UnityEngine;

public class LaneSpawner : MonoBehaviour
{
    public enum Direction { Right, Left }
    public Direction direction = Direction.Right;

    [Header("Prefabs (with LoopMover attached)")]
    public GameObject[] prefabs;

    [Header("Wrap bounds (world X)")]
    public float minX = -20f, maxX = 20f;

    [Header("Spawn layout")]
    public int initialCount = 3;
    public float spacing = 8f;
    public float randomJitter = 2f;
    public float speed = 5f;

    void Start()
    {
        if (prefabs == null || prefabs.Length == 0) return;

        float dirSign = (direction == Direction.Right) ? 1f : -1f;
        float startX = (direction == Direction.Right) ? (minX - 2f) : (maxX + 2f);

        for (int i = 0; i < initialCount; i++)
        {
            var prefab = prefabs[Random.Range(0, prefabs.Length)];
            float offset = i * spacing + Random.Range(-randomJitter, randomJitter);
            Vector3 pos = new Vector3(startX - dirSign * offset, transform.position.y, transform.position.z);
            var go = Instantiate(prefab, pos, Quaternion.identity, transform);

            var mover = go.GetComponent<LoopMover>();
            if (mover != null)
            {
                mover.axis = LoopMover.AxisMode.WorldX;
                mover.customDirection = (direction == Direction.Right) ? Vector3.right : Vector3.left;
                mover.speed = speed;
                mover.minX = minX; mover.maxX = maxX;
                mover.startAtMinEdge = false; // we already placed them
            }
        }
    }
}
