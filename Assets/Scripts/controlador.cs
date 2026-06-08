using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class controlador : MonoBehaviour
{
    public GameObject enemigo; //Bola de fuego
    public GameObject pocion;//pociones
    public GameObject player; //caballero
    public TextMeshProUGUI contRecord, resultado;
    public Canvas canvas;

    // Start is called before the first frame update
    void Start()
    {
        if (SceneManager.GetActiveScene().name.Equals("het2_inicio"))
        {
            //Si la pantalla es la inicial...
            InvokeRepeating("crearEnemigo", 2, 0.5f); //vamos creando bolas de fuego cada medio segundo (para que sea más entretenido)
            for (int i = 0; i < 5; i++) //creamos 5 pociones colocadas aleatoriamente
                Instantiate(pocion);
            contRecord = GameObject.FindGameObjectWithTag("contRecord").GetComponent<TextMeshProUGUI>();
            resultado = GameObject.FindGameObjectWithTag("resultado").GetComponent<TextMeshProUGUI>();
        }
        DontDestroyOnLoad(canvas); //NO destruimos el canvas con el resultado.

     }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().name.Equals("het2_inicio"))
        {
            cambioEscena();
            resultado.enabled = false;
        } else resultado.enabled = true;
                    
    }
    private void crearEnemigo()
    {
        //instanciamos las bolas de fuego
        Instantiate(enemigo);
    }

    public void resetRecord()
    {
        //al apretar el botón "Borrar Record" de la pantalla, elimina el record almacenado
        contRecord.text = "0";
        PlayerPrefs.SetInt("pocionBebida", 0);
    }

    public void cambioEscena()
    {
        if ((player.GetComponent<movCaballero>().conseguido == true && player.GetComponent<movCaballero>().eliminado == false))
        {
            //cambiamos escena y mensaje de Enhorabuena
            SceneManager.LoadScene("het2_fin");
            resultado.SetText("Enhorabuena, has ganado!");
        }
        if ((player.GetComponent<movCaballero>().conseguido == false && player.GetComponent<movCaballero>().eliminado == true))
        {
            //mensaje de Lástima. El cambio de escena se efectuará con el Animator mediante un evento en la animación morir
            resultado.SetText("Lástima, otra vez será.");
        }
    }

}
