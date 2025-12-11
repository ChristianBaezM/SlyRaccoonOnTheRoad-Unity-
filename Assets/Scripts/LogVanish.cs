using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class LogVanish : MonoBehaviour
{
    public float disappearDelay = 2f;
    public bool disableInsteadOfDestroy = true;

    bool despawnStarted = false;

    void Awake()
    {
        // This collider should be a trigger used only to detect the player.
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (despawnStarted) return;

        despawnStarted = true;
        StartCoroutine(DespawnAfterDelay());
    }

    IEnumerator DespawnAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);

        if (disableInsteadOfDestroy)
            gameObject.SetActive(false);
        else
            Destroy(gameObject);
    }
}
