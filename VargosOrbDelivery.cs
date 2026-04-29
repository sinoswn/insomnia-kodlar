// === KÜREYİ VARGOS'A VERME ===

using UnityEngine;
using UnityEngine.SceneManagement;

public class VargosOrbDelivery : MonoBehaviour
{
    public int nextSceneIndex;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && OrbPickup.hasOrb)
        {
            OrbPickup.hasOrb = false;
            SceneManager.LoadScene(nextSceneIndex);
        }
    }
}