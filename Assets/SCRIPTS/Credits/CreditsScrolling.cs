using UnityEngine;
using TMPro;

public class CreditsScrolling : MonoBehaviour
{
    public float speed = 80f; // Velocità di scorrimento
    public float resetPositionY = -500f; // Punto in cui il testo si resetta
    private RectTransform textTransform;
    private float startY;

    void Start()
    {
        textTransform = GetComponent<RectTransform>();
        startY = textTransform.anchoredPosition.y; // Posizione iniziale
    }

    void Update()
    {
        // Sposta il testo verso l'alto
        textTransform.anchoredPosition += Vector2.up * speed * Time.deltaTime;

        // Se il testo supera un certo punto, lo riporta in basso per scorrere di nuovo
        if (textTransform.anchoredPosition.y >= resetPositionY)
        {
            textTransform.anchoredPosition = new Vector2(textTransform.anchoredPosition.x, startY);
        }
    }
}
