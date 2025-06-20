using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PremiEscPerPausa : MonoBehaviour
{
    [Header("Inserisci il Menù di Pausa")]
    [SerializeField] public GameObject MenuPausa;

    void Update()
    {

            // Se il tasto Escape viene premuto attiva il menù di pausa
            if (Input.GetKeyDown(KeyCode.Escape))
            {

                MenuPausa.SetActive(true);

            }
    }
}
