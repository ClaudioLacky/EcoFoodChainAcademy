using UnityEngine;
using UnityEngine.UI;

public class PauseMenuOpen : MonoBehaviour
{
    public GameObject panel; // Il pannello contenente il testo scorrevole

    void Start()
    {
        panel.SetActive(false); // Nasconde il pannello all'inizio
        GetComponent<Button>().onClick.AddListener(ShowText);
    }

    void ShowText()
    {
        panel.SetActive(true);
    }
}