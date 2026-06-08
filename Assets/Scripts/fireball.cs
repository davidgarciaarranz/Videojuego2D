using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireball : MonoBehaviour
{
    public float velocidad;
    
    // Start is called before the first frame update
    void Start()
    {
        transform.position = UbicarFireball();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right* velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //cuando choca con el suelo o con el caballero, la bola desaparece
        if (collision.gameObject.CompareTag("sueloBajo"))
            Destroy(this.gameObject);
        if (collision.gameObject.CompareTag("Player"))
            Destroy(this.gameObject);
    }

    private Vector3 UbicarFireball()
    {
        //creamos las bolas de fuego aleatoriamente entre un minimo y un maximo dentro de la pantalla
        float minX = -11.21f;
        float maxXY = 10.85f;
        float minY = -1.15f;
        Vector3 bolaNace = new Vector3(Random.Range(minX,maxXY), Random.Range(minY, maxXY), 0);
        return bolaNace;
    }

}
