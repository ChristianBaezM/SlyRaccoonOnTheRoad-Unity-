using UnityEngine;
using UnityEngine.SceneManagement;

public class WolfChasePortal : MonoBehaviour
{
    public string sceneName = "WolfChase";
    public bool additive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (additive)
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        else
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}
