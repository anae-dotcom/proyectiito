using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class KoalaController : MonoBehaviour

{
    [Header("lectura")]

    public Slider barraDeEnergia;

    public float EnergiaActual = 100f;

    public float velocidadDesgaste = 0.005f;

    public float velocidadRecuperacion = 2f;

    public bool Esta_descansando = false;
    void Start()
    {
        if(SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;

        }
    }

    void Update()
    {
        if (Input.acceleration.z > 0.15f )
        {
            Esta_descansando = true;
            Debug.Log("Esta descansando");
        
        }
        else
        {
            Esta_descansando = false;
            Debug.Log("No descansando");
        }

        if (Esta_descansando)
        {
            EnergiaActual += velocidadRecuperacion * Time.deltaTime;
        }
        else
        {
            EnergiaActual -= velocidadDesgaste * Time.deltaTime;
        }

        EnergiaActual = Math.Clamp(EnergiaActual, 0f, 100f);

        if (barraDeEnergia != null)
        {
            barraDeEnergia.value = EnergiaActual;
        }

    }


}
