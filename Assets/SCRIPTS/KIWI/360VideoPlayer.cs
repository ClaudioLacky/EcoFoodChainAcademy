using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Video360Player : MonoBehaviour
{
    public string videoURL;
    public VideoController videoController;

    [Header("Rotazione Camera")]
    public float rotationSpeed = 100f;
    public float minXRotation = -60f;
    public float maxXRotation = 60f;

    private float currentXRotation = 0f;

    void Start()
    {
        if (videoController == null)
            Debug.LogError("VideoController non assegnato!");

        if (GetComponent<Button>() != null)
            GetComponent<Button>().onClick.AddListener(PlayVideo);
    }

    void Update()
    {
        if (videoController == null || !videoController.videoSphere.activeSelf)
            return;

        HandleInput();

        if (Input.GetKeyDown(KeyCode.Escape))
            videoController.StopAndHideVideo();
    }

    void PlayVideo()
    {
        if (videoController == null || string.IsNullOrEmpty(videoURL))
            return;

        videoController.is360Video = true;
        videoController.PlayVideo(videoURL);

        currentXRotation = videoController.camera360.transform.localEulerAngles.x;
        if (currentXRotation > 180f) currentXRotation -= 360f;
    }

    void HandleInput()
    {
        float xDelta = 0f;
        float yDelta = 0f;

        if (Input.GetKey(KeyCode.W)) xDelta -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) xDelta += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.A)) yDelta += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D)) yDelta -= rotationSpeed * Time.deltaTime;

        if (xDelta != 0f || yDelta != 0f)
        {
            currentXRotation += xDelta;
            currentXRotation = Mathf.Clamp(currentXRotation, minXRotation, maxXRotation);

            Vector3 euler = videoController.camera360.transform.localEulerAngles;
            videoController.camera360.transform.localEulerAngles = new Vector3(currentXRotation, euler.y + yDelta, 0f);
        }
    }
}