using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    //texto UI
    public TextMeshProUGUI textoPuntuaje;

    //variables internas
    private int puntuajeActual = 0;

    public int PuntuajeActual { get; set; }

    void Start()
    {
        textoPuntuaje.text = "puntos: " + PuntuajeActual;
    }

    private void Update()
    {
        textoPuntuaje.text = "puntos: " + PuntuajeActual;
    }
}
