using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class StreamingVideoPlayer : MonoBehaviour
{
    [Header("Video URL")]
    public string videoURL; // Collegabile da più pulsanti

    [Header("UI Elements")]
    public GameObject videoPanel;      // Pannello video da mostrare
    public RawImage rawImage;          // Dove viene mostrato il video
    public VideoPlayer videoPlayer;    // Componente VideoPlayer

    private bool isPlaying = false;

    void Start()
    {
        // Disabilita pannello all'avvio
        if (videoPanel != null)
            videoPanel.SetActive(false);

        // Associa gestione errori
        if (videoPlayer != null)
            videoPlayer.errorReceived += OnVideoError;
    }

    public void PlayVideoFromButton()
    {
        StartCoroutine(PlayVideoRoutine());
    }

    private IEnumerator PlayVideoRoutine()
    {
        videoPanel.SetActive(true);         // Mostra pannello
        yield return null;                  // Aspetta un frame

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = videoURL;
        videoPlayer.Prepare();

        // Quando il video è pronto → lo mostra
        videoPlayer.prepareCompleted += OnPrepared;
    }

    private void OnPrepared(VideoPlayer vp)
    {
        rawImage.texture = vp.texture;
        vp.Play();
        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying)
            return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!videoPlayer.isPlaying)
            {
                videoPlayer.Play();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopAndHideVideo();
        }
    }

    public void StopAndHideVideo()
    {
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }

        isPlaying = false;
        videoPanel.SetActive(false);
        rawImage.texture = null; // Rimuove il frame residuo
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
    }
}
