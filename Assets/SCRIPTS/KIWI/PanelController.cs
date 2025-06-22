using UnityEngine;

public class TogglePanel : MonoBehaviour
{
    public GameObject panelToShow;
    public GameObject[] buttonsToHide; // Nascondo altri pulsanti tranne X, altrimenti compaiono sul pannello
    public GameObject backButton;      // Pulsante per chiudere il pannello

    public void ShowPanel()
    {
        panelToShow.SetActive(true);
        panelToShow.transform.SetAsLastSibling(); // Porto il pannello in primo piano

        if (backButton != null)
            backButton.SetActive(true);

        foreach (GameObject button in buttonsToHide)
        {
            if (button != null)
                button.SetActive(false);
        }
    }

    public void HidePanel()
    {
        panelToShow.SetActive(false);

        if (backButton != null)
            backButton.SetActive(false);

        foreach (GameObject button in buttonsToHide)
        {
            if (button != null)
                button.SetActive(true);
        }
    }

    public void TogglePanelVisibility()
    {
        if (panelToShow.activeSelf)
            HidePanel();
        else
            ShowPanel();
    }
}
