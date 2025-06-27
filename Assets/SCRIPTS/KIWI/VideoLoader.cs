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

    [Header("Loading Text")]
    public TMPro.TMP_Text loadingText;

    public delegate void VideoPreparedHandler(VideoPlayer vp);
    public event VideoPreparedHandler OnVideoPreparedEvent;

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
    }

    private void OnPrepared(VideoPlayer vp)
    {
        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        if (rawImage != null)
            rawImage.texture = vp.texture;

        OnVideoPreparedEvent?.Invoke(vp);
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
    }
}