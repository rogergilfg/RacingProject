using UnityEngine;

public class CarColor : MonoBehaviour
{
    [SerializeField] private Material matAmarillo;
    [SerializeField] private Material matRojo;
    [SerializeField] private Material matAzul;
    [SerializeField] private Material matNegro;

    void Start()
    {
        Material[] mats = { matAmarillo, matRojo, matAzul, matNegro };
        int index = PlayerPrefs.GetInt("CarColor", 0);

        GameObject player = GameObject.FindWithTag("Player");
        player.GetComponent<Renderer>().material = mats[index];
    }
}