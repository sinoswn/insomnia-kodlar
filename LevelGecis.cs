// === SAHNE GEÇİŞİ (PORTAL) ===

using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGecis : MonoBehaviour
{
    public int nextSceneIndex;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }
}