using UnityEngine;
using TMPro;

public class MissionMessage : MonoBehaviour
{
    [SerializeField] private TMP_Text MissionText;
    [SerializeField] private float showDuration = 5f;

    void Start()
    {
        if (MissionText == null)
            MissionText = GetComponent<TMP_Text>();

        if (MissionText != null)
            StartCoroutine(HideAfterDelay());
    }

    System.Collections.IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showDuration);
        MissionText.gameObject.SetActive(false);
    }
}
