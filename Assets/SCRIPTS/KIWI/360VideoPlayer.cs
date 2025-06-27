using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Video360Button : MonoBehaviour
{
    [Header("Impostazioni Video")]
    public string videoURL;

    [Header("Riferimenti")]
    public GameObject videoSphere;
    public VideoPlayer videoPlayer;
    public Camera camera360;
    public Canvas uiCanvas;
    public float rotationSpeed = 100f;

    [Header("Limiti Rotazione")]
    public float minXRotation = -60f; // limite in alto
    public float maxXRotation = 60f;  // limite in basso

    private bool isPlaying = false;
    private float currentXRotation = 0f;

    void Start()
    {
        if (camera360 != null)
            camera360.gameObject.SetActive(false);
        if (videoSphere != null)
            videoSphere.SetActive(false);
        if (GetComponent<Button>() != null)
            GetComponent<Button>().onClick.AddListener(PlayVideo);
        if (uiCanvas == null)
            Debug.LogError("uiCanvas NON assegnato!");
    }

    void Update()
    {
        if (isPlaying)
        {
            HandleInput();

            if (Input.GetKeyDown(KeyCode.Escape))
                StopVideo();
        }
    }

    void PlayVideo()
    {
        if (videoPlayer == null || videoSphere == null || camera360 == null || uiCanvas == null)
        {
            Debug.LogError("Riferimenti mancanti!");
            return;
        }
        if (string.IsNullOrEmpty(videoURL))
        {
            Debug.LogError("URL video non impostato!");
            return;
        }

        Debug.Log("Avvio video da URL: " + videoURL);

        videoPlayer.url = videoURL;
        videoSphere.SetActive(true);
        camera360.gameObject.SetActive(true);
        uiCanvas.enabled = false;

        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnVideoPrepared;

        // Inizializza rotazione attuale per i limiti
        currentXRotation = camera360.transform.localEulerAngles.x;
        if (currentXRotation > 180f) currentXRotation -= 360f; // normalize a -180..180
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnVideoPrepared;
        vp.Play();
        isPlaying = true;
        Debug.Log("Video avviato correttamente. isPlaying = TRUE");
    }

    void StopVideo()
    {
        videoPlayer.Stop();
        videoSphere.SetActive(false);
        camera360.gameObject.SetActive(false);
        uiCanvas.enabled = true;
        isPlaying = false;
        Debug.Log("Video interrotto. isPlaying = FALSE");
    }

    void HandleInput()
    {
        float xRotationDelta = 0f;
        float yRotationDelta = 0f;

        if (Input.GetKey(KeyCode.W)) xRotationDelta -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) xRotationDelta += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D)) yRotationDelta -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.A)) yRotationDelta += rotationSpeed * Time.deltaTime; //invertite dx e sx essendo interni alla sfera

        // Applichiamo solo se c'è movimento
        if (xRotationDelta != 0f || yRotationDelta != 0f)
        {
            currentXRotation += xRotationDelta;
            currentXRotation = Mathf.Clamp(currentXRotation, minXRotation, maxXRotation);

            // Ruota verticalmente limitando X, e orizzontalmente normalmente Y
            Vector3 currentEuler = camera360.transform.localEulerAngles;
            camera360.transform.localEulerAngles = new Vector3(currentXRotation, currentEuler.y + yRotationDelta, 0f);
        }
    }
}