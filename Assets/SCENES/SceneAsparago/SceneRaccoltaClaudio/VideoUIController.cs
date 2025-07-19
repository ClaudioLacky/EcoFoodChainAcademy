using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Video;

public class VideoUIController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Slider videoSlider;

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
        }
        else
        {
            videoPlayer.Play();
        }
    }

    public void SkipForward5()
    {
        if (videoPlayer.canSetTime)
        {
            videoPlayer.time = Mathf.Min((float)(videoPlayer.time + 5.0f), (float)videoPlayer.length);
        }
    }

    public void SkipBackward5()
    {
        if (videoPlayer.canSetTime)
        {
            videoPlayer.time = Mathf.Max((float)(videoPlayer.time - 5.0f), 0f);
        }
    }


}
