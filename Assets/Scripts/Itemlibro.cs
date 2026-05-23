using UnityEngine;

public class ItemLibro : MonoBehaviour
{
    [Header("Diálogo")]
    [TextArea(3, 5)] 
    public string dialogueText = "¡Enhorabuena! Has encontrado un libro y lo has leído. Has ganado 1 punto de cordura; ahora puedes ver o dejar de ver cosas que antes no podías. Un poquito pedante el texto en verdad... bueno, ¡encuentra todos los demás libros!";

    [Header("Sonidos (2D)")] 
    public AudioClip sonidoRecogerLibro;
    [Range(0f, 1f)] public float volumenLibro = 1f;
    
    [Tooltip("El sonido de voces o susurros que suena a la vez")]
    public AudioClip sonidoSusurros;
    [Range(0f, 1f)] public float volumenSusurros = 0.7f; // Un pelín más bajo por defecto para que sea de fondo

    private bool playerInRange = false;
    private GameObject playerObject;

    void Update()
    {
        // Igual que la Fogata: Si estamos cerca y pulsamos la E
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            RecogerLibro();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            playerObject = collision.gameObject; 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            playerObject = null;
        }
    }

    private void RecogerLibro()
    {
        if (playerObject != null)
        {
            // 1. Damos la cordura para el Dash (Tu script de movimiento)
            MovimientoJugador mov = playerObject.GetComponent<MovimientoJugador>();
            if (mov != null) mov.sanity = 1;

            // 2. Damos la cordura real (Tu script de estadísticas)
            EstadisticasJugador stats = playerObject.GetComponent<EstadisticasJugador>();
            if (stats != null) stats.currentSanity = 1;

            // 3. Lo añadimos al inventario
            Inventario inv = playerObject.GetComponent<Inventario>();
            if (inv != null) inv.CollectItem("Book");
        }

        // 4. Encendemos la interfaz
        HUDManager hud = FindFirstObjectByType<HUDManager>();
        if (hud != null) hud.ActivarCordura();

        // 5. REPRODUCCIÓN 2D: Mezclamos el sonido del libro y los susurros a la vez
        if (Camera.main != null)
        {
            AudioSource camAudio = Camera.main.GetComponent<AudioSource>();
            
            if (sonidoRecogerLibro != null)
            {
                camAudio.PlayOneShot(sonidoRecogerLibro, volumenLibro);
            }
            
            if (sonidoSusurros != null)
            {
                camAudio.PlayOneShot(sonidoSusurros, volumenSusurros);
            }
        }

        // 6. Lanzamos el texto y congelamos
        GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
        if (gestor != null) gestor.ShowMessage(dialogueText);

        // 7. Abrimos la puerta del Boss
        PuertaBoss puerta = FindFirstObjectByType<PuertaBoss>();
        if (puerta != null) puerta.AbrirPuerta();

        // 8. Destruimos el libro
        Destroy(gameObject);
    }
}