using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class VideoController : MonoBehaviour
{
    [Header("Generale")]
    public bool is360Video = false;
    public GameObject videoPanel2D;
    public GameObject videoSphere;
    public Camera camera360;
    public Canvas uiCanvas;

    [Header("Riferimenti")]
    public VideoPlayer videoPlayer;
    public Slider progressBar;
    public Button pauseResumeButton;
    public Button closeButton;
    public Button toggleSubsButton;
    public Button switchLanguageButton;
    public Button forwardButton;
    public Button rewindButton;
    public TMP_Text subtitleText;

    [Header("Subtitles")]
    public TextAsset subtitlesItaliano;
    public TextAsset subtitlesEnglish;

    [Header("Audio TTS")]
    public AudioSource ttsAudioSource;
    public AudioClip ttsItalianoClip;
    public AudioClip ttsEnglishClip;

    private List<KeyValuePair<double, string>> italianSubtitlesList;
    private List<KeyValuePair<double, string>> englishSubtitlesList;
    private List<KeyValuePair<double, string>> currentSubtitlesList;

    private bool subtitlesEnabled = true;
    private bool isItalian = true;

    private Coroutine subtitleCoroutine;
    private Coroutine progressCoroutine;

    void Start()
    {
        italianSubtitlesList = LoadSubtitles(subtitlesItaliano);
        englishSubtitlesList = LoadSubtitles(subtitlesEnglish);
        currentSubtitlesList = italianSubtitlesList;

        pauseResumeButton.onClick.AddListener(TogglePlayPause);
        closeButton.onClick.AddListener(StopAndHideVideo);
        toggleSubsButton.onClick.AddListener(ToggleSubtitles);
        switchLanguageButton.onClick.AddListener(SwitchLanguage);
        forwardButton.onClick.AddListener(() => SkipTime(10));
        rewindButton.onClick.AddListener(() => SkipTime(-10));

        if (subtitleText != null)
            subtitleText.enabled = subtitlesEnabled;

        if (videoPlayer != null)
            videoPlayer.prepareCompleted += OnVideoPrepared;

        if (videoPanel2D != null)
            videoPanel2D.SetActive(false);
        if (videoSphere != null)
            videoSphere.SetActive(false);
        if (camera360 != null)
            camera360.gameObject.SetActive(false);
    }

    public void PlayVideo(string videoURL)
    {
        if (videoPlayer == null || string.IsNullOrEmpty(videoURL))
        {
            Debug.LogError("VideoPlayer o URL mancante!");
            return;
        }

        StopAndHideVideo(); // Assicura che eventuali video o audio precedenti si fermino

        videoPlayer.url = videoURL;

        if (is360Video)
        {
            videoSphere.SetActive(true);
            camera360.gameObject.SetActive(true);
            uiCanvas.enabled = false;
        }
        else
        {
            videoPanel2D.SetActive(true);
        }

        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        vp.Play();
        PlayTTS();

        if (progressCoroutine != null) StopCoroutine(progressCoroutine);
        progressCoroutine = StartCoroutine(UpdateProgressBar());

        if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
        subtitleCoroutine = StartCoroutine(SubtitleCoroutine());

        UpdatePauseResumeButtonText();
    }

    void PlayTTS()
    {
        if (ttsAudioSource == null)
            return;

        ttsAudioSource.Stop();
        ttsAudioSource.clip = isItalian ? ttsItalianoClip : ttsEnglishClip;
        ttsAudioSource.time = 0f;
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
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.targetCameraAlpha = 0f; // Assicura che il video sia completamente invisibile
        }

        if (ttsAudioSource != null)
        {
            ttsAudioSource.Stop();
            ttsAudioSource.time = 0f;
        }

        if (is360Video)
        {
            if (videoSphere != null)
                videoSphere.SetActive(false);
            if (camera360 != null)
                camera360.gameObject.SetActive(false);
            if (uiCanvas != null)
                uiCanvas.enabled = true;
        }
        else
        {
            if (videoPanel2D != null)
                videoPanel2D.SetActive(false);
        }

        if (subtitleText != null)
            subtitleText.text = "";

        if (progressCoroutine != null)
        {
            StopCoroutine(progressCoroutine);
            progressCoroutine = null;
        }

        if (subtitleCoroutine != null)
        {
            StopCoroutine(subtitleCoroutine);
            subtitleCoroutine = null;
        }

        UpdatePauseResumeButtonText();
    }

    void Update()
    {
        bool isActive = is360Video ? (videoSphere != null && videoSphere.activeSelf) : (videoPanel2D != null && videoPanel2D.activeSelf);

        if (!isActive)
            return;

        if (Input.GetKeyDown(KeyCode.Space)) TogglePlayPause();
        if (Input.GetKeyDown(KeyCode.Escape)) StopAndHideVideo();
        if (Input.GetKeyDown(KeyCode.C)) ToggleSubtitles();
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
            float maxTime = ttsAudioSource.clip.length;
            ttsAudioSource.time = Mathf.Clamp((float)newTime, 0f, maxTime);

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
        if (subtitleText != null)
            subtitleText.enabled = subtitlesEnabled;
    }

    void SwitchLanguage()
    {
        isItalian = !isItalian;
        currentSubtitlesList = isItalian ? italianSubtitlesList : englishSubtitlesList;

        if (ttsAudioSource != null)
        {
            float currentTime = (float)Mathf.Clamp((float)videoPlayer.time, 0f, ttsAudioSource.clip.length);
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
        while (true)
        {
            bool isActive = is360Video ? (videoSphere != null && videoSphere.activeSelf) : (videoPanel2D != null && videoPanel2D.activeSelf);
            if (!isActive) break;

            if (subtitlesEnabled && currentSubtitlesList.Count > 0)
            {
                double currentTime = videoPlayer.time;
                string currentSubtitle = "";

                for (int i = 0; i < currentSubtitlesList.Count; i++)
                {
                    if (currentSubtitlesList[i].Key <= currentTime)
                        currentSubtitle = currentSubtitlesList[i].Value;
                    else
                        break;
                }

                if (subtitleText != null)
                    subtitleText.text = currentSubtitle;
            }
            else
            {
                if (subtitleText != null)
                    subtitleText.text = "";
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    List<KeyValuePair<double, string>> LoadSubtitles(TextAsset file)
    {
        var list = new List<KeyValuePair<double, string>>();
        if (file == null) return list;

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
        while (true)
        {
            bool isActive = is360Video ? (videoSphere != null && videoSphere.activeSelf) : (videoPanel2D != null && videoPanel2D.activeSelf);
            if (!isActive) break;

            if (videoPlayer.isPrepared && videoPlayer.length > 0 && progressBar != null)
            {
                progressBar.value = (float)(videoPlayer.time / videoPlayer.length);
            }
            yield return null;
        }
        if (progressBar != null)
            progressBar.value = 0f;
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