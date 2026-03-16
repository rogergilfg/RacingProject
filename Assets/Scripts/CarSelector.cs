using UnityEngine;

public class CarSelector : MonoBehaviour
{
    [SerializeField] private Renderer carRenderer;

    [SerializeField] private Material matAmarillo;
    [SerializeField] private Material matRojo;
    [SerializeField] private Material matAzul;
    [SerializeField] private Material matNegro;

    void Start()
    {
        ApplyMaterial(PlayerPrefs.GetInt("CarColor", 0));
    }

    public void SelectAmarillo() { ApplyMaterial(0); }
    public void SelectRojo() { ApplyMaterial(1); }
    public void SelectAzul() { ApplyMaterial(2); }
    public void SelectNegro() { ApplyMaterial(3); }

    private void ApplyMaterial(int index)
    {
        Material[] mats = { matAmarillo, matRojo, matAzul, matNegro };
        carRenderer.material = mats[index];
        PlayerPrefs.SetInt("CarColor", index);
    }
}