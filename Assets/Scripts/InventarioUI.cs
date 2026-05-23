using UnityEngine;

public class InventarioUI : MonoBehaviour
{
    // Candado global para bloquear las acciones del jugador
    public static bool inventarioAbierto = false;

    [Header("UI Elements")]
    [Tooltip("Arrastra aquí el Panel del Inventario que contiene todo el diseño visual")]
    public GameObject panelInventario;

    [Header("Iconos de los Objetos")]
    [Tooltip("El objeto visual (imagen o texto) de la Rama en el menú")]
    public GameObject iconoRama;
    [Tooltip("El objeto visual de la Llave en el menú")]
    public GameObject iconoLlave;
    [Tooltip("El objeto visual de la Lanza en el menú")]
    public GameObject iconoLanza;
    [Tooltip("El objeto visual del Libro en el menú")]
    public GameObject iconoLibro;

    private Inventario inventarioJugador;

    void Start()
    {
        // Buscamos el inventario en el jugador automáticamente
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null)
        {
            inventarioJugador = jugador.GetComponent<Inventario>();
        }

        // Al empezar la partida, el menú del inventario debe estar cerrado
        if (panelInventario != null) panelInventario.SetActive(false);
        inventarioAbierto = false;
    }

    void Update()
    {
        // Si el jugador pulsa la I, y NO está leyendo un mensaje de texto
        if (Input.GetKeyDown(KeyCode.I) && !GestorMensajes.leyendoMensaje)
        {
            if (inventarioAbierto)
            {
                CerrarInventario();
            }
            else
            {
                AbrirInventario();
            }
        }
    }

    void AbrirInventario()
    {
        inventarioAbierto = true;
        Time.timeScale = 0f; // Congelamos el tiempo físico del juego
        if (panelInventario != null) panelInventario.SetActive(true);

        // Actualizamos qué iconos se deben ver según lo que tenga el script Inventario
        ActualizarIconosVisuales();
    }

    public void CerrarInventario()
    {
        inventarioAbierto = false;
        Time.timeScale = 1f; // El juego vuelve a la vida
        if (panelInventario != null) panelInventario.SetActive(false);
    }

    void ActualizarIconosVisuales()
    {
        if (inventarioJugador == null) return;

        // Comprobamos las variables booleanas que ya existen en tu script Inventario
        if (iconoRama != null) iconoRama.SetActive(inventarioJugador.hasBranch);
        if (iconoLlave != null) iconoLlave.SetActive(inventarioJugador.hasKey);
        if (iconoLanza != null) iconoLanza.SetActive(inventarioJugador.hasSpear);
        
        // Para el libro, si tu script usa 'hasBook' u otro nombre, adáptalo aquí:
        if (iconoLibro != null) iconoLibro.SetActive(inventarioJugador.hasSanityBook); 
    }
}