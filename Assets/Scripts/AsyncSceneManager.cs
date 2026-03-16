using UnityEngine;
using UnityEngine.SceneManagement;

public class AsyncSceneManager : MonoBehaviour
{

    [Header("General")]
    [SerializeField] private string sceneName;


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            //Cargar nivel de forma aditiva
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            //Unload escena de forma aditiva
            SceneManager.UnloadSceneAsync(sceneName);
        }
    }

}
