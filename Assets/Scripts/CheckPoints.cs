using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private LevelManager levelManager;
    [SerializeField]
    private int checkpoint;

    private void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.tag == "Meta")
        {
            try
            {
                CarInfo car = other.gameObject.GetComponent<CarInfo>();
                if (car.checkPoint == levelManager.checkPoints.Length - 1)
                {
                    car.lap += 1;
                    car.checkPoint = 0;
                }
            }
            catch { }
        }
        else
        {
            try
            {
                CarInfo car = other.gameObject.GetComponent<CarInfo>();
                if (car.checkPoint == checkpoint - 1)
                {
                    car.checkPoint += 1;
                }
            }
            catch { }
        }
    }
}
