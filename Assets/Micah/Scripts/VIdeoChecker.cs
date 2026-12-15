using UnityEngine;
using UnityEngine.Video;

public class VIdeoChecker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VideoPlayer vp = GetComponent<VideoPlayer>();

        vp.loopPointReached += VideoFinished;
    }

    void VideoFinished(VideoPlayer vp)
    {
        Debug.Log("The video is done!");
    }
}