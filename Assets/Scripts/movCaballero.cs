using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class movCaballero : MonoBehaviour
{
    //velocidad personaje
    public float velocidad;

    Rigidbody2D cuerpo;
    
    //controlamos estado y saltos
    Boolean saltando, permitidoSalto = false;
    float tiempoUltimoSalto;

    //animacion
    private Animator animacion;

    //contadores
    public TextMeshProUGUI contVidas, contRecord;

    //contador pócimas
    int pocionBebida;

    //controlan si hemos ganado o perdido
    public Boolean conseguido, eliminado = false;
    
    // Start is called before the first frame update
    void Start()
    {
        cuerpo=GetComponent<Rigidbody2D>();
        animacion= GetComponent<Animator>();
        animacion.SetInteger("estado", 0); //empezamos parados hasta que se pulse una tecla
        contVidas = GameObject.FindGameObjectWithTag("contVidas").GetComponent<TextMeshProUGUI>();
        contRecord = GameObject.FindGameObjectWithTag("contRecord").GetComponent<TextMeshProUGUI>();
        contVidas.SetText("1"); //asignamos valor al TextMeshPro
        pocionBebida = 0; //inicio contador de pociones bebidas
        if (!PlayerPrefs.HasKey("pocionBebida"))
            PlayerPrefs.SetInt("pocionBebida", 0);
        escribeRecord(); //escribimos record actual al inicio del juego
    }

    // Update is called once per frame
    void Update()
    {
        //movimiento horizontal
        float movimiento = Input.GetAxis("Horizontal");
        if (Input.GetKey(KeyCode.RightArrow) && !eliminado)
        {
            this.GetComponent<Transform>().transform.Translate(velocidad * Time.deltaTime * Vector3.right * movimiento);
            animacion.SetInteger("estado", 2);
        }
        if (Input.GetKey(KeyCode.LeftArrow) && !eliminado)
        {
            this.GetComponent<Transform>().transform.Translate(velocidad * Time.deltaTime * Vector3.right * movimiento);
            animacion.SetInteger("estado", 3);
        }

        //controlamos tiempo de último salto
        if (Time.time - tiempoUltimoSalto > 1f)
            permitidoSalto = true;

        if (Input.GetKey(KeyCode.Space) && !saltando && !eliminado && permitidoSalto)
        {
            cuerpo.AddForce(Vector3.up * 5.5f, ForceMode2D.Impulse);
            saltando = true;
            animacion.SetInteger("estado", 1); //animacion de salto
            permitidoSalto = false;
            tiempoUltimoSalto= Time.time; //actualizamos valor
        }

        if (saltando && eliminado)
            animacion.SetInteger("estado", 4); //llamamos a animación morir si nos pilla saltando y morimos

        
        if (!Input.anyKey && !saltando && !eliminado)
            animacion.SetInteger("estado", 0); //parado si no se presiona ninguna tecla, ni saltamos ni estamos muertos.

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //si personaje toca plataforma o suelo
        if (collision.gameObject.CompareTag("sueloBajo") || collision.gameObject.CompareTag("suelo"))
        {
            saltando = false;
            animacion.SetInteger("estado", 0);
        }

        int temporal = int.Parse(contVidas.text); //contador para las vidas
        if (collision.gameObject.CompareTag("pocion"))
        {
            //si caballero choca con poción
            Destroy(collision.gameObject); //caballero bebe pocion, destruimos pocion
            temporal +=  1; //suma vida
            pocionBebida += 1; //suma pocion bebida
            contarRecord(pocionBebida); //comprobamos si mejoramos el record y lo actualizamos en tiempo real en la pantalla si es así
            if (pocionBebida == 5)
            {
                //nos pasamos el juego..
                conseguido = true;
                eliminado = false;
            }
        }
        contVidas.SetText(temporal.ToString()); //actualizamos contador vidas en tiempo real en la pantalla
    }

    private void contarRecord(int cont)
    {
        //si el valor recibido es mayor que el record actual, actualizamos record 
        if (cont > PlayerPrefs.GetInt("pocionBebida"))
            PlayerPrefs.SetInt("pocionBebida", cont); //aumentamos record en tiempo real
        escribeRecord(); //y con esta funcion lo sobreescribimos en pantalla en tiempo real
    }

    private void escribeRecord()
    {
        //escribe por pantalla el record
        String record;
        record = PlayerPrefs.GetInt("pocionBebida").ToString();
        contRecord.SetText(record);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //controlamos el choque con las bolas de fuego (son triggers)
        int temporal = int.Parse(contVidas.text); //contador para las vidas
        if (collision.gameObject.CompareTag("enemigo") && !eliminado)
        {
            //si chocamos con bola y no estamos muertos, comprobamos el numero de vidas 
            Destroy(collision.gameObject); //destruye bola
            if (temporal == 1)
            {
                //si nos quedaba la ultima vida
                temporal -= 1; //restamos vida
                animacion.SetInteger("estado", 4); //llamamos a animación morir
                eliminado = true;
                conseguido = false;
            }
            else
            {
                eliminado = false;
                temporal -= 1;
            }
        }
        else if (!conseguido)
            eliminado = true;
        contVidas.SetText(temporal.ToString());
    }

    public void haMuerto()
    {
        //llamamos a esta funcion publica desde el animator con un evento desde la animación morir
        if (!conseguido && eliminado)                
            SceneManager.LoadScene("het2_fin");   
        
    }

}
