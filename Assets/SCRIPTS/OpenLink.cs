using UnityEngine;

public class OpenURL : MonoBehaviour
{
    public string url = "https://www.arsacweb.it/wp-content/uploads/2023/03/Disciplinare-Tecniche-Agronomiche-2023-Regione-Calabria-Allegato-C_arsac.pdf";

    public void OpenDocument()
    {
        Application.OpenURL(url);
    }
}