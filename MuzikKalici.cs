// === MÜZİK SAHNELER ARASI KALICI ===

using UnityEngine;

public class MuzikKalici : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}