using System;
using UnityEngine;

public class CarInfo : MonoBehaviour
{
    private LevelManager levelManager;

    public int lap;
    public int checkPoint;

    private TimeSpan[] tiempoVueltas;
    private float inicioVueltaActual;

    void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        tiempoVueltas = new TimeSpan[levelManager.totalLaps];
        inicioVueltaActual = Time.time;
    }

    public float GetRaceProgress()
    {
        int nextCP = (checkPoint + 1) % levelManager.checkPoints.Length;
        float distToNext = (transform.position - levelManager.checkPoints[nextCP].position).magnitude;
        return lap * 10000f + checkPoint * 1000f - distToNext;
    }

    public TimeSpan GetCurrentLapTime()
    {
        return TimeSpan.FromSeconds(Time.time - inicioVueltaActual);
    }

    public void OnCrossedFinishLine()
    {
        TimeSpan tiempoVuelta = TimeSpan.FromSeconds(Time.time - inicioVueltaActual);

        for (int i = 0; i < tiempoVueltas.Length; i++)
        {
            if (tiempoVueltas[i].TotalSeconds <= 0)
            {
                tiempoVueltas[i] = tiempoVuelta;
                break;
            }
        }

        if (gameObject.CompareTag("Player"))
            levelManager.ShowLapTime(tiempoVuelta);

        inicioVueltaActual = Time.time;
    }
}