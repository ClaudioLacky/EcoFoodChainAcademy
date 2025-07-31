using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Video;

public class DescrizioneAudio : MonoBehaviour
{
    [Header("Inserisci l'oggetto AudioSource")]
    [SerializeField] private GameObject audioSourceITA;

    [Header("Inserisci l'oggetto VideoPlayer2D")]
    [SerializeField] private VideoPlayer VideoPlayerGiardinetto;

    private float tempo;

    // Update is called once per frame
    void Update()
    {

        tempo = audioSourceITA.GetComponent<AudioSource>().time;
        Debug.Log(tempo);

        switch (VideoPlayerGiardinetto.isPlaying)

        {

            case true:

               // if (tempo > 38f ) {
                    
               //     audioSourceITA.GetComponent<AudioSource>().Pause();
  
               //}
               
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    audioSourceITA.GetComponent<AudioSource>().Pause();
                }
                else 
                {
                    audioSourceITA.SetActive(true);
                }

                if (Input.GetKeyDown(KeyCode.Return))
                {
                    audioSourceITA.GetComponent<AudioSource>().Stop();
                    audioSourceITA.SetActive(false);
                }

             //  if (Input.GetKeyDown(KeyCode.RightArrow))
             //   {

             //       if (tempo + 5f > 38f)
             //       {
             //           audioSourceITA.GetComponent<AudioSource>().time = 38f;
             //           audioSourceITA.GetComponent<AudioSource>().Pause();
             //       }
             //       else
             //       {
             //           audioSourceITA.GetComponent <AudioSource>().UnPause();
             //           audioSourceITA.GetComponent<AudioSource>().time = tempo + 5f;
             //       }

            //   }

            //  if (Input.GetKeyDown(KeyCode.LeftArrow))
            //  {

            //      if (tempo - 5f < 0f)
            //        {
            //            audioSourceITA.GetComponent<AudioSource>().UnPause();
            //           audioSourceITA.GetComponent<AudioSource>().time = 0f;
            //       }
            //        else
            //        {
            //            audioSourceITA.GetComponent<AudioSource>().UnPause();
            //            audioSourceITA.GetComponent<AudioSource>().time = tempo - 5f;
            //      }

             //   }

                break;

            case false:


                if (Input.GetKeyDown(KeyCode.Space))
                {
                    audioSourceITA.GetComponent<AudioSource>().UnPause();
                } 
                else if (Input.GetKeyDown(KeyCode.Return))
                {
                    audioSourceITA.GetComponent<AudioSource>().Stop();
                    audioSourceITA.SetActive(false);
                }


             //   if (Input.GetKeyDown(KeyCode.RightArrow))
             //   {
             //
             //       if (tempo + 5f > audioSourceITA.GetComponent<AudioSource>().clip.length)
             //      {
             //          audioSourceITA.GetComponent<AudioSource>().time = audioSourceITA.GetComponent<AudioSource>().clip.length;
             //       }
             //     else
             //       {
             //          audioSourceITA.GetComponent<AudioSource>().time = tempo + 5f;
             //       }
             //
             //   }

             //   if (Input.GetKeyDown(KeyCode.LeftArrow))
             //   {
             //
             //        if (tempo - 5f < 0f)
             //       {
             //           audioSourceITA.GetComponent<AudioSource>().time = 0f;
             //       }
             //       else
             //       {
             //           audioSourceITA.GetComponent<AudioSource>().time = tempo - 5f;
             //       }

             //   }



                break;

        }
    }
}
