using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VIdeoChecker : MonoBehaviour
{
    public string SceneToLoad;
    
    void Start()
    {
        VideoPlayer vp = GetComponent<VideoPlayer>();

        vp.loopPointReached += VideoFinished;
    }

    void VideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(SceneToLoad);
    }
}