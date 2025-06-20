using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RoundButton : MonoBehaviour
{
    public Color backgroundColor = new Color(0.86f, 0.10f, 0.11f); // RGB DC191D

    void Start()
    {
        // Rende il pulsante quadrato
        RectTransform rt = GetComponent<RectTransform>();
        float size = Mathf.Min(rt.rect.width, rt.rect.height);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);

        // Imposta l'immagine come Sliced con sprite UI standard
        Image img = GetComponent<Image>();
        img.color = backgroundColor;

        if (img.sprite == null)
        {
            // Carica uno sprite base di Unity (es: UISprite)
            Sprite defaultSprite = Resources.GetBuiltinResource<Sprite>("UISprite.psd");
            img.sprite = defaultSprite;
        }

        img.type = Image.Type.Sliced;

    }
}
