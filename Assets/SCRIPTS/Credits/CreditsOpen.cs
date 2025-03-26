using UnityEngine;
using UnityEngine.UI;

public class CreditsOpen : MonoBehaviour
{
    public GameObject textPanel;
    public GameObject backgroundPanel;
    public RectTransform textTransform;
    private Vector3 startPosition;

    void Start()
    {
        textPanel.SetActive(false);
        backgroundPanel.SetActive(false);
        startPosition = textTransform.anchoredPosition;

        GetComponent<Button>().onClick.AddListener(ShowText);
    }

    void ShowText()
    {
        textPanel.SetActive(true);
        backgroundPanel.SetActive(true);
        textTransform.anchoredPosition = startPosition;
    }
}
