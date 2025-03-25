using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;



public class MainMenu : MonoBehaviour
{
    /* private GameObject canvas;
    private UIDocument documentAlert;

        private void Awake()
    {
        // Per prendere il documento UXML assegnato ad un altro oggetto a cui si fa riferimento tramite tag
              documentAlert = GameObject.FindGameObjectWithTag("Alert").GetComponent<UIDocument>();
              documentAlert.rootVisualElement.style.display = DisplayStyle.None;  // Rende non visibile all'inizio l'interfaccia dell'alert

               GameObject canvasObject = GameObject.FindWithTag("MainMenu"); // Assicurati che il tuo Canvas abbia il tag giusto
                      if (canvasObject != null)
                      {
                          canvas = canvasObject.GetComponent<Canvas>(); // Ottieni il componente Canvas
                      }

    }
    */

    public void PlayGame()
    {
        SceneManager.LoadScene("SimulatorScene");
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("MenuScene");
    }

    /* public void QuitGame()
    {
         canvas.SetActive(false);
         AlertScript.instance.SetCanvas(canvas);
         AlertScript.instance.SetScena("MenuScene");
         AlertScript.instance.SetStringHeader("Sei sicuro/a di voler uscire?");
         documentAlert.rootVisualElement.style.display = DisplayStyle.Flex;
    } */
}
