using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoLauncher : MonoBehaviour
{
    [Header("Video Settings")]
    public string videoURL; // Assegnabile da Inspector

    [Header("References")]
    public GameObject videoPanel; // Pannello da attivare
    public RawImage rawImage;     // Output del video
    public VideoPlayer videoPlayer; // Il player

    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.errorReceived += OnVideoError;
        }
    }

    public void PlayVideo()
    {
        videoPanel.SetActive(true);
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = videoURL;

        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnPrepared;
    }

    void OnPrepared(VideoPlayer vp)
    {
        rawImage.texture = vp.texture;
        vp.Play();
    }

    public void StopVideo()
    {
        videoPlayer.Stop();
        videoPanel.SetActive(false);
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Video error: " + message);
    }
}
