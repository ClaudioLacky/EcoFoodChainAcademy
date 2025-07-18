using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPlayerController : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainCanvas;
    public GameObject panelLoading;
    public GameObject panelVideoPlayer; // per video 2D
    public AudioSource audioSource;

    [Header("Video 2D")]
    public VideoPlayer videoPlayer2D;
    public string videoURL2D;

    [Header("Video 360")]
    public VideoPlayer videoPlayer360;
    public string videoURL360;
    public GameObject videoSphere360;

    void Start()
    {
        panelLoading.SetActive(false);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);

        videoPlayer2D.prepareCompleted += OnPrepared2D;
        videoPlayer2D.errorReceived += OnError;

        videoPlayer360.prepareCompleted += OnPrepared360;
        videoPlayer360.errorReceived += OnError;
    }

    public void PlayVideo2D()
    {
        panelLoading.SetActive(true);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);

        videoPlayer2D.source = VideoSource.Url;
        videoPlayer2D.url = videoURL2D;
        videoPlayer2D.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer2D.SetTargetAudioSource(0, audioSource);
        videoPlayer2D.Prepare();
    }

    public void PlayVideo360()
    {
        mainCanvas.SetActive(false);
        panelLoading.SetActive(true);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);

        videoPlayer360.source = VideoSource.Url;
        videoPlayer360.url = videoURL360;
        videoPlayer360.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer360.SetTargetAudioSource(0, audioSource);
        videoPlayer360.Prepare();
    }

    void OnPrepared2D(VideoPlayer vp)
    {
        panelLoading.SetActive(false);
        panelVideoPlayer.SetActive(true);
        videoPlayer2D.Play();
        audioSource.Play();
    }

    void OnPrepared360(VideoPlayer vp)
    {
        panelLoading.SetActive(false);
        videoSphere360.SetActive(true);
        videoPlayer360.Play();
        audioSource.Play();
    }

    void OnError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore nel video: " + message);
        panelLoading.SetActive(false);
    }
}
