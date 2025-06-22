using UnityEngine;

public class Camera360Viewer : MonoBehaviour
{
    // Sensibilità del mouse per la rotazione orizzontale (asse Y)
    public float sensitivityX = 2f;
    // Sensibilità del mouse per la rotazione verticale (asse X)
    public float sensitivityY = 2f;

    // Limiti di rotazione verticale per evitare che la visuale si capovolga
    public float minY = -90f;
    public float maxY = 90f;

    // Variabili interne per tenere traccia delle rotazioni accumulate
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // Inizializza le rotazioni con quelle attuali della telecamera
        Vector3 currentRotation = transform.localEulerAngles;
        rotationX = currentRotation.y;
        rotationY = currentRotation.x;
        // Normalizza la rotazione Y se è negativa (da -180 a 180)
        if (rotationY > 180) rotationY -= 360;
    }

    void Update()
    {
        // Gestione dell'input per mostrare/nascondere il cursore
        // Se l'utente preme Backspace, cambia lo stato del cursore
        // Se il cursore è visibile, lo nascondiamo e blocchiamo
        // Se il cursore è nascosto, lo rendiamo visibile e sblocchiamo
        if (Input.GetKeyDown(KeyCode.Backspace) && Cursor.visible == true)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

        }
        else if (Input.GetKeyDown(KeyCode.Backspace) && Cursor.visible == false) {

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }

        // Ottieni l'input del mouse sugli assi X e Y
        // Input.GetAxis("Mouse X") restituisce il movimento orizzontale del mouse
        // Input.GetAxis("Mouse Y") restituisce il movimento verticale del mouse
        rotationX += Input.GetAxis("Mouse X") * sensitivityX;
        rotationY -= Input.GetAxis("Mouse Y") * sensitivityY; // Nota il segno meno per una rotazione intuitiva

        // limita la rotazione verticale per evitare visuali innaturali
        rotationY = Mathf.Clamp(rotationY, minY, maxY);

        // Applica le rotazioni alla telecamera
        // Creiamo un nuovo Quaternion (rotazione) dagli angoli di Eulero
        transform.localRotation = Quaternion.Euler(rotationY, rotationX, 0);
    }

   
}
