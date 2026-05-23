using UnityEngine;

public class PuertaInteractuable : MonoBehaviour
{
    [Header("Animación")]
    public Animator anim;

    [Header("Sonido")]
    public AudioClip sonidoAbrir;
    [Range(0f, 1f)] public float volumenAbrir = 1f;

    [Header("Requisito")]
    [Tooltip("Pon 'None' si no necesita llave, 'Key' si necesita la llave")]
    public string itemRequerido = "Key";

    private bool jugadorCerca = false;
    private Inventario inventarioJugador;

    void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            if (TieneElItem())
            {
                if (sonidoAbrir != null && Camera.main != null)
                {
                    Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoAbrir, volumenAbrir);
                }

                if (anim != null) anim.SetTrigger("Abrir");

                Collider2D col = GetComponent<Collider2D>();
                if (col != null) col.enabled = false;

                this.enabled = false;
            }
            else
            {
                Debug.Log("Necesitas la llave para abrir esta puerta.");
            }
        }
    }

    private bool TieneElItem()
    {
        if (inventarioJugador == null) return false;
        if (itemRequerido == "None") return true;
        if (itemRequerido == "Key" && inventarioJugador.hasKey) return true;
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            inventarioJugador = collision.GetComponent<Inventario>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            inventarioJugador = null;
        }
    }
}