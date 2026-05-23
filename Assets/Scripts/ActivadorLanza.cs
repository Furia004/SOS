using UnityEngine;

public class ActivadorLanza : MonoBehaviour
{
    [Header("Qué tiene que caer")]
    public Rigidbody2D rbLanza;

    [Header("Suelos que APARECEN")]
    public GameObject suelo1;
    public GameObject suelo2;

    [Header("Suelo que DESAPARECE")]
    public GameObject suelo3;

    [Header("Sonido")]
    public AudioClip sonidoLanza;
    [Range(0f, 1f)] public float volumen = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (suelo1 != null) suelo1.SetActive(true);
            if (suelo2 != null) suelo2.SetActive(true);
            if (suelo3 != null) suelo3.SetActive(false);

            if (rbLanza != null)
            {
                rbLanza.bodyType = RigidbodyType2D.Dynamic;
            }

            // Sonido al activarse la trampa
            if (sonidoLanza != null)
            {
                AudioSource.PlayClipAtPoint(sonidoLanza, transform.position, volumen);
            }

            Destroy(gameObject);
        }
    }
}