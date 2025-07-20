using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject pannelloPrincipale;
    public GameObject pannelloOpzioni;

    public void ApriOpzioni()
    {
        pannelloPrincipale.SetActive(false);
        pannelloOpzioni.SetActive(true);
    }

    public void TornaAlMenu()
    {
        pannelloPrincipale.SetActive(true);
        pannelloOpzioni.SetActive(false);
    }
}
