using UnityEngine;
using UnityEngine.SceneManagement;  

public class PassaScena : MonoBehaviour
{
    // Questo script permette di passare da una scena all'altra
    [Header("Inserisci il nome della scena da caricare")]
    [SerializeField] private string nomeScena;
    public void CaricareScena() 

    { 
    SceneManager.LoadScene(nomeScena);
    }

}
