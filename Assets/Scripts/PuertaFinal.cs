using UnityEngine;
using System.Collections;

public class PuertaFinal : MonoBehaviour
{
    [Header("UI del Final")]
    [Tooltip("Arrastra aquí el panel del Canvas que contiene los créditos o el mensaje de FIN")]
    public GameObject pantallaFinal;

    [Header("Sonido (2D)")] 
    public AudioClip sonidoAbrirPuerta;
    [Range(0f, 1f)] public float volumenAbrirPuerta = 1f;

    private bool jugadorCerca = false;
    private bool juegoTerminado = false;

    void Start()
    {
        if (pantallaFinal != null) pantallaFinal.SetActive(false);
    }

    void Update()
    {
        if (GestorMensajes.leyendoMensaje) return;
        if (juegoTerminado) return;

        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            if (LlaveFinal.tieneLlaveFinal)
            {
                IniciarFinal();
            }
            else
            {
                GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
                if (gestor != null)
                {
                    gestor.ShowMessage("La puerta está completamente cerrada. Me pregunto si encontraré una llave en algún momento.");
                }
            }
        }
    }

    void IniciarFinal()
    {
        juegoTerminado = true;
        
        // REPRODUCCIÓN 2D
        if (sonidoAbrirPuerta != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoAbrirPuerta, volumenAbrirPuerta);
        }

        StartCoroutine(SecuenciaCreditos());
    }

    private IEnumerator SecuenciaCreditos()
    {
        Debug.Log("¡Enhorabuena! TFG Completado.");

        MovimientoJugador mov = FindFirstObjectByType<MovimientoJugador>();
        if (mov != null) mov.enabled = false;

        Rigidbody2D rb = mov != null ? mov.GetComponent<Rigidbody2D>() : null;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (pantallaFinal != null) pantallaFinal.SetActive(true);

        yield return null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) jugadorCerca = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) jugadorCerca = false;
    }
}