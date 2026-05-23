using UnityEngine;

public class ParedCordura : MonoBehaviour
{
    [Header("Configuración de Cordura")]
    public int corduraMinima = 1; 

    [Header("Referencias del Mapa")]
    [Tooltip("Arrastra aquí la pared o puerta que bloquea el camino para hacerla desaparecer")]
    public GameObject paredOpuerta;

    [Tooltip("Arrastra aquí el objeto 'Sala invisible' para que aparezca todo su contenido")]
    public GameObject salaInvisible;

    private MovimientoJugador jugador;
    private bool yaAbierta = false;

    void Start()
    {
        // El script busca automáticamente al jugador en la escena usando su etiqueta
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        
        if (objetoJugador != null)
        {
            jugador = objetoJugador.GetComponent<MovimientoJugador>();
        }
    }

    void Update()
    {
        // Si ya se ha revelado la sala o si no encuentra al jugador, dejamos de comprobar
        if (yaAbierta || jugador == null) return;

        // COMPROBACIÓN AUTOMÁTICA: En cuanto la cordura sea igual o mayor al mínimo...
        if (jugador.sanity >= corduraMinima)
        {
            yaAbierta = true;

            // 1. Desactivamos la pared o puerta al instante
            if (paredOpuerta != null)
            {
                paredOpuerta.SetActive(false);
            }

            // 2. Activamos la sala oculta para que aparezca todo
            if (salaInvisible != null)
            {
                salaInvisible.SetActive(true);
            }

            Debug.Log("¡Evento automático! El jugador alcanzó la cordura necesaria. Cambiando escenario.");

            // Apagamos este script para que deje de consumir recursos del ordenador
            this.enabled = false;
        }
    }
}