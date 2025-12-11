using UnityEngine;

public class WolfChaseBootstrap : MonoBehaviour
{
    public Transform frogSpawn;   // assign FrogSpawn from the scene

    void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && frogSpawn != null)
        {
            // Reposition player at spawn (CharacterController-safe)
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.SetPositionAndRotation(frogSpawn.position, frogSpawn.rotation);
            if (cc != null) cc.enabled = true;

            // If using Rigidbody instead of CharacterController:
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                player.transform.position = frogSpawn.position;
                player.transform.rotation = frogSpawn.rotation;
            }
        }

        var wolf = FindFirstObjectByType<WolfAI>();
        if (wolf != null && player != null)
        {
            wolf.target = player.transform;
        }
    }
}
