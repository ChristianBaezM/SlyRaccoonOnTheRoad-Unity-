using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverOnCatch : MonoBehaviour
{
    [Tooltip("Optional: Assign a Canvas to enable on catch")]
    public Canvas gameOverCanvas;
    public float reloadDelay = 1.2f;

    public void HandleCaught()
    {
        if (gameOverCanvas) gameOverCanvas.enabled = true;
        Invoke(nameof(Reload), reloadDelay);
    }

    private void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
