using UnityEngine;
using TMPro;

public class Winning : MonoBehaviour
{
    [SerializeField] private GameObject WinText;
    [SerializeField] private GameObject Apples2Win;
    [SerializeField] private FruitCollect fruitCollect;
    [SerializeField] private int applesRequired = 10;

    bool isShowingWarning = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (fruitCollect == null) return;

        if (fruitCollect.Count < applesRequired)
        {
            if (!isShowingWarning && Apples2Win != null)
                StartCoroutine(ShowNeedMoreApples());
            return;
        }

        if (WinText != null)
        {
            WinText.SetActive(true);
        }

        Time.timeScale = 0f;

        System.Collections.IEnumerator ShowNeedMoreApples()
        {
            isShowingWarning = true;
            Apples2Win.SetActive(true);
            yield return new WaitForSeconds(2f);
            Apples2Win.SetActive(false);
            isShowingWarning = false;
        }
    }
}
