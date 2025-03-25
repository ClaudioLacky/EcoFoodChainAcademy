using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// Classe che gestisce la finestra di Alert
/// </summary>
public class AlertScript : MonoBehaviour
{
    public static AlertScript instance;         // Istanza della classe

    private UIDocument documentAlert;       // Componente che collega l'oggetto ai documenti UXML per il rendering dell'interfaccia utente

    private Canvas canvasExternal;        // Componente documento di un altro oggetto

    private Label header;                       // Componente Label del documento UXML per la finestra di Alert

    private Button buttonYes;                   // Componente bottone del documento UXML per la finestra di Alert

    private Button buttonNo;                    // Componente bottone del documento UXML per la finestra di Alert

    private string scena;                       // Stringa contenente il nome della scena


    // Metodo Awake rispetto a Start � chiamato al caricamento dell'oggetto e non all'esecuzione dello script
    private void Awake()
    {
        instance = this;

        documentAlert = GetComponent<UIDocument>();     // Per prendere il documento UXML assegnato all'oggetto

        // Inizializzazione della label da assegnare allo specifica label del documento UXML di cui si sta facendo riferimento
        header = documentAlert.rootVisualElement.Q("HeaderAlert") as Label;

        // Inizializzazione del bottone da assegnare allo specifico bottone del documento UXML di cui si sta facendo riferimento
        buttonYes = documentAlert.rootVisualElement.Q("ButtonYes") as Button;
        buttonYes.RegisterCallback<ClickEvent>(OnButtonYes);    // Aggiunge un gestore di eventi in questo caso
                                                                // se si clicca il bottone genera un evento

        // Inizializzazione del bottone da assegnare allo specifico bottone del documento UXML di cui si sta facendo riferimento
        buttonNo = documentAlert.rootVisualElement.Q("ButtonNo") as Button;
        buttonNo.RegisterCallback<ClickEvent>(OnButtonNo);      // Aggiunge un gestore di eventi in questo caso
                                                                // se si clicca il bottone genera un evento
        documentAlert.rootVisualElement.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Imposta la stringa di quello che conterr� la label
    /// </summary>
    /// <param name="msg">Messaggio dell'alert</param>
    public void SetStringHeader(string msg)
    {
        header.text = msg;
    }

    /// <summary>
    /// Imposta la stringa della scena
    /// </summary>
    /// <param name="scena">Nome della scena</param>
    public void SetScena(string scena)
    {
        this.scena = scena;
    }

    /// <summary>
    /// Imposta il documento di un altro oggetto
    /// </summary>
    /// <param name="document">Documento dell'altro oggetto</param>
    public void SetCanvas(Canvas canvas)
    {
        canvasExternal = canvas;
    }

    /// <summary>
    /// Gestisce l'evento del click sul bottone che attiva le varie azioni
    /// </summary>
    /// <param name="evt">Registra l'evento del click</param>
    private void OnButtonYes(ClickEvent evt)
    {
        // Se la scena attuale � il museo torna al Main Menu
        if (scena.Equals("GameScene"))
        {
            SceneManager.LoadScene("MenuScene");
        }
        // Se la scena attuale � il Main Menu esci dall'applicazione
        else if (scena.Equals("MenuScene"))
        {
            Application.Quit();
        }
    }

    /// <summary>
    /// Gestisce l'evento del click sul bottone che attiva le varie azioni
    /// </summary>
    /// <param name="evt">Registra l'evento del click</param>
    private void OnButtonNo(ClickEvent evt)
    {
        documentAlert.rootVisualElement.style.display = DisplayStyle.None;      // Rende non visibile l'interfaccia dell'alert
        canvasExternal.gameObject.SetActive(true);   // Rende visibile l'interfaccia prima dell'alert

    }

    /// <summary>
    /// Disabilita gli eventi sui bottoni
    /// </summary>
    private void OnDisable()
    {
        buttonYes.UnregisterCallback<ClickEvent>(OnButtonYes);
        buttonNo.UnregisterCallback<ClickEvent>(OnButtonNo);
    }
}

