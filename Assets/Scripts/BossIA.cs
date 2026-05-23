using UnityEngine;
using UnityEngine.UI;
using System.Collections; 

public class BossIA : MonoBehaviour
{
    [Header("Estadísticas de Vida")]
    public int vidaMaxima = 100;
    private int vidaActual;
    private bool estaMuerto = false;

    [Header("UI del Boss")]
    public Slider barraVidaBoss;

    [Header("Estadísticas de Movimiento")]
    public float velocidad = 3f;
    public float rangoPersecucion = 8f;
    public float rangoAtaque = 2f; 
    public float tiempoEntreAtaques = 2f;

    [Header("Daño del Boss")]
    public float dañoBoss = 20f;

    [Header("Ajuste Visual de Muerte")]
    public float ajusteCaida = 0.5f;
    public float tiempoEsperaParche = 0.15f; 

    [Header("Referencias")]
    public Transform jugador;

    [Header("Objetos que se desbloquean al morir")]
    public GameObject objetoLlave;
    public GameObject objetoLibro;

    [Header("Música de Batalla (2D)")] 
    public AudioClip musicaBoss;
    [Range(0f, 1f)] public float volumenMusica = 0.5f;
    private AudioSource altavozMusica; 
    private bool musicaIniciada = false; 

    [Header("Sonidos del Jefe (2D)")] 
    public AudioClip sonidoAtaque;
    [Range(0f, 1f)] public float volumenAtaque = 1f;
    public AudioClip sonidoHit; 
    [Range(0f, 1f)] public float volumenHit = 1f;

    [Header("Muerte")]
    public AudioClip sonidoMuerte;
    [Range(0f, 1f)] public float volumenMuerte = 1f;

    private float cooldownAtaque = 0f;
    private Animator anim;
    private Rigidbody2D rb;
    private Vector3 escalaInicial;

    [Header("Estado del Jefe")]
    public bool estaActivo = false; 

    void Start()
    {
        // Ajustamos según dificultad
        switch (ConfigJuego.dificultad)
        {
            case "Facil":     vidaMaxima = 150; dañoBoss = 20f; break;
            case "Normal":    vidaMaxima = 200; dañoBoss = 20f; break;
            case "Dificil":   vidaMaxima = 250; dañoBoss = 20f; break;
            case "Insanidad": vidaMaxima = 300; dañoBoss = 30f; break;
            default:          vidaMaxima = 200; dañoBoss = 20f; break;
        }

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        vidaActual = vidaMaxima; 

        if (barraVidaBoss != null)
        {
            barraVidaBoss.maxValue = vidaMaxima;
            barraVidaBoss.value = vidaActual;
            barraVidaBoss.gameObject.SetActive(false); 
        }

        escalaInicial = transform.localScale;
        escalaInicial.x = Mathf.Abs(escalaInicial.x);

        if (jugador == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) jugador = playerObj.transform;
        }

        altavozMusica = gameObject.AddComponent<AudioSource>();
        altavozMusica.spatialBlend = 0f; 
        altavozMusica.loop = true;       
        altavozMusica.playOnAwake = false;
    }

    void Update()
    {
        if (!estaActivo) return; 

        if (!musicaIniciada)
        {
            if (GestorMusica.instancia != null) GestorMusica.instancia.PausarMusica();
            if (musicaBoss != null && altavozMusica != null)
            {
                altavozMusica.clip = musicaBoss;
                altavozMusica.volume = volumenMusica;
                altavozMusica.Play();
            }
            musicaIniciada = true; 
        }

        if (estaMuerto || jugador == null) return;

        EstadisticasJugador statsJugador = jugador.GetComponent<EstadisticasJugador>();
        if (statsJugador != null && statsJugador.currentHealth <= 0)
        {
            if (anim != null) anim.SetBool("isMoving", false);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return; 
        }

        float distanciaX = Mathf.Abs(transform.position.x - jugador.position.x);

        if (cooldownAtaque > 0) cooldownAtaque -= Time.deltaTime;

        if (distanciaX <= rangoAtaque)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            Atacar();
        }
        else if (distanciaX <= rangoPersecucion)
        {
            Perseguir();
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            if (anim != null) anim.SetBool("isMoving", false);
        }
    }

    void Perseguir()
    {
        if (cooldownAtaque > 0) 
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            return; 
        }

        if (anim != null) anim.SetBool("isMoving", true);

        float diferenciaX = jugador.position.x - transform.position.x;
        if (Mathf.Abs(diferenciaX) > 0.1f)
        {
            if (diferenciaX > 0)
                transform.localScale = new Vector3(escalaInicial.x, escalaInicial.y, escalaInicial.z);
            else
                transform.localScale = new Vector3(-escalaInicial.x, escalaInicial.y, escalaInicial.z);
        }

        float direccionX = Mathf.Sign(diferenciaX);
        rb.linearVelocity = new Vector2(direccionX * velocidad, rb.linearVelocity.y);
    }

    void Atacar()
    {
        if (anim != null) anim.SetBool("isMoving", false);

        if (cooldownAtaque <= 0f)
        {
            if (anim != null) anim.ResetTrigger("Attack");
            if (anim != null) anim.SetTrigger("Attack"); 
            
            if (sonidoAtaque != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoAtaque, volumenAtaque);
            }

            cooldownAtaque = tiempoEntreAtaques;
        }
    }

    public void RecibirDamage(int damageAmount)
    {
        if (estaMuerto) return;

        vidaActual -= damageAmount;

        if (barraVidaBoss != null)
        {
            barraVidaBoss.gameObject.SetActive(true); 
            barraVidaBoss.value = vidaActual;
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            if (anim != null) anim.SetTrigger("Hit");
            if (sonidoHit != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoHit, volumenHit);
            }
        }
    }

    void Morir()
    {
        estaMuerto = true;
        
        if (altavozMusica != null) altavozMusica.Stop();
        if (GestorMusica.instancia != null) GestorMusica.instancia.ReanudarMusica();
        
        if (barraVidaBoss != null) barraVidaBoss.gameObject.SetActive(false);
        if (anim != null) anim.SetTrigger("Death");

        if (sonidoMuerte != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoMuerte, volumenMuerte);
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        if (objetoLlave != null)
        {
            Collider2D colLlave = objetoLlave.GetComponent<Collider2D>();
            if (colLlave != null) colLlave.enabled = true;
        }
        if (objetoLibro != null)
        {
            Collider2D colLibro = objetoLibro.GetComponent<Collider2D>();
            if (colLibro != null) colLibro.enabled = true;
        }
        StartCoroutine(AplicarParcheConRetraso());
    }

    private IEnumerator AplicarParcheConRetraso()
    {
        yield return new WaitForSeconds(tiempoEsperaParche);
        transform.position = new Vector3(transform.position.x, transform.position.y - ajusteCaida, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoPersecucion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}