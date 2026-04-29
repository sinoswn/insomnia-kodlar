// === TEKRAR OYNA ===

using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public int firstScene;

    public void Restart()
    {
        SceneManager.LoadScene(firstScene);
    }
}