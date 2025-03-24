using UnityEngine;
using UnityEngine.UI;

public class CreditsClose: MonoBehaviour
{
    public GameObject textPanel;
    public GameObject backgroundPanel;

    void Start()
    {
        // Associa il metodo al pulsante
        GetComponent<Button>().onClick.AddListener(ClosePanels);
    }

    void ClosePanels()
    {
        // Nasconde i pannelli
        textPanel.SetActive(false);
        backgroundPanel.SetActive(false);
    }
}