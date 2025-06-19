using UnityEngine;

public class TogglePanel : MonoBehaviour
{
    public GameObject panelToShow;

    public void ShowPanel()
    {
        panelToShow.SetActive(true);
    }

    public void HidePanel()
    {
        panelToShow.SetActive(false);
    }

    public void TogglePanelVisibility()
    {
        panelToShow.SetActive(!panelToShow.activeSelf);
    }
}
