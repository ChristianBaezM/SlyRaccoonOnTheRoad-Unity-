using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class CarHazard : MonoBehaviour
{
    public UnityEvent OnHitPlayer;        // hook UI or SFX if you want
    public bool reloadSceneOnHit = true;  // turn off if you handle game-over elsewhere

    void OnTriggerEnter(Collider other) { TryHit(other.gameObject); }
    void OnCollisionEnter(Collision col) { TryHit(col.collider.gameObject); }

    void TryHit(GameObject go)
    {
        if (!go.CompareTag("Player")) return;
        OnHitPlayer?.Invoke();
        if (reloadSceneOnHit)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
