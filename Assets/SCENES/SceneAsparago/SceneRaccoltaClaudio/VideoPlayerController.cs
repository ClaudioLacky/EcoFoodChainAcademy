using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPlayerController : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainCanvas;
    public GameObject panelLoading;
    public GameObject panelVideoPlayer; // per video 2D
    public GameObject canvasVideo360;
    public GameObject canvasVideoDrone;
    public AudioSource audioSource;



    [Header("Video 2D")]
    public VideoPlayer videoPlayer2D;
    public string videoURL2D;
    public SubtitleAndAudioManager subtitleManager;

    [Header("Video 360")]
    public VideoPlayer videoPlayer360;
    public string videoURL360;
    public GameObject videoSphere360;

    [Header("Video Drone")]
    public VideoPlayer videoPlayerDrone;
    public string videoURLDrone;

    private bool videoEnded = false;

    void Start()
    {
        panelLoading.SetActive(false);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);
        canvasVideo360.SetActive(false);

        videoPlayer2D.prepareCompleted += OnPrepared2D;
        videoPlayer2D.errorReceived += OnError;
        videoPlayer2D.loopPointReached += OnVideoFinished;


        videoPlayer360.prepareCompleted += OnPrepared360;
        videoPlayer360.errorReceived += OnError;

        videoPlayerDrone.prepareCompleted += OnPreparedDrone;
        videoPlayerDrone.errorReceived += OnError;
    }

    public void PlayVideo2D()
    {
        panelLoading.SetActive(true);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);

        videoPlayer2D.source = VideoSource.Url;
        videoPlayer2D.url = videoURL2D;
        videoPlayer2D.audioOutputMode = VideoAudioOutputMode.None;
        videoPlayer2D.Prepare();
    }

    public void PlayVideo360()
    {
        mainCanvas.SetActive(false);
        panelLoading.SetActive(true);
        panelVideoPlayer.SetActive(false);
        videoSphere360.SetActive(false);


        videoPlayer360.source = VideoSource.Url;
        videoPlayer360.url = videoURL360;
        videoPlayer360.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer360.SetTargetAudioSource(0, audioSource);
        videoPlayer360.Prepare();
    }

    public void PlayVideoDrone()
    {
        mainCanvas.SetActive(false);
        panelLoading.SetActive(true);
        panelVideoPlayer.SetActive(false);
        
        canvasVideo360.SetActive(false);
        videoSphere360.SetActive(false);

        videoPlayerDrone.source = VideoSource.Url;
        videoPlayerDrone.url = videoURLDrone;
        videoPlayerDrone.audioOutputMode = VideoAudioOutputMode.None; // Nessun audio
        videoPlayerDrone.Prepare();
     }


    void OnPrepared2D(VideoPlayer vp)
    {
        panelLoading.SetActive(false);
        panelVideoPlayer.SetActive(true);
        videoPlayer2D.Play();

         if (subtitleManager != null)
            {
                subtitleManager.AvviaAudioSync(); // entrambi in play, solo ITA udibile
            }
       
    }

    void OnPrepared360(VideoPlayer vp)
    {
        panelLoading.SetActive(false);
        videoSphere360.SetActive(true);
        canvasVideo360.SetActive(true);
        videoPlayer360.Play();
     
    }

    void OnPreparedDrone(VideoPlayer vp)
    {
         panelLoading.SetActive(false);
         videoSphere360.SetActive(false);
         panelVideoPlayer.SetActive(false);   // Nasconde il pannello del 2D
         canvasVideoDrone.SetActive(true);
         videoPlayerDrone.Play();
    }


    void OnError(VideoPlayer vp, string message)
    {
        Debug.LogError("Errore nel video: " + message);
        panelLoading.SetActive(false);
    }
    
     public void CloseVideo2D()
     {
         videoPlayer2D.Stop();
         videoPlayer2D.time = 0;

         panelVideoPlayer.SetActive(false);
         mainCanvas.SetActive(true);

          if (subtitleManager != null)
             {
                 subtitleManager.audioITA.Stop();
                 subtitleManager.audioENG.Stop();

                 subtitleManager.audioITA.time = 0f;
                 subtitleManager.audioENG.time = 0f;

                 subtitleManager.audioITA.volume = 1f;
                 subtitleManager.audioENG.volume = 0f;

                 subtitleManager.isItalian = true;

                 subtitleManager.ResetSottotitoli();
             }

     }

     public void CloseVideo360()
     {
         videoPlayer360.Stop();
         audioSource.Stop();
         videoSphere360.SetActive(false);
         mainCanvas.SetActive(true);
         canvasVideo360.SetActive(false);
     }

     public void CloseVideoDrone()
     {
         audioSource.Stop();
         videoPlayerDrone.Stop();
         videoSphere360.SetActive(false);
         mainCanvas.SetActive(true);
         canvasVideoDrone.SetActive(false);
     }


     void OnVideoFinished(VideoPlayer vp)
     {
         videoEnded = true;

         // Ferma anche gli audio
         if (subtitleManager != null)
         {
             subtitleManager.audioITA.Stop();
             subtitleManager.audioENG.Stop();
         }
     }

}



