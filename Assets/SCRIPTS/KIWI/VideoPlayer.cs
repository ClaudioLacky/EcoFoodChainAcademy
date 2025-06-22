using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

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

    [Header("Audio TTS")]
    public AudioSource ttsAudioSource;
    public AudioClip ttsItalianoClip;
    public AudioClip ttsEnglishClip;

    [Header("Loading Text")]
    public TMP_Text loadingText;

    private List<KeyValuePair<double, string>> italianSubtitlesList;
    private List<KeyValuePair<double, string>> englishSubtitlesList;
    private List<KeyValuePair<double, string>> currentSubtitlesList;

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

        italianSubtitlesList = LoadSubtitles(subtitlesItaliano);
        englishSubtitlesList = LoadSubtitles(subtitlesEnglish);

        currentSubtitlesList = italianSubtitlesList;

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);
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
        rawImage.texture = vp.texture;
        vp.Play();

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        PlayTTS();

        if (progressCoroutine != null) StopCoroutine(progressCoroutine);
        progressCoroutine = StartCoroutine(UpdateProgressBar());

        if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
        subtitleCoroutine = StartCoroutine(SubtitleCoroutine());

        UpdatePauseResumeButtonText();
    }

    void PlayTTS()
    {
        if (ttsAudioSource == null) return;

        ttsAudioSource.Stop();

        ttsAudioSource.clip = isItalian ? ttsItalianoClip : ttsEnglishClip;
        ttsAudioSource.time = 0;
        ttsAudioSource.Play();
    }

    public void TogglePlayPause()
    {
        if (!videoPlayer.isPrepared) return;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
            if (ttsAudioSource != null && ttsAudioSource.isPlaying)
                ttsAudioSource.Pause();
        }
        else
        {
            videoPlayer.Play();
            if (ttsAudioSource != null && !ttsAudioSource.isPlaying)
                ttsAudioSource.Play();
        }

        UpdatePauseResumeButtonText();
    }

    public void StopAndHideVideo()
    {
        videoPlayer.Stop();
        if (ttsAudioSource != null)
            ttsAudioSource.Stop();

        videoPanel.SetActive(false);
        rawImage.texture = null;
        subtitleText.text = "";

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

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
        if (Input.GetKeyDown(KeyCode.RightArrow)) SkipTime(5);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) SkipTime(-5);
    }

    void SkipTime(float seconds)
    {
        if (!videoPlayer.isPrepared)
            return;

        double newTime = videoPlayer.time + seconds;

        if (newTime >= videoPlayer.length)
        {
            videoPlayer.time = videoPlayer.length;
            videoPlayer.Pause();
            ttsAudioSource?.Pause();
            UpdatePauseResumeButtonText();
            return;
        }

        if (newTime < 0)
            newTime = 0;

        videoPlayer.time = newTime;

        if (ttsAudioSource != null && ttsAudioSource.clip != null)
        {
            ttsAudioSource.time = (float)newTime;

            if (videoPlayer.isPlaying)
            {
                if (!ttsAudioSource.isPlaying)
                    ttsAudioSource.Play();
            }
            else
            {
                if (ttsAudioSource.isPlaying)
                    ttsAudioSource.Pause();
            }
        }
    }

    void ToggleSubtitles()
    {
        subtitlesEnabled = !subtitlesEnabled;
        subtitleText.enabled = subtitlesEnabled;
    }

    void SwitchLanguage()
    {
        isItalian = !isItalian;
        currentSubtitlesList = isItalian ? italianSubtitlesList : englishSubtitlesList;

        if (ttsAudioSource != null)
        {
            float currentTime = videoPlayer.time > ttsAudioSource.clip.length ? 0f : (float)videoPlayer.time;
            ttsAudioSource.clip = isItalian ? ttsItalianoClip : ttsEnglishClip;
            ttsAudioSource.time = currentTime;
            if (videoPlayer.isPlaying)
                ttsAudioSource.Play();
            else
                ttsAudioSource.Pause();
        }
    }

    IEnumerator SubtitleCoroutine()
    {
        while (videoPanel.activeSelf)
        {
            if (subtitlesEnabled && currentSubtitlesList.Count > 0)
            {
                double currentTime = videoPlayer.time;
                string currentSubtitle = "";

                for (int i = 0; i < currentSubtitlesList.Count; i++)
                {
                    if (currentSubtitlesList[i].Key <= currentTime)
                    {
                        currentSubtitle = currentSubtitlesList[i].Value;
                    }
                    else
                    {
                        break;
                    }
                }

                subtitleText.text = currentSubtitle;
            }
            else
            {
                subtitleText.text = "";
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    List<KeyValuePair<double, string>> LoadSubtitles(TextAsset file)
    {
        var list = new List<KeyValuePair<double, string>>();
        var lines = file.text.Split('\n');
        foreach (string line in lines)
        {
            var parts = line.Split('|');
            if (parts.Length == 2 && double.TryParse(parts[0], out double time))
            {
                list.Add(new KeyValuePair<double, string>(time, parts[1].Trim()));
            }
        }

        return list.OrderBy(pair => pair.Key).ToList();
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
