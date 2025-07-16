using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPlayerController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject panelLoading;
    public GameObject panelVideoPlayer;
    public string videoURL = "https://ECOFOODCHAIN.b-cdn.net/RaccoltaAsparago/RaccoltaAsparago2D.mp4"; // Cambialo col tuo link
    public AudioSource audioSource;

    void Start()
    {
        panelLoading.SetActive(false);
        panelVideoPlayer.SetActive(false);

        // Colleghiamo eventi
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.prepareCompleted += OnVideoPrepared;
    }

    public void PlayVideo2D()
    {
        panelLoading.SetActive(true);          // Mostra loading
        panelVideoPlayer.SetActive(false);     // Nasconde il player video

        videoPlayer.source = VideoSource.Url;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, audioSource);
        videoPlayer.url = videoURL;

        videoPlayer.Prepare(); // Carica il video (asincrono)
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        panelLoading.SetActive(false);         // Nasconde loading
        panelVideoPlayer.SetActive(true);      // Mostra video
        videoPlayer.Play();                    // Avvia riproduzione
        audioSource.Play();                    // Avvia audio
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
        panelLoading.SetActive(false);
    }
}

