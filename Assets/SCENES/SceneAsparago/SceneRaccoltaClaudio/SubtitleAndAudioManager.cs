using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Video;

public class SubtitleAndAudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource audioITA;
    public AudioSource audioENG;

    [Header("Video")]
    public VideoPlayer videoPlayer;

    [Header("UI")]
    public TMP_Text subtitleText;
    public Button changeLanguageButton;

    [Header("Sottotitoli")]
    public TextAsset subsITA;
    public TextAsset subsENG;

    private bool subtitlesVisible = true;
    public bool isItalian = true;

    private Dictionary<float, string> currentSubtitles;
    private List<float> timeKeys;
    private int currentSubIndex = 0;

    void Start()
    {
        LoadSubtitles();
        changeLanguageButton.onClick.AddListener(ToggleLanguage);

        // Avvia con audio italiano
        audioENG.Stop();
        audioITA.volume = 1f;
        audioENG.volume = 0f;
    }

   void Update()
   {
       if (subtitleText == null || timeKeys == null || currentSubIndex >= timeKeys.Count)
           return;

       float currentTime;

       if (isItalian)
           currentTime = audioITA.time;
       else
           currentTime = audioENG.time;

       if (currentSubIndex < timeKeys.Count - 1 && currentTime >= timeKeys[currentSubIndex + 1])
           currentSubIndex++;

       if (currentSubIndex < timeKeys.Count)
           subtitleText.text = currentSubtitles[timeKeys[currentSubIndex]];
   }

    void LoadSubtitles()
    {
        currentSubtitles = new Dictionary<float, string>();
        timeKeys = new List<float>();

        string[] lines = (isItalian ? subsITA.text : subsENG.text).Split('\n');

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split('|');
            if (parts.Length < 2) continue;

            if (float.TryParse(parts[0].Replace(',', '.'), out float time))
            {
                string text = parts[1].Trim();
                currentSubtitles[time] = text;
                timeKeys.Add(time);
            }
        }

        timeKeys.Sort();
        currentSubIndex = 0;
        UpdateSubtitleText();
    }
      void UpdateSubtitleText()
        {
            if (subtitlesVisible && currentSubIndex < timeKeys.Count)
            {
                subtitleText.text = currentSubtitles[timeKeys[currentSubIndex]];
            }
            else
            {
                subtitleText.text = "";
            }
        }

    void ToggleLanguage()
    {
        // Salva il tempo attuale
        double currentTime = videoPlayer.time;

        // Ferma audio attuale
        if (isItalian)
               {
                   audioITA.volume = 0f;
                   audioENG.volume = 1f;

                    float maxTime = audioENG.clip.length - 0.1f;
                    float timeToSet = (float)currentTime > maxTime ? maxTime : (float)currentTime;
                    audioENG.time = timeToSet;
                    audioENG.Play();
               }
               else
               {
                   audioITA.volume = 1f;
                   audioENG.volume = 0f;

                     float maxTime = audioITA.clip.length - 0.1f;
                     float timeToSet = (float)currentTime > maxTime ? maxTime : (float)currentTime;
                     audioITA.time = timeToSet;
                     audioITA.Play();
               }

        isItalian = !isItalian;
        LoadSubtitles(); // ricarica i sottotitoli
        AggiornaSottotitoloDopoSalto(currentTime);

        if (!videoPlayer.isPlaying) videoPlayer.Play();
        if (!audioITA.isPlaying) audioITA.Play();
        if (!audioENG.isPlaying) audioENG.Play();
    }

    public void ToggleSubtitles()
    {
        subtitlesVisible = !subtitlesVisible;
        subtitleText.gameObject.SetActive(subtitlesVisible);
    }

    public void AggiornaSottotitoloDopoSalto(double nuovoTempo)
    {
        if (timeKeys == null || timeKeys.Count == 0)
            return;

        currentSubIndex = 0;

        for (int i = 0; i < timeKeys.Count; i++)
            {
                if (timeKeys[i] > nuovoTempo)
                {
                    currentSubIndex = Mathf.Max(0, i - 1);
                    break;
                }

                // se siamo all'ultimo valore e ancora minore → usalo
                if (i == timeKeys.Count - 1)
                {
                    currentSubIndex = i;
                }
            }
         
        UpdateSubtitleText();
    }
      public void AvviaAudioSync()
        {
            float t = (float)videoPlayer.time;
            audioITA.time = t;
            audioENG.time = t;
            audioITA.Play();
            audioENG.Play();
        }

        public void ResetSottotitoli()
         {
            currentSubIndex = 0;
            LoadSubtitles();
            UpdateSubtitleText();
       

         }
}
