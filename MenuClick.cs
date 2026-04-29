// === MENÜDE GÖRSELE TIKLAMA ===

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuClick : MonoBehaviour
{
    public int sceneIndex;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 pos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D hit = Physics2D.OverlapPoint(pos);

            if (hit != null && hit.gameObject == gameObject)
            {
                SceneManager.LoadScene(sceneIndex);
            }
        }
    }
}