using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Video;
using System;

public class VideoUIController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource audioSourceItaliano;
    public AudioSource audioSourceInglese;
    public Slider videoSlider;
    public SubtitleAndAudioManager subtitleManager;

    private bool isDragging = false;

    void Update()
    {
        if (videoPlayer.isPlaying && !isDragging)
        {
            videoSlider.value = (float)(videoPlayer.time / videoPlayer.length);
        }
    }

    public void OnSliderChanged(float value)
        {
            if (isDragging)
            {
                double time = value * videoPlayer.length;
                videoPlayer.time = time;

                // aggiorna anche gli audio
                if (audioSourceItaliano != null) audioSourceItaliano.time = (float)time;
                if (audioSourceInglese != null) audioSourceInglese.time = (float)time;

                // aggiorna anche i sottotitoli
                if (subtitleManager != null) subtitleManager.AggiornaSottotitoloDopoSalto(time);
            }
        }

    public void OnBeginDrag()
    {
        isDragging = true;
    }

    public void OnEndDrag()
    {
        isDragging = false;
    }


    public void TogglePlayPause()
    {
        if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                audioSourceItaliano.Pause();
                audioSourceInglese.Pause();
            }
            else
            {
                // 🔁 Se il video era finito, resettiamo tutto
                if (videoPlayer.frame >= (long)videoPlayer.frameCount - 1)
                {
                    videoPlayer.time = 0;
                    audioSourceItaliano.time = 0;
                    audioSourceInglese.time = 0;

                    if (subtitleManager != null)
                    {
                        subtitleManager.ResetSottotitoli();
                    }
                }

                videoPlayer.Play();
                if (audioSourceItaliano.volume > 0) audioSourceItaliano.Play();
                if (audioSourceInglese.volume > 0) audioSourceInglese.Play();
            }
    }

    public void SkipForward5()
    {
       if (!videoPlayer.canSetTime) return;

          double nuovoTempo = Math.Min(videoPlayer.time + 5.0f, videoPlayer.length);

          videoPlayer.time = nuovoTempo;
          audioSourceItaliano.time = (float)nuovoTempo;
          audioSourceInglese.time = (float)nuovoTempo;

          if (subtitleManager != null)
              subtitleManager.AggiornaSottotitoloDopoSalto(nuovoTempo);
    }

    public void SkipBackward5()
    {
       if (!videoPlayer.canSetTime) return;

           double nuovoTempo = Math.Max(videoPlayer.time - 5.0f, 0.0);

           videoPlayer.time = nuovoTempo;
           audioSourceItaliano.time = (float)nuovoTempo;
           audioSourceInglese.time = (float)nuovoTempo;

           if (subtitleManager != null)
               subtitleManager.AggiornaSottotitoloDopoSalto(nuovoTempo);
     }

}
