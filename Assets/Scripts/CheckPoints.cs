using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private LevelManager levelManager;
    [SerializeField] private int checkpoint;

    private void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        CarInfo car = other.gameObject.GetComponentInParent<CarInfo>();
        if (car == null) return;

        if (gameObject.tag == "Meta")
        {
            int lastCP = levelManager.checkPoints.Length - 1;
            if (car.checkPoint >= lastCP)
            {
                // 1. Primero calculamos y mostramos el tiempo (antes de resetear)
                car.OnCrossedFinishLine();
                // 2. Luego sumamos vuelta y reseteamos checkpoint
                car.lap += 1;
                car.checkPoint = 0;
                Debug.Log($"[{car.gameObject.name}] cruza meta - vuelta {car.lap}");
            }
        }
        else
        {
            if (car.checkPoint == checkpoint - 1)
            {
                car.checkPoint += 1;
                Debug.Log($"[{car.gameObject.name}] checkpoint {car.checkPoint}");
            }
        }
    }
}