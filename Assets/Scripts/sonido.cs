using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class sonido : MonoBehaviour
{
    AudioSource yuju, buuu;
    TextMeshProUGUI resultado;
    // Start is called before the first frame update
    void Start()
    {
        yuju = GetComponent<AudioSource>();
        resultado = GameObject.FindGameObjectWithTag("resultado").GetComponent<TextMeshProUGUI>();
        resultado.enabled = true;
        if (resultado.text.Equals("Enhorabuena, has ganado!"))
        {
            yuju.Play();
        }
        

    }

}
