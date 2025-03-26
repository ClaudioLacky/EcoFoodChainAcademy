using UnityEngine;
using UnityEngine.UI;

public class PauseMenuClose : MonoBehaviour
{
    public GameObject textPanel;
    public GameObject backgroundPanel;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(ClosePanels);
    }

    void ClosePanels()
    {
        textPanel.SetActive(false);
        backgroundPanel.SetActive(false);
    }
}