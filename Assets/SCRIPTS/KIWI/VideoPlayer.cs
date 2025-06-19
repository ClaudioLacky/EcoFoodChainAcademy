using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class StreamingVideoPlayer : MonoBehaviour
{
    [Header("Video Settings")]
    public string videoURL;
    public GameObject videoPanel;
    public RawImage rawImage;
    public VideoPlayer videoPlayer;
    public Slider progressBar;

    [Header("UI Controls")]
    public Button pauseResumeButton;
    public Button closeButton;
    public Button toggleSubsButton;
    public Button switchLanguageButton;
    public Button forwardButton;
    public Button rewindButton;

    [Header("Subtitle Settings")]
    public TMP_Text subtitleText;
    public TextAsset subtitlesItaliano;
    public TextAsset subtitlesEnglish;
    public AudioSource subtitleAudio;

    private Dictionary<double, string> currentSubtitles;
    private Dictionary<double, string> italianSubtitles;
    private Dictionary<double, string> englishSubtitles;
    private bool subtitlesEnabled = true;
    private bool isItalian = true;

    private Coroutine subtitleCoroutine;
    private Coroutine progressCoroutine;

    void Start()
    {
        videoPanel.SetActive(false);

        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.prepareCompleted += OnPrepared;

        pauseResumeButton.onClick.AddListener(TogglePlayPause);
        closeButton.onClick.AddListener(StopAndHideVideo);
        toggleSubsButton.onClick.AddListener(ToggleSubtitles);
        switchLanguageButton.onClick.AddListener(SwitchLanguage);
        forwardButton.onClick.AddListener(() => SkipTime(10));
        rewindButton.onClick.AddListener(() => SkipTime(-10));

        italianSubtitles = LoadSubtitles(subtitlesItaliano);
        englishSubtitles = LoadSubtitles(subtitlesEnglish);
        currentSubtitles = italianSubtitles;
    }

    public void PlayVideo()
    {
        StartCoroutine(PlayVideoRoutine());
    }

    private IEnumerator PlayVideoRoutine()
    {
        videoPanel.SetActive(true);
        yield return null;

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = videoURL;
        videoPlayer.Prepare();
    }

    private void OnPrepared(VideoPlayer vp)
    {
        rawImage.texture = vp.texture;
        vp.Play();

        // Avvia coroutine
        if (progressCoroutine != null) StopCoroutine(progressCoroutine);
        progressCoroutine = StartCoroutine(UpdateProgressBar());

        if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
        subtitleCoroutine = StartCoroutine(SubtitleCoroutine());

        UpdatePauseResumeButtonText();
    }

    public void TogglePlayPause()
    {
        if (!videoPlayer.isPrepared)
            return;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
        else
        {
            videoPlayer.Play();
        }
        UpdatePauseResumeButtonText();
    }

    public void StopAndHideVideo()
    {
        videoPlayer.Stop();

        videoPanel.SetActive(false);
        rawImage.texture = null;
        subtitleText.text = "";

        if (progressCoroutine != null) StopCoroutine(progressCoroutine);
        if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);

        UpdatePauseResumeButtonText();
    }

    void Update()
    {
        if (!videoPanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Space)) TogglePlayPause();
        if (Input.GetKeyDown(KeyCode.Escape)) StopAndHideVideo();
        if (Input.GetKeyDown(KeyCode.S)) ToggleSubtitles();
        if (Input.GetKeyDown(KeyCode.L)) SwitchLanguage();
        if (Input.GetKeyDown(KeyCode.RightArrow)) SkipTime(10);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) SkipTime(-10);
    }

    void SkipTime(float seconds)
    {
        if (!videoPlayer.isPrepared)
            return;

        double newTime = Mathf.Clamp((float)videoPlayer.time + seconds, 0f, (float)videoPlayer.length);
        videoPlayer.time = newTime;
    }

    void ToggleSubtitles()
    {
        subtitlesEnabled = !subtitlesEnabled;
        subtitleText.enabled = subtitlesEnabled;
    }

    void SwitchLanguage()
    {
        isItalian = !isItalian;
        currentSubtitles = isItalian ? italianSubtitles : englishSubtitles;
    }

    IEnumerator SubtitleCoroutine()
    {
        while (videoPanel.activeSelf)
        {
            if (subtitlesEnabled && videoPlayer.isPlaying)
            {
                double currentTime = videoPlayer.time;

                string subtitleToShow = "";
                foreach (var key in currentSubtitles.Keys)
                {
                    if (key <= currentTime)
                        subtitleToShow = currentSubtitles[key];
                    else
                        break;
                }

                subtitleText.text = subtitleToShow;

                if (subtitleAudio != null && !string.IsNullOrEmpty(subtitleToShow))
                {
                    Speak(subtitleToShow);
                }
            }
            else
            {
                subtitleText.text = "";
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    void Speak(string text)
    {
        Debug.Log("Speak: " + text);
        // Implementa TTS se vuoi
    }

    Dictionary<double, string> LoadSubtitles(TextAsset file)
    {
        var dict = new Dictionary<double, string>();
        var lines = file.text.Split('\n');
        foreach (string line in lines)
        {
            var parts = line.Split('|');
            if (parts.Length == 2 && double.TryParse(parts[0], out double time))
            {
                dict[time] = parts[1].Trim();
            }
        }
        return dict;
    }

    IEnumerator UpdateProgressBar()
    {
        while (videoPanel.activeSelf)
        {
            if (videoPlayer.isPrepared && videoPlayer.length > 0)
            {
                progressBar.value = (float)(videoPlayer.time / videoPlayer.length);
            }
            yield return null;
        }
        progressBar.value = 0f;
    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
    }

    void UpdatePauseResumeButtonText()
    {
        if (pauseResumeButton == null) return;

        var buttonText = pauseResumeButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = videoPlayer.isPlaying ? "| |" : ">";
        }
    }
}
