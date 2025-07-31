using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class VideoLoader : MonoBehaviour
{
    [Header("Video Settings")]
    public string videoURL;
    public GameObject videoPanel;
    public RawImage rawImage;
    public VideoPlayer videoPlayer;
    public VideoController videoController;

    [Header("Subtitles")]
    public TextAsset subtitlesItaliano;
    public TextAsset subtitlesEnglish;

    [Header("Audio TTS")]
    public AudioClip ttsItalianoClip;
    public AudioClip ttsEnglishClip;

    [Header("Loading Text")]
    public TMPro.TMP_Text loadingText;

    void Start()
    {
        videoPanel.SetActive(false);

        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.prepareCompleted += OnPrepared;
    }

    public void PlayVideo()
    {
        StartCoroutine(PlayVideoRoutine());
    }

    private IEnumerator PlayVideoRoutine()
    {
        videoPanel.SetActive(true);

        if (loadingText != null)
        {
            loadingText.text = "CARICAMENTO IN CORSO...";
            loadingText.gameObject.SetActive(true);
        }

        yield return null;

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = videoURL;
        videoPlayer.Prepare();

        // Attende che il video sia pronto
        while (!videoPlayer.isPrepared)
            yield return null;

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        if (rawImage != null)
            rawImage.texture = videoPlayer.texture;

        // Passa tutto al controller
        if (videoController != null)
        {
            videoController.is360Video = false;
            videoController.PlayVideo(videoURL, subtitlesItaliano, subtitlesEnglish, ttsItalianoClip, ttsEnglishClip);
        }
    }

    private void OnPrepared(VideoPlayer vp)
    {
        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        if (rawImage != null)
            rawImage.texture = vp.texture;
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
        if (loadingText != null)
            loadingText.text = "ERRORE DI CARICAMENTO";
    }
}