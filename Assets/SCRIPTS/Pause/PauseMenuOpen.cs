using UnityEngine;
using UnityEngine.UI;

public class PauseMenuOpen : MonoBehaviour
{
    public GameObject textPanel;
    public GameObject backgroundPanel;

    void Start()
    {
        textPanel.SetActive(false);
        backgroundPanel.SetActive(false);
        GetComponent<Button>().onClick.AddListener(ShowText);
    }

    void ShowText()
    {
        textPanel.SetActive(true);
        backgroundPanel.SetActive(true);
    }
}