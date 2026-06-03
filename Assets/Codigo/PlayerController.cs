using UnityEngine;
using TMPro; //libreria para trabajar con textos
using UnityEngine.SceneManagement;
using Unity.VisualScripting; //para controlar escenas y reiniciar el nivel

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float VelocidadMovimiento = 6;
    public float MovimientoHorizontal;

    public float FuerzaSalto = 5;

    public bool puede_saltar = false;

    //muerte 
    public int contador_muertes = 0;
    public GameObject PuntoInicio;
    public TextMeshProUGUI TextoMuertes;

    //premios
    public int contador_premios = 0;
    public TextMeshProUGUI TextoPremios;

    //Animaciones
    public Animator animator;
    public bool Muerto = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Movimiento del Jugador

        if (Muerto == false)
        {
            MovimientoHorizontal = Input.GetAxis("Horizontal");
        }


            //la fuerza con la que se mueve el jugador
            var VectorMovimiento = new Vector2(MovimientoHorizontal * VelocidadMovimiento, rb.linearVelocity.y);

        //aplicar fuerza a jugador
        rb.linearVelocity = VectorMovimiento;

        //salto jugador
        if (Input.GetButton("Jump"))
        {
            if (puede_saltar == true && Muerto == false)
            {
                Saltar();
            }
        }

        //Animaciones
        if (MovimientoHorizontal == 0)
        {
            animator.SetBool("Caminando", false);
        }
        else
        {
            animator.SetBool("Caminando", true);
        }

        animator.SetBool("Muerto", Muerto);
    }


    public void Saltar()
    {
       var VectorSalto = new Vector2(rb.linearVelocity.x, FuerzaSalto);
       rb.linearVelocity = VectorSalto;

        //animacion
        animator.SetBool("Saltando", true);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        var tagActual = col.transform.tag;
        if (tagActual == "PISO") 
        {
            puede_saltar = true; 
            //Animacion
            animator.SetBool("Saltando", false);
        }

        if (tagActual == "MUERTE") 
        {
            contador_muertes++;
            //gameObject.transform.position = PuntoInicio.transform.position;
            TextoMuertes.text = "Muertes " + contador_muertes; 
            Muerto = true;
        }

        if (tagActual == "PREMIO")
        {
            //CUANDO CHOCO CON UN PREMIO
            contador_premios++;
            TextoPremios.text = "Premios " + contador_premios;
            Destroy(col.gameObject);
        }

        if (tagActual == "Finish")
        {
            //cuando llegue a la meta 
            SceneManager.LoadScene("JUEGO");
            Muerto = false;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        var tagActual = col.transform.tag;
        if (tagActual == "PISO")
        {
            puede_saltar = false;
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        var tagActual = col.transform.tag;
        if (tagActual == "PISO")
        {
            puede_saltar = true;
        }
    }

    public  void ReiniciarNivel()
    {
        Muerto = false;
        gameObject.transform.position = PuntoInicio.transform.position;
        contador_premios = 0;
    }
}

