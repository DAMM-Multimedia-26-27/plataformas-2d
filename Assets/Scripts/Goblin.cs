using System;
using UnityEngine;

public class Goblin : MonoBehaviour, IGolpeable
{
    public float tiempoPatrulla;
    public float velocidad;
    public Vector2 tamannoAtaque;
    public float distanciaAtaque;
    public LayerMask capaJugador;
    public int vidaMax;
    public int exp;

    float temporizador;
    int direccion;
    Animator anim;
    SpriteRenderer sprite;
    Rigidbody2D cuerpo;
    bool atacando;
    GameObject aGolpear;
    int vida;

    // Start is called before the first frame update
    void Start()
    {
        temporizador = tiempoPatrulla;
        direccion = 1;
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        cuerpo = GetComponent<Rigidbody2D>();
        vida = vidaMax;
    }

    // Update is called once per frame
    void Update()
    {
        //ActualizarMovimiento();
        Girar();
        ActualizarTemporizador();
        
        if (DetectarJugador())
        {
            anim.SetBool("Atacar", true);
            atacando = true;
        }
        else
        {
            anim.SetBool("Atacar", false);
            atacando = false;
        }
    }

    private bool DetectarJugador()
    {
        RaycastHit2D rayo = Physics2D.BoxCast(
            transform.position, tamannoAtaque, 0, Vector2.right * (direccion == 0 ? 1 : direccion),
            distanciaAtaque, capaJugador
        );

        if (rayo) {
            aGolpear = rayo.rigidbody.gameObject;
            //jugador.GetComponent<MovimientoJugador>().RecibeDanno(0, transform.position);
            return true;
        }
        else
        {
            aGolpear = null;
        }
        return false;
    }

    private void Girar()
    {
        if (direccion >= 0)
        {
            sprite.flipX = false;
        }
        else
        {
            sprite.flipX = true;
        }
    }

    private void ActualizarTemporizador()
    {
        if (!atacando) 
        {
            temporizador -= Time.deltaTime;
        }
        if (temporizador < 0)
        {
            direccion *= -1;
            temporizador = tiempoPatrulla;
        }
    }

    void FixedUpdate()
    {
        if (atacando)
        {
            cuerpo.velocity = new Vector2(0, cuerpo.velocity.y);
        }
        else
        {
            cuerpo.velocity = new Vector2(direccion * velocidad, cuerpo.velocity.y);
        }
    }

    public void Punnalada()
    {
        if (aGolpear != null) aGolpear.GetComponent<MovimientoJugador>().RecibeDanno(1, transform.position);
    }

    void OnDrawGizmos()
    {
        if (DetectarJugador())
        {
            Gizmos.color = Color.red;
        } 
        Gizmos.DrawWireCube(transform.position + Vector3.right * (direccion == 0 ? 1 : direccion) * distanciaAtaque,
            tamannoAtaque
        );
        Gizmos.color = Color.white;
    }

    public void RecibeGolpe(int danno)
    {
        vida -= danno;
        Debug.Log("Goblin vida: " + vida);
        if (vida < 0) 
        {
            GameManagerSingleton.Instance.EnemigoEliminado(exp);
            Destroy(gameObject);
        }
    }
}
