using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Transform agujaSpeedMeter;
    [SerializeField] private CarController cochePlayer;
    [SerializeField] private TextMeshProUGUI kilometersH;
    [SerializeField] private TextMeshProUGUI lapTimeText;
    [SerializeField] private TextMeshProUGUI currentLapTimeText;
    [SerializeField] private TextMeshProUGUI positionText;
    [SerializeField] private TextMeshProUGUI lapCountText;

    public Transform[] checkPoints;
    public int totalLaps;

    private List<CarInfo> cars = new List<CarInfo>();

    void Start()
    {
        cars = new List<CarInfo>(FindObjectsByType<CarInfo>(FindObjectsSortMode.None));
        Debug.Log("Coches encontrados: " + cars.Count);
        foreach (CarInfo c in cars)
            Debug.Log($"  - {c.gameObject.name}");
    }

    void Update()
    {
        float speed = cochePlayer.rb.linearVelocity.magnitude * 3.6f;
        float t = speed / cochePlayer.maxSpeed;
        float z = Mathf.Lerp(60f, -230f, t);
        agujaSpeedMeter.localEulerAngles = new Vector3(0, 0, z);
        kilometersH.text = speed.ToString("000");

        CarInfo playerInfo = cochePlayer.GetComponent<CarInfo>();

        // Vueltas
        if (lapCountText != null && playerInfo != null)
            lapCountText.text = playerInfo.lap + "/" + totalLaps;

        // Tiempo de vuelta actual en tiempo real
        if (currentLapTimeText != null && playerInfo != null)
        {
            TimeSpan t2 = playerInfo.GetCurrentLapTime();
            currentLapTimeText.text = string.Format("{0}:{1}:{2}",
                t2.Minutes.ToString("00"),
                t2.Seconds.ToString("00"),
                t2.Milliseconds.ToString("000"));
        }

        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (cars == null || cars.Count == 0) return;

        cars.Sort((a, b) => b.GetRaceProgress().CompareTo(a.GetRaceProgress()));

        CarInfo player = cochePlayer.GetComponent<CarInfo>();
        int pos = cars.IndexOf(player) + 1;

        if (positionText != null)
            positionText.text = pos + OrdinalSuffix(pos);
    }

    private string OrdinalSuffix(int pos)
    {
        switch (pos)
        {
            case 1: return "ero";
            case 2: return "do";
            case 3: return "ero";
            default: return "to";
        }
    }

    public void ShowLapTime(TimeSpan _tiempoVuelta)
    {
        lapTimeText.text = string.Format("{0}:{1}:{2}",
            _tiempoVuelta.Minutes.ToString("00"),
            _tiempoVuelta.Seconds.ToString("00"),
            _tiempoVuelta.Milliseconds.ToString("000"));
    }
}