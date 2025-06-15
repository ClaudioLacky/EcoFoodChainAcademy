using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class MainMenu : MonoBehaviour
{

        private Canvas canvas;
        private UIDocument documentAlert;

    //permette di caricare la scena quando si fa clic sul pulsante "Simulazione" direttamente dall'inspector di Unity
       [Header("inserisci il nome della scena da caricare quando premi il pulsante \"Simulazione\" ")]
        public string ScenaPerLaSimulazione;
    //permette di caricare la scena quando si fa clic sul pulsante "Opzioni" direttamente dall'inspector di Unity
       [Header("inserisci il nome della scena da caricare quando premi il pulsante \"Lavorazione\" ")]
        public string ScenaLavorazioneAsparago;

    private void Awake()
    {
          GameObject canvasObj = GameObject.FindGameObjectWithTag("MainMenu");
                 if (canvasObj != null)
                 {
                     canvas = canvasObj.GetComponent<Canvas>(); //Ottieni il componente canvas
                 }

        // Per prendere il documento UXML assegnato ad un altro oggetto a cui si fa riferimento tramite tag
               documentAlert = GameObject.FindGameObjectWithTag("Alert").GetComponent<UIDocument>();

    }


    public void PlayGame()
    {
        SceneManager.LoadScene(ScenaPerLaSimulazione);
    }

    public void GoLavorazioneAsparago()
    {
        SceneManager.LoadScene(ScenaLavorazioneAsparago);
    }



    public void ExitGame()
    {
        SceneManager.LoadScene("MenuScene");
    }

     public void QuitGame()
    {
         canvas.gameObject.SetActive(false);

         AlertScript.instance.SetCanvas(canvas);
         AlertScript.instance.SetScena("MenuScene");
         AlertScript.instance.SetStringHeader("Sei sicuro/a di voler uscire?");
         documentAlert.rootVisualElement.style.display = DisplayStyle.Flex;
    }
}
