using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class WaterHazard : MonoBehaviour
{
    [Header("What happens when the player drowns")]
    public UnityEvent OnHitPlayer;        // hook up sounds / UI if you want
    public bool reloadSceneOnHit = true;  // same idea as CarHazard

    bool hasDrowned = false;              // avoid multiple triggers in one frame

    void Reset()
    {
        // Make sure the water is a trigger volume
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerStay(Collider other)
    {
        if (hasDrowned) return;
        if (!other.CompareTag("Player")) return;

        // If the player is on a log, they are safe
        if (IsPlayerSafeOnLog(other))
            return;

        // Otherwise, they are in the river with no log = drown
        hasDrowned = true;
        OnHitPlayer?.Invoke();

        if (reloadSceneOnHit)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    bool IsPlayerSafeOnLog(Collider playerCol)
    {
        // 1) Check "parent" style logs (CarryMode.Parent)
        //    -> player becomes a child of the log
        Transform t = playerCol.transform;
        while (t != null)
        {
            if (t.GetComponent<LogCarrier>() != null)
                return true; // standing on / parented to a log
            t = t.parent;
        }

        // 2) Check "additive" style logs (CarryMode.Additive)
        //    -> LogCarrier calls PlayerController3D.SetRideVelocity()
        var pc = playerCol.GetComponent<PC_Script>();
        if (pc != null && pc.IsOnLog)
            return true;

        // No log detected
        return false;
    }
}
