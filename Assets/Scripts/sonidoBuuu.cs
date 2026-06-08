using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class sonidoBuuu : MonoBehaviour
{
    AudioSource buuu;
    TextMeshProUGUI resultado;
    // Start is called before the first frame update
    void Start()
    {
        buuu = GetComponent<AudioSource>();
        resultado = GameObject.FindGameObjectWithTag("resultado").GetComponent<TextMeshProUGUI>();
        resultado.enabled = true;
        if (resultado.text.Equals("Lástima, otra vez será."))
        {
            buuu.Play();
        }
    }

}
