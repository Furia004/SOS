using UnityEngine;
using System.Collections; 
using TMPro; 

public class MovimientoJugador : MonoBehaviour
{
    [Header("Player Stats")]
    public int sanity = 0; 

    [Header("UI de Cordura")]
    public TextMeshProUGUI textoCordura; 

    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 20f; 

    [Header("Metroidvania Gravity")]
    public float fallMultiplier = 2.5f; 
    public float lowJumpMultiplier = 2f; 

    [Header("Slide (Deslizamiento)")]
    public float slideSpeed = 20f; 
    public float slideDuration = 0.2f; 
    public float slideCooldown = 1f; 
    private bool isSliding;
    private bool canSlide = true;
    private float facingDirection = 1f; 

    [Header("Ground Detection")]
    public Transform groundCheck; 
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer; 
    private bool isGrounded;
    private bool wasGrounded; // Chivato para detectar cuándo acabas de aterrizar

    [Header("Animation & Visuals")]
    public Animator anim; 
    public SpriteRenderer spriteRenderer; 

    [Header("Estado de Combate")]
    public bool isKnockedBack = false; 
    public Transform hitboxAtaque;
    
    [Tooltip("Tiempo de espera para poder dar otro espadazo")]
    public float attackCooldown = 0.5f; 
    private bool canAttack = true; // Candado para el cooldown de ataque
    private bool isAttacking = false; 

    private Rigidbody2D rb;
    private float horizontalInput;

    [Header("Sonidos de Acción (2D)")] 
    public AudioClip sonidoPasos;
    [Range(0f, 1f)] public float volumenPasos = 0.5f; 
    public float tiempoEntrePasos = 0.3f; 
    private float temporizadorPasos = 0f;

    public AudioClip sonidoDash;
    [Range(0f, 1f)] public float volumenDash = 1f;

    public AudioClip sonidoEspada; 
    [Range(0f, 1f)] public float volumenEspada = 1f;

    // --- SONIDOS DE SALTO Y CAÍDA ---
    public AudioClip sonidoSalto;
    [Range(0f, 1f)] public float volumenSalto = 1f;

    public AudioClip sonidoCaida;
    [Range(0f, 1f)] public float volumenCaida = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ActualizarUISanidad(sanity);
    }

    void Update()
    {
        // --- CANDADOS BLINDADOS ---
        if (GestorMensajes.leyendoMensaje || InventarioUI.inventarioAbierto) return; 

        if (isSliding || isAttacking || isKnockedBack) return; 

        horizontalInput = Input.GetAxisRaw("Horizontal");

        // DIRECCIÓN
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
            facingDirection = 1f;
            
            if (hitboxAtaque != null)
            {
                hitboxAtaque.localPosition = new Vector3(Mathf.Abs(hitboxAtaque.localPosition.x), hitboxAtaque.localPosition.y, hitboxAtaque.localPosition.z);
            }
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
            facingDirection = -1f;
            
            if (hitboxAtaque != null)
            {
                hitboxAtaque.localPosition = new Vector3(-Mathf.Abs(hitboxAtaque.localPosition.x), hitboxAtaque.localPosition.y, hitboxAtaque.localPosition.z);
            }
        }

        // GROUND DETECTION
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // --- LÓGICA DE ATERRIZAJE ---
        if (!wasGrounded && isGrounded)
        {
            if (sonidoCaida != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoCaida, volumenCaida);
            }
        }
        wasGrounded = isGrounded;

        // LÓGICA DE SONIDO DE PASOS
        if (isGrounded && Mathf.Abs(horizontalInput) > 0f)
        {
            temporizadorPasos -= Time.deltaTime;
            
            if (temporizadorPasos <= 0f)
            {
                if (sonidoPasos != null && Camera.main != null)
                {
                    Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoPasos, volumenPasos);
                }
                temporizadorPasos = tiempoEntrePasos;
            }
        }
        else
        {
            temporizadorPasos = 0f; 
        }

        // Pistas Animación
        anim.SetFloat("Speed", Mathf.Abs(horizontalInput));
        anim.SetBool("IsGrounded", isGrounded); 
        anim.SetFloat("VerticalVelocity", rb.linearVelocity.y); 

        // --- SALTO ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
            if (sonidoSalto != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoSalto, volumenSalto);
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canSlide && isGrounded && sanity >= 1)
        {
            StartCoroutine(SlideRoutine());
        }

        // --- ATAQUE (Necesita que canAttack sea true) ---
        if (Input.GetKeyDown(KeyCode.J) && isGrounded && canAttack)
        {
            StartCoroutine(AttackRoutine());
        }

        // Gravedad 
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (isSliding || isAttacking || isKnockedBack) return; 

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    public void ActualizarUISanidad(int nuevoValor)
    {
        sanity = nuevoValor; 
        if (textoCordura != null) textoCordura.text = sanity.ToString(); 
    }

    public void ApplyKnockback(float stunDuration)
    {
        StartCoroutine(KnockbackRoutine(stunDuration));
    }

    private IEnumerator KnockbackRoutine(float duration)
    {
        isKnockedBack = true; 
        yield return new WaitForSeconds(duration); 
        isKnockedBack = false; 
    }

    private IEnumerator SlideRoutine()
    {
        canSlide = false;
        isSliding = true;
        anim.SetTrigger("Dash"); 
        
        if (sonidoDash != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoDash, volumenDash);
        }
        
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facingDirection * slideSpeed, 0f);

        yield return new WaitForSeconds(slideDuration);

        rb.gravityScale = originalGravity;
        isSliding = false;

        yield return new WaitForSeconds(slideCooldown);
        canSlide = true;
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false; // Bloqueamos que pueda volver a darle a la 'J'
        isAttacking = true; // Bloqueamos el movimiento
        
        rb.linearVelocity = Vector2.zero; 
        anim.SetTrigger("Attack"); 
        
        if (sonidoEspada != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoEspada, volumenEspada);
        }
        
        yield return new WaitForSeconds(0.4f); // Tiempo congelado por dar el espadazo
        
        isAttacking = false; // Ya puede moverse otra vez

        yield return new WaitForSeconds(attackCooldown); // Tiempo de recarga
        canAttack = true; // Ya puede volver a usar la espada
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}