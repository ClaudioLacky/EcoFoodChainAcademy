using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Video;

public class videoplayercontroller : MonoBehaviour
{
    [Header("inserisci l'ogetto VideoPLayer")]
    [SerializeField] private VideoPlayer VideoPlayerLavorazione;

    void Update()
    {
        
        switch (VideoPlayerLavorazione.isPlaying)
        {
            case true:

                // Se il video è in riproduzione, gestisci i comandi di pausa e avanzamento
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    VideoPlayerLavorazione.Pause();
                }
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                   VideoPlayerLavorazione.frame += 150; // Salta avanti di 150 frame cioè circa 5 secondi
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    VideoPlayerLavorazione.frame -= 150; // Torna indietro di 150 frame cioè circa 5 secondi
                }
                break;

            case false:

                // Se il video è in pausa, gestisci i comandi di riproduzione
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    VideoPlayerLavorazione.Play();
                }
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    VideoPlayerLavorazione.frame += 150; // Salta avanti di 150 frame cioè circa 5 secondi
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    VideoPlayerLavorazione.frame -= 150; // Torna indietro di 150 frame cioè circa 5 secondi
                }
                break;

        }

    }

}
