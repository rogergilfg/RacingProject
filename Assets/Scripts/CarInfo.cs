using System;
using UnityEngine;

public class CarInfo : MonoBehaviour
{
    private LevelManager levelManager;

    public int lap;
    public int checkPoint;

    private TimeSpan[] tiempoVueltas;
    private DateTime inicioVueltaActual;

    void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        tiempoVueltas = new TimeSpan[levelManager.totalLaps];
        inicioVueltaActual = DateTime.Now;
    }

    public float GetRaceProgress()
    {
        int nextCP = (checkPoint + 1) % levelManager.checkPoints.Length;
        float distToNext = (transform.position - levelManager.checkPoints[nextCP].position).magnitude;
        return lap * 10000f + checkPoint * 1000f - distToNext;
    }

    public TimeSpan GetCurrentLapTime()
    {
        return DateTime.Now - inicioVueltaActual;
    }

    public void OnCrossedFinishLine()
    {
        TimeSpan tiempoVuelta = DateTime.Now - inicioVueltaActual;

        // Guarda en el primer hueco libre
        for (int i = 0; i < tiempoVueltas.Length; i++)
        {
            if (tiempoVueltas[i].TotalSeconds <= 0)
            {
                tiempoVueltas[i] = tiempoVuelta;
                break;
            }
        }

        // Muestra el tiempo de la vuelta completada
        if (gameObject.CompareTag("Player"))
            levelManager.ShowLapTime(tiempoVuelta);

        // Resetea el contador para la siguiente vuelta
        inicioVueltaActual = DateTime.Now;
    }
}