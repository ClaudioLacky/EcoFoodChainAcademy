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
    public AudioSource ttsAudioSource;
    public Slider progressBar;
    public Button pauseResumeButton;
    public Button closeButton;
    public Button toggleSubsButton;
    public Button switchLanguageButton;
    public Button forwardButton;
    public Button rewindButton;
    public TMP_Text subtitleText;

    private TextAsset _subtitlesItaliano;
    private TextAsset _subtitlesEnglish;
    private AudioClip _ttsItalianoClip;
    private AudioClip _ttsEnglishClip;

    private List<KeyValuePair<double, string>> italianSubtitlesList;
    private List<KeyValuePair<double, string>> englishSubtitlesList;
    private List<KeyValuePair<double, string>> currentSubtitlesList;

    private bool subtitlesEnabled = true;
    private bool isItalian = true;
    private bool _isPaused = false;
    private float _audioPauseTime = 0f;
    private float _lastInputTime = 0f;
    private const float INPUT_COOLDOWN = 0.3f;

    private Coroutine subtitleCoroutine;
    private Coroutine progressCoroutine;

    private bool _wasFullscreenBefore = false;

    void Start()
    {
        closeButton.onClick.AddListener(() => {
            StopAndHideVideo();
            ResetButtonStates();
        });

        toggleSubsButton.onClick.AddListener(() => {
            ToggleSubtitles();
            ResetButtonStates();
        });

        switchLanguageButton.onClick.AddListener(() => {
            SwitchLanguage();
            ResetButtonStates();
        });

        forwardButton.onClick.AddListener(() => {
            SkipTime(5);
            ResetButtonStates();
        });

        rewindButton.onClick.AddListener(() => {
            SkipTime(-5);
            ResetButtonStates();
        });

        if (pauseResumeButton != null)
        {
            pauseResumeButton.onClick.RemoveAllListeners();
            pauseResumeButton.onClick.AddListener(() => {
                if (Time.time - _lastInputTime > INPUT_COOLDOWN)
                {
                    _lastInputTime = Time.time;
                    TogglePlayPause();
                }
            });
        }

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

    private void ResetButtonStates()
    {
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    public void PlayVideo(string videoURL, TextAsset subtitlesIt = null, TextAsset subtitlesEn = null,
                      AudioClip ttsIt = null, AudioClip ttsEn = null)
    {
        StopAndHideVideo();

        _wasFullscreenBefore = Screen.fullScreen;

#if UNITY_WEBGL && !UNITY_EDITOR
    if (!Screen.fullScreen)
    {
        Application.ExternalEval("document.getElementById('unity-canvas').requestFullscreen();");
    }
#else
        if (!Screen.fullScreen)
        {
            Screen.fullScreen = true;
        }
#endif

        if (videoPlayer == null || string.IsNullOrEmpty(videoURL)) return;

        _subtitlesItaliano = subtitlesIt;
        _subtitlesEnglish = subtitlesEn;
        _ttsItalianoClip = ttsIt;
        _ttsEnglishClip = ttsEn;

        italianSubtitlesList = _subtitlesItaliano != null ? LoadSubtitles(_subtitlesItaliano) : new List<KeyValuePair<double, string>>();
        englishSubtitlesList = _subtitlesEnglish != null ? LoadSubtitles(_subtitlesEnglish) : new List<KeyValuePair<double, string>>();
        currentSubtitlesList = italianSubtitlesList;
        isItalian = true;

        if (subtitleText != null) subtitleText.text = "";

        if (ttsAudioSource != null)
        {
            ttsAudioSource.Stop();
            ttsAudioSource.clip = null;
            ttsAudioSource.time = 0f;
        }

        videoPlayer.Stop();
        videoPlayer.url = videoURL;
        _isPaused = false;
        _audioPauseTime = 0f;

        if (pauseResumeButton != null)
        {
            pauseResumeButton.onClick.RemoveAllListeners();
            pauseResumeButton.onClick.AddListener(() => {
                TogglePlayPause();
                ResetButtonStates();
            });
        }

        if (is360Video)
        {
            if (videoSphere != null) videoSphere.SetActive(true);
            if (camera360 != null) camera360.gameObject.SetActive(true);
            if (uiCanvas != null) uiCanvas.enabled = false;
        }
        else
        {
            if (videoPanel2D != null) videoPanel2D.SetActive(true);
        }

        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        _isPaused = false;
        vp.Play();

        if (ttsAudioSource != null)
        {
            AudioClip clip = isItalian ? _ttsItalianoClip : _ttsEnglishClip;
            if (clip != null)
            {
                clip.LoadAudioData();
                ttsAudioSource.Stop();
                ttsAudioSource.clip = clip;
                ttsAudioSource.time = Mathf.Clamp((float)vp.time, 0f, clip.length);
                ttsAudioSource.Play();
            }
        }

        if (progressCoroutine != null) StopCoroutine(progressCoroutine);
        progressCoroutine = StartCoroutine(UpdateProgressBar());

        if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
        subtitleCoroutine = StartCoroutine(SubtitleCoroutine());

        UpdatePauseResumeButtonText();
        ResetButtonStates();
    }

    public void TogglePlayPause()
    {
        if (videoPlayer == null || !videoPlayer.isPrepared) return;

        if (_isPaused)
        {
            videoPlayer.Play();

            if (ttsAudioSource != null && ttsAudioSource.clip != null)
            {
                ttsAudioSource.Stop();
                ttsAudioSource.time = (float)videoPlayer.time;
                ttsAudioSource.Play();
            }
            _isPaused = false;
        }
        else
        {
            videoPlayer.Pause();

            if (ttsAudioSource != null && ttsAudioSource.isPlaying)
            {
                _audioPauseTime = ttsAudioSource.time;
                ttsAudioSource.Stop();
            }
            _isPaused = true;
        }

        UpdatePauseResumeButtonText();
        ResetButtonStates();
    }

    void Update()
    {
        bool isActive = is360Video ?
            (videoSphere != null && videoSphere.activeSelf) :
            (videoPanel2D != null && videoPanel2D.activeSelf);

        if (!isActive) return;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time - _lastInputTime > INPUT_COOLDOWN)
        {
            _lastInputTime = Time.time;
            TogglePlayPause();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopAndHideVideo();
        }
        if (Input.GetKeyDown(KeyCode.C)) ToggleSubtitles();
        if (Input.GetKeyDown(KeyCode.L)) SwitchLanguage();
        if (Input.GetKeyDown(KeyCode.RightArrow)) SkipTime(5);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) SkipTime(-5);
    }

    public void StopAndHideVideo()
    {
        _isPaused = false;

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.targetCameraAlpha = 0f;
        }

        if (ttsAudioSource != null)
        {
            ttsAudioSource.Stop();
            if (ttsAudioSource.clip != null)
            {
                ttsAudioSource.time = 0f;
                ttsAudioSource.clip.UnloadAudioData();
            }
            ttsAudioSource.clip = null;
        }

        if (is360Video)
        {
            if (videoSphere != null) videoSphere.SetActive(false);
            if (camera360 != null) camera360.gameObject.SetActive(false);
            if (uiCanvas != null) uiCanvas.enabled = true;
        }
        else
        {
            if (videoPanel2D != null) videoPanel2D.SetActive(false);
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

        if (!_wasFullscreenBefore)
            Screen.fullScreen = false;

        UpdatePauseResumeButtonText();
        ResetButtonStates();

        _subtitlesItaliano = null;
        _subtitlesEnglish = null;
        _ttsItalianoClip = null;
        _ttsEnglishClip = null;
        italianSubtitlesList = null;
        englishSubtitlesList = null;
        currentSubtitlesList = null;
    }

    void SkipTime(float seconds)
    {
        if (videoPlayer == null || !videoPlayer.isPrepared || videoPlayer.length <= 0)
            return;

        double newTime = videoPlayer.time + seconds;
        newTime = Mathf.Clamp((float)newTime, 0f, (float)videoPlayer.length - 0.1f);
        videoPlayer.time = newTime;

        if (ttsAudioSource != null && ttsAudioSource.clip != null)
        {
            float ttsLength = ttsAudioSource.clip.length;
            float clampedTime = Mathf.Clamp((float)newTime, 0f, ttsLength - 0.1f);
            ttsAudioSource.time = clampedTime;

            if (videoPlayer.isPlaying && !_isPaused)
            {
                if (!ttsAudioSource.isPlaying)
                    ttsAudioSource.Play();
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
            float currentTime = 0f;
            if (videoPlayer != null)
                currentTime = Mathf.Clamp((float)videoPlayer.time, 0f, ttsAudioSource.clip != null ? ttsAudioSource.clip.length : 0f);

            AudioClip newClip = isItalian ? _ttsItalianoClip : _ttsEnglishClip;
            if (newClip != null)
            {
                ttsAudioSource.Stop();
                ttsAudioSource.clip = newClip;
                ttsAudioSource.time = currentTime;
                if (videoPlayer != null && videoPlayer.isPlaying && !_isPaused)
                    ttsAudioSource.Play();
            }
        }

        if (subtitleText != null && subtitlesEnabled && currentSubtitlesList != null)
        {
            string currentSubtitle = "";
            foreach (var sub in currentSubtitlesList)
            {
                if (sub.Key <= videoPlayer.time)
                    currentSubtitle = sub.Value;
                else
                    break;
            }
            subtitleText.text = currentSubtitle;
        }
    }

    IEnumerator SubtitleCoroutine()
    {
        while (true)
        {
            bool isActive = is360Video ?
                (videoSphere != null && videoSphere.activeSelf) :
                (videoPanel2D != null && videoPanel2D.activeSelf);

            if (!isActive || !subtitlesEnabled || currentSubtitlesList == null)
            {
                yield return new WaitForSeconds(0.1f);
                continue;
            }

            string currentSubtitle = "";
            foreach (var sub in currentSubtitlesList)
            {
                if (sub.Key <= videoPlayer.time)
                    currentSubtitle = sub.Value;
                else
                    break;
            }

            if (subtitleText != null)
                subtitleText.text = currentSubtitle;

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
            bool isActive = is360Video ?
                (videoSphere != null && videoSphere.activeSelf) :
                (videoPanel2D != null && videoPanel2D.activeSelf);

            if (!isActive || !videoPlayer.isPrepared || videoPlayer.length <= 0 || progressBar == null)
            {
                yield return null;
                continue;
            }

            progressBar.value = (float)(videoPlayer.time / videoPlayer.length);
            yield return null;
        }
    }

    void UpdatePauseResumeButtonText()
    {
        if (pauseResumeButton == null) return;

        var buttonText = pauseResumeButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = _isPaused ? ">" : "| |";
        }
    }
}
