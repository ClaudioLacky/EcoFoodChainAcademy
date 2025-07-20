using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Video;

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
                    if (audioSourceItaliano.isPlaying) audioSourceItaliano.Pause();
                    if (audioSourceInglese.isPlaying) audioSourceInglese.Pause();
                }
                else
                {
                    videoPlayer.Play();
                    if (!audioSourceItaliano.isPlaying && audioSourceItaliano.volume > 0) audioSourceItaliano.Play();
                    if (!audioSourceInglese.isPlaying && audioSourceInglese.volume > 0) audioSourceInglese.Play();
                }
    }

    public void SkipForward5()
    {
      if (videoPlayer.canSetTime)
              {
                  double nuovoTempo = Mathf.Min((float)(videoPlayer.time + 5.0f), (float)videoPlayer.length);
                  videoPlayer.time = nuovoTempo;

                  if (audioSourceItaliano != null) audioSourceItaliano.time = (float)nuovoTempo;
                  if (audioSourceInglese != null) audioSourceInglese.time = (float)nuovoTempo;

                  if (subtitleManager != null) subtitleManager.AggiornaSottotitoloDopoSalto(nuovoTempo);
              }
    }

    public void SkipBackward5()
    {
       if (videoPlayer.canSetTime)
               {
                   double nuovoTempo = Mathf.Max((float)(videoPlayer.time - 5.0f), 0f);
                   videoPlayer.time = nuovoTempo;

                   if (audioSourceItaliano != null) audioSourceItaliano.time = (float)nuovoTempo;
                   if (audioSourceInglese != null) audioSourceInglese.time = (float)nuovoTempo;

                   if (subtitleManager != null) subtitleManager.AggiornaSottotitoloDopoSalto(nuovoTempo);
               }
           }

}
