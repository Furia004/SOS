using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement; 

public class EstadisticasJugador : MonoBehaviour
{
    [Header("Player Stats")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    public float maxSanity = 0f;
    public float currentSanity;

    [Tooltip("El número actual de frascos. El máximo siempre será 3.")]
    public int currentFlasks = 0;

    [Header("Curación con Frascos")]
    public KeyCode teclaCurar = KeyCode.Q; 
    public float curaPorFrasco = 40f;      

    [Header("Físicas de Impacto (Knockback)")]
    public float fuerzaKnockback = 20f; 

    [Header("Sistema de Muerte")]
    [Tooltip("Arrastra aquí el panel negro del Canvas que hará de pantalla de muerte")]
    public GameObject pantallaNegra;
    public float tiempoPantallaNegra = 4f; 

    [Header("Sonidos de Curación")] 
    public AudioClip sonidoFrasco1; // Cuando usas el primer frasco (pasas de 3 a 2)
    public AudioClip sonidoFrasco2; // Cuando usas el segundo frasco (pasas de 2 a 1)
    public AudioClip sonidoFrasco3; // Cuando usas el último frasco (pasas de 1 a 0)
    [Range(0f, 1f)] public float volumenCuracion = 1f;

    [Header("Sonidos de Daño por Fases (2D)")]
    [Tooltip("Más del 40% de vida. Añade aquí tus 8 sonidos, elegirá uno al azar en cada impacto.")]
    public AudioClip[] sonidosDañoNormal; 
    [Tooltip("Entre el 40% y el 20% de vida (Sonará constante en bucle).")]
    public AudioClip sonidoDañoFase2;
    [Tooltip("Menos del 20% de vida (Sonará constante en bucle).")]
    public AudioClip sonidoDañoFase3;
    [Range(0f, 1f)] public float volumenDaño = 1f;

    [Header("Sonido de Muerte")]
    public AudioClip sonidoMuerte;
    [Range(0f, 1f)] public float volumenMuerte = 1f;

    // --- VARIABLES ESTÁTICAS (Memoria del juego) ---
    public static Vector3? posicionCheckpoint = null; 
    public static bool guardadoRama = false;
    public static bool guardadoLlave = false;
    public static bool guardadoLanza = false;

    private Rigidbody2D rb;
    private MovimientoJugador mov; 
    private Inventario inventario; 
    private bool estaMuerto = false;

    // ALTAVOZ EXCLUSIVO PARA EL LATIDO/AVISO
    private AudioSource altavozDaño;

    void Awake()
    {
        // Ajustamos curación según dificultad
        switch (ConfigJuego.dificultad)
        {
            case "Facil":     curaPorFrasco = 60f; break;
            case "Normal":    curaPorFrasco = 40f; break;
            case "Dificil":   curaPorFrasco = 20f; break;
            case "Insanidad": curaPorFrasco = 0f; break;
            default:          curaPorFrasco = 40f; break;
        }

        currentHealth = maxHealth;
        currentSanity = maxSanity;
        rb = GetComponent<Rigidbody2D>();
        mov = GetComponent<MovimientoJugador>();
        inventario = GetComponent<Inventario>(); 

        // Creamos el altavoz automáticamente
        altavozDaño = gameObject.AddComponent<AudioSource>();
        altavozDaño.spatialBlend = 0f; // 100% 2D
        altavozDaño.playOnAwake = false;
    }

    void Start()
    {
        if (posicionCheckpoint != null)
        {
            transform.position = posicionCheckpoint.Value; 

            if (inventario != null)
            {
                inventario.hasBranch = guardadoRama;
                inventario.hasKey = guardadoLlave;
                inventario.hasSpear = guardadoLanza;
            }
        }

        if (pantallaNegra != null) pantallaNegra.SetActive(false);
    }

    void Update()
    {
        // --- CANDADO DEL TIEMPO ---
        // Si el juego está pausado por un mensaje, ignoramos todo el teclado
        if (GestorMensajes.leyendoMensaje || InventarioUI.inventarioAbierto) return; 

        if (Input.GetKeyDown(teclaCurar) && currentFlasks > 0 && currentHealth < maxHealth && !estaMuerto)
        {
            UsarFrasco();
        }

        GestionarLatidoConstante();
    }

    // CUSTODIA DE FRASCOS: Bloquea el máximo en 3
    public void AddFlasks(int amount)
    {
        currentFlasks = Mathf.Min(currentFlasks + amount, 3);
    }

    // FUNCIÓN PARA LA FOGATA: Cura al 100% y otorga los 3 frascos
    public void InteraccionFogata()
    {
        currentHealth = maxHealth;
        currentFlasks = 3;
        Debug.Log("¡Don Quijote ha descansado! Salud al máximo y 3 frascos recargados.");
    }

    private void UsarFrasco()
    {
        // Guardamos cuántos frascos tenías ANTES de beber para saber qué sonido toca
        int frascosAntes = currentFlasks;
        
        currentFlasks--; 
        currentHealth += curaPorFrasco; 
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        // Lógica para elegir el sonido del frasco correspondiente
        AudioClip sonidoElegido = null;
        if (frascosAntes == 3) sonidoElegido = sonidoFrasco1;
        else if (frascosAntes == 2) sonidoElegido = sonidoFrasco2;
        else if (frascosAntes == 1) sonidoElegido = sonidoFrasco3;

        if (sonidoElegido != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoElegido, volumenCuracion);
        }
    }

    public void RecibirDamage(float damageAmount, Transform atacante)
    {
        if (estaMuerto) return; 

        currentHealth -= damageAmount;

        float porcentajeVida = currentHealth / maxHealth;

        // LÓGICA DE DAÑO ALEATORIO
        if (porcentajeVida > 0.40f)
        {
            if (sonidosDañoNormal != null && sonidosDañoNormal.Length > 0 && Camera.main != null)
            {
                int indiceAleatorio = Random.Range(0, sonidosDañoNormal.Length);
                AudioClip sonidoImpacto = sonidosDañoNormal[indiceAleatorio];
                if (sonidoImpacto != null)
                {
                    Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoImpacto, volumenDaño);
                }
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            float direccionX = Mathf.Sign(transform.position.x - atacante.position.x);
            Vector2 direccionKnockback = new Vector2(direccionX * fuerzaKnockback, 0f);
            rb.AddForce(direccionKnockback, ForceMode2D.Impulse);

            if (mov != null) mov.ApplyKnockback(0.3f); 
        }

        if (currentHealth <= 0)
        {
            Morir();
        }
    }

    private void GestionarLatidoConstante()
    {
        if (estaMuerto)
        {
            if (altavozDaño.isPlaying) altavozDaño.Stop();
            return;
        }

        float porcentajeVida = currentHealth / maxHealth;

        if (porcentajeVida <= 0.40f && porcentajeVida > 0f)
        {
            AudioClip clipObjetivo = (porcentajeVida > 0.20f) ? sonidoDañoFase2 : sonidoDañoFase3;

            if (clipObjetivo != null)
            {
                if (altavozDaño.clip != clipObjetivo || !altavozDaño.isPlaying)
                {
                    altavozDaño.clip = clipObjetivo;
                    altavozDaño.loop = true; 
                    altavozDaño.volume = volumenDaño;
                    altavozDaño.Play();
                }
            }
            else
            {
                if (altavozDaño.isPlaying) altavozDaño.Stop();
            }
        }
        else
        {
            if (altavozDaño.isPlaying)
            {
                altavozDaño.Stop();
                altavozDaño.clip = null;
                altavozDaño.loop = false;
            }
        }
    }

    void Morir()
    {
        if (estaMuerto) return;
        estaMuerto = true;
        
        if (altavozDaño != null) altavozDaño.Stop();
        
        StartCoroutine(SecuenciaMuerte());
    }

    private IEnumerator SecuenciaMuerte()
    {
        if (mov != null) mov.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (pantallaNegra != null) pantallaNegra.SetActive(true);

        yield return new WaitForSeconds(2f);

        if (sonidoMuerte != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoMuerte, volumenMuerte);
        }

        if (inventario != null)
        {
            guardadoRama = inventario.hasBranch;
            guardadoLlave = inventario.hasKey;
            guardadoLanza = inventario.hasSpear;
        }

        float tiempoRestante = Mathf.Max(0f, tiempoPantallaNegra - 2f);
        yield return new WaitForSeconds(tiempoRestante);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}