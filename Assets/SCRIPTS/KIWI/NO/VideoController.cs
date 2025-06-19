using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class AdvancedVideoPlayer : MonoBehaviour
{
    [Header("Video Settings")]
    public string videoURL;
    public GameObject videoPanel;
    public RawImage rawImage;
    public VideoPlayer videoPlayer;
    public Slider progressSlider;

    [Header("Subtitle")]
    public TextMeshProUGUI subtitleText;
    public string subtitlesPath = "Subtitles/";
    public string subtitleFileIT = "subtitles_it";
    public string subtitleFileEN = "subtitles_en";

    private List<SubtitleEntry> subtitles = new List<SubtitleEntry>();
    private bool subtitlesVisible = true;
    private string currentLanguage = "IT";

    [Header("Text To Speech")]
    public AudioSource audioSource;

    private bool isPlaying = false;

    void Start()
    {
        videoPanel.SetActive(false);
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;
        subtitleText.text = "";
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

    void OnPrepared(VideoPlayer vp)
    {
        rawImage.texture = vp.texture;
        videoPlayer.Play();
        isPlaying = true;
        LoadSubtitles(currentLanguage);
    }

    void Update()
    {
        if (!isPlaying) return;

        HandleKeyboardInput();

        if (videoPlayer.isPlaying)
        {
            UpdateSubtitle();
            UpdateSlider();
        }
    }

    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) StopVideo();
        if (Input.GetKeyDown(KeyCode.P)) videoPlayer.Pause();
        if (Input.GetKeyDown(KeyCode.R)) videoPlayer.Play();
        if (Input.GetKeyDown(KeyCode.S)) ToggleSubtitles();
        if (Input.GetKeyDown(KeyCode.L)) SwitchLanguage();
        if (Input.GetKeyDown(KeyCode.RightArrow)) Skip(10);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) Skip(-10);
    }

    private void UpdateSlider()
    {
        if (videoPlayer.length > 0)
        {
            progressSlider.value = (float)(videoPlayer.time / videoPlayer.length);
        }
    }

    private void UpdateSubtitle()
    {
        double currentTime = videoPlayer.time;
        var entry = subtitles.FirstOrDefault(s => currentTime >= s.startTime && currentTime <= s.endTime);
        if (entry != null)
        {
            if (subtitleText.text != entry.text)
            {
                subtitleText.text = subtitlesVisible ? entry.text : "";
                PlayTextToSpeech(entry.text);
            }
        }
        else
        {
            subtitleText.text = "";
        }
    }

    private void LoadSubtitles(string lang)
    {
        subtitles.Clear();
        string fileName = (lang == "IT") ? subtitleFileIT : subtitleFileEN;
        TextAsset file = Resources.Load<TextAsset>(subtitlesPath + fileName);

        if (file != null)
        {
            string[] lines = file.text.Split('\n');
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length == 3)
                {
                    subtitles.Add(new SubtitleEntry
                    {
                        startTime = float.Parse(parts[0]),
                        endTime = float.Parse(parts[1]),
                        text = parts[2].Trim()
                    });
                }
            }
        }
    }

    private void PlayTextToSpeech(string text)
    {
        // Qui puoi usare plugin come TTS o API esterne.
        // Per ora: simulazione senza audio.
        Debug.Log("TTS (" + currentLanguage + "): " + text);
    }

    public void StopVideo()
    {
        videoPlayer.Stop();
        rawImage.texture = null;
        subtitleText.text = "";
        videoPanel.SetActive(false);
        isPlaying = false;
    }

    public void ToggleSubtitles()
    {
        subtitlesVisible = !subtitlesVisible;
        subtitleText.gameObject.SetActive(subtitlesVisible);
    }

    public void SwitchLanguage()
    {
        currentLanguage = (currentLanguage == "IT") ? "EN" : "IT";
        LoadSubtitles(currentLanguage);
        Debug.Log("Lingua cambiata a: " + currentLanguage);
    }

    public void Skip(int seconds)
    {
        videoPlayer.time = Mathf.Clamp((float)videoPlayer.time + seconds, 0, (float)videoPlayer.length);
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        StopVideo();
    }

    private void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore video: " + message);
    }

    [System.Serializable]
    public class SubtitleEntry
    {
        public float startTime;
        public float endTime;
        public string text;
    }
}
