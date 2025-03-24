using UnityEngine;
using UnityEngine.UI;

public class PauseMenuClose : MonoBehaviour
{
    void Start()
    {
        // Aggiunge un listener al pulsante per chiudere il pannello
        GetComponent<Button>().onClick.AddListener(HidePanel);
    }

    void HidePanel()
    {
        // Disattiva il pannello su cui si trova il pulsante
        transform.parent.gameObject.SetActive(false);
    }
}