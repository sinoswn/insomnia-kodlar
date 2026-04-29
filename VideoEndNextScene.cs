// === VİDEO BİTİNCE SAHNE GEÇİŞİ ===

using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoEndNextScene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public int nextSceneIndex;

    void Start()
    {
        videoPlayer.loopPointReached += EndVideo;
    }

    void EndVideo(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneIndex);
    }
}
