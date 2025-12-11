using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LogCarrier : MonoBehaviour
{
    public enum CarryMode { Parent, Additive }
    public CarryMode mode = CarryMode.Additive;

    LoopMover mover;

    void Awake()
    {
        mover = GetComponent<LoopMover>();
        var c = GetComponent<Collider>();
        if (c) c.isTrigger = true; // overlap only
    }

    Vector3 CurrentVelocity()
    {
        if (mover == null) return Vector3.zero;

        Vector3 dir;
        switch (mover.axis)
        {
            case LoopMover.AxisMode.WorldX:
                float x = Mathf.Abs(mover.customDirection.x) > 0.0001f ? Mathf.Sign(mover.customDirection.x) : 1f;
                dir = new Vector3(x, 0f, 0f);
                break;
            case LoopMover.AxisMode.WorldZ:
                dir = Vector3.forward;
                break;
            default:
                dir = mover.customDirection.sqrMagnitude > 0.0001f ? mover.customDirection.normalized : Vector3.right;
                break;
        }
        return dir * mover.speed;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Debug.Log("OnTriggerStay with " + other.name);

        if (mode == CarryMode.Parent)
        {
            if (other.transform.parent != transform)
                other.transform.SetParent(transform, true);
            return;
        }

        // Preferred: tell the player to ride with our velocity
        var pc = other.GetComponent<PC_Script>();
        if (pc != null)
        {
            pc.SetRideVelocity(CurrentVelocity());
            return;
        }

        // Fallbacks
        Vector3 delta = CurrentVelocity() * Time.fixedDeltaTime;

        var cc = other.GetComponent<CharacterController>();
        if (cc != null) { cc.Move(delta); return; }

        var rb = other.attachedRigidbody;
        if (rb != null) { rb.MovePosition(rb.position + delta); return; }

        other.transform.position += delta;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (mode == CarryMode.Parent && other.transform.parent == transform)
            other.transform.SetParent(null, true);

        var pc = other.GetComponent<PC_Script>();
        if (pc != null) pc.SetRideVelocity(Vector3.zero);
    }
}
