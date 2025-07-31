using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class Video360Player : MonoBehaviour
{
    public string videoURL;
    public VideoController videoController;

    [Header("Subtitles")]
    public TextAsset subtitlesItaliano;
    public TextAsset subtitlesEnglish;

    [Header("Audio TTS")]
    public AudioClip ttsItalianoClip;
    public AudioClip ttsEnglishClip;

    [Header("UI Loading")]
    public TMP_Text loadingText;

    [Header("Rotazione Camera")]
    public float rotationSpeed = 100f;
    public float minXRotation = -60f;
    public float maxXRotation = 60f;

    private float currentXRotation = 0f;

    void Start()
    {
        if (videoController == null)
            Debug.LogError("VideoController non assegnato!");

        if (GetComponent<Button>() != null)
            GetComponent<Button>().onClick.AddListener(Play360Video);

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        if (videoController != null && videoController.videoPlayer != null)
        {
            videoController.videoPlayer.prepareCompleted += OnVideoPrepared;
        }
    }

    void Update()
    {
        if (videoController == null || !videoController.videoSphere.activeSelf)
            return;

        HandleInput();

        if (Input.GetKeyDown(KeyCode.Escape))
            videoController.StopAndHideVideo();
    }

    public void Play360Video()
    {
        if (videoController == null || string.IsNullOrEmpty(videoURL))
            return;

        StartCoroutine(Play360VideoRoutine());
    }

    private IEnumerator Play360VideoRoutine()
    {
        videoController.is360Video = true;

        if (loadingText != null)
            loadingText.gameObject.SetActive(true);

        // Imposta URL e prepara
        videoController.videoPlayer.source = VideoSource.Url;
        videoController.videoPlayer.url = videoURL;
        videoController.videoPlayer.Prepare();

        // Aspetta che sia pronto
        while (!videoController.videoPlayer.isPrepared)
            yield return null;

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        // Ora esegue PlayVideo con tutti i dati corretti
        videoController.PlayVideo(videoURL, subtitlesItaliano, subtitlesEnglish, ttsItalianoClip, ttsEnglishClip);

        currentXRotation = videoController.camera360.transform.localEulerAngles.x;
        if (currentXRotation > 180f) currentXRotation -= 360f;
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        if (loadingText != null)
            loadingText.gameObject.SetActive(false);
    }

    void HandleInput()
    {
        float xDelta = 0f;
        float yDelta = 0f;

        if (Input.GetKey(KeyCode.W)) xDelta -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) xDelta += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.A)) yDelta += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D)) yDelta -= rotationSpeed * Time.deltaTime;

        if (xDelta != 0f || yDelta != 0f)
        {
            currentXRotation += xDelta;
            currentXRotation = Mathf.Clamp(currentXRotation, minXRotation, maxXRotation);

            Vector3 euler = videoController.camera360.transform.localEulerAngles;
            videoController.camera360.transform.localEulerAngles = new Vector3(currentXRotation, euler.y + yDelta, 0f);
        }
    }
}