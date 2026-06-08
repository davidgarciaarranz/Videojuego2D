using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pociones : MonoBehaviour
{
    private float velocidad = 0.2f; //velocidad de movimiento
    private float minY, maxY = 0f; 

    // Start is called before the first frame update
    void Start()
    {
        //tomamos punto de origen Y y despues para que flote haremos que se mueva lentamente desde ese punto
        //hasta un punto minimo y un punto maximo para simular que flota
        transform.position = UbicarPocion(); 
        minY= this.transform.position.y - 0.2f;
        maxY= minY + 0.2f;
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.down * Time.deltaTime * velocidad);
        if (velocidad > 1)
        {
            if (this.transform.position.y >= maxY) 
                velocidad = velocidad * -1;
        }
        else
            if (this.transform.position.y < minY)
                velocidad = velocidad * -1;
        if (velocidad < 1)
        {
            if (this.transform.position.y >= maxY)
                velocidad = velocidad * -1;
        }
        else
        if (this.transform.position.y < minY)
            velocidad = velocidad * -1;

    }
    private Vector3 UbicarPocion()
    {
        //creamos las pociones aleatoriamente entre un minimo y un maximo dentro de la pantalla
        float minX = -11.21f;
        float maxX = 10.91f;
        float minY = -0.72f;
        float maxY = 4.81f;
        Vector3 pocionNace = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), 0);
        return pocionNace;
    }
}
