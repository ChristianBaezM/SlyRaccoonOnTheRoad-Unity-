using UnityEngine;

public class FruitCollect : MonoBehaviour
{

    TMPro.TMP_Text text;
    int count;

    public int Count => count;

    [SerializeField] private PC_Script playerController;
    [SerializeField] private float speedBoostAmount = 2f;
    [SerializeField] private float speedBoostDuration = 3f;

    AudioManager audioManager;

    void Awake()
    {
        text = GetComponent<TMPro.TMP_Text>();
        if (text == null) Debug.LogError("FruitCollect: TMP_Text component not found");
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        if (audioManager == null) Debug.LogError("FruitCollect: AudioManager not found in scene");
    }

    void OnEnable() => ItemPickup.OnCollected += OnCollectibleCollected;
    void OnDisable() => ItemPickup.OnCollected -= OnCollectibleCollected;

    void OnCollectibleCollected(CollectibleType type)
    {
        switch(type)
        {
            case CollectibleType.Apple:
                audioManager.PlaySFX(audioManager.fruitCollect);
                text.text = "Fruits: " + (++count).ToString();
                Debug.Log("Updating fruit count UI: " + count);
                Debug.Log("Apple Collected");  
                break;
            case CollectibleType.Banana:
                audioManager.PlaySFX(audioManager.powerCollect);
                Debug.Log("Banana Collected");
                playerController.ActivateSpeedBoost(speedBoostAmount, speedBoostDuration);
                break;
        }
    }
}
