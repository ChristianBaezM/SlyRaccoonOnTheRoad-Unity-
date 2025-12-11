using System;
using UnityEngine;

public enum CollectibleType
{
    Apple,
    Banana
}

public class ItemPickup : MonoBehaviour
{

    public static event Action<CollectibleType> OnCollected;
    [SerializeField] private CollectibleType type;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Debug.Log($"OnTriggerEnter triggered by {other.gameObject.name}, tag: {other.gameObject.tag}, type: {type}");
            OnCollected?.Invoke(type);
            print("Enter");
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            print("Stay");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            print("Exit");
        }
    }

}
