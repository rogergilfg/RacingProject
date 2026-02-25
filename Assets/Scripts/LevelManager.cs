using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [SerializeField] private Transform agujaSpeedMeter;
    [SerializeField] private CarController cochePlayer;
    [SerializeField] private TextMeshProUGUI kilometersH;
    [SerializeField] private TextMeshProUGUI lapTimeText;

    public Transform[] checkPoints;
    public int totalLaps;

    [SerializeField] private List<CarInfo> cars;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float speed = cochePlayer.rb.linearVelocity.magnitude * 3.6f;
        float t = (speed) / cochePlayer.maxSpeed;
        float z = Mathf.Lerp(60f, -230f, t);
        agujaSpeedMeter.localEulerAngles = new Vector3(0, 0, z);

        kilometersH.text = speed.ToString("000");
    }

    public void ShowLapTime(TimeSpan _tiempoVuelta)
    {
        lapTimeText.text = String.Format("{0}:{1}:{2}", _tiempoVuelta.Minutes.ToString("00"), _tiempoVuelta.Seconds.ToString("00"), _tiempoVuelta.Milliseconds.ToString("000")); 
    }
}
