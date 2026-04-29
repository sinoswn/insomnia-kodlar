// === HİKAYE SEÇİM SİSTEMİ (KATIL / REDDET) ===

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneRouteManager : MonoBehaviour
{
    public static SceneRouteManager instance;

    public string[] joinScenes;
    public string[] rejectScenes;

    private string[] currentRoute;
    private int index = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void ChooseJoin()
    {
        currentRoute = joinScenes;
        index = 0;
        LoadScene();
    }

    public void ChooseReject()
    {
        currentRoute = rejectScenes;
        index = 0;
        LoadScene();
    }

    public void NextScene()
    {
        index++;
        if (index < currentRoute.Length)
            LoadScene();
    }

    void LoadScene()
    {
        SceneManager.LoadScene(currentRoute[index]);
    }
}