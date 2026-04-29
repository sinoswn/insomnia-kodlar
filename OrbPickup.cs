// === KÜRE TOPLAMA SİSTEMİ ===

using UnityEngine;

public class OrbPickup : MonoBehaviour
{
    public static bool hasOrb = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            hasOrb = true;
            gameObject.SetActive(false);
        }
    }
}
