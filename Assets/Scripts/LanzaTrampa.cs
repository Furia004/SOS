using UnityEngine;

public class LanzaTrampa : MonoBehaviour
{
    [Header("Los suelos que van a desaparecer")]
    public GameObject suelo1;
    public GameObject suelo2;

    [Header("Sonido (2D)")] 
    public AudioClip sonidoRecogerLanza;
    [Range(0f, 1f)] public float volumenLanza = 1f;

    // Usamos OnCollision para que la lanza pueda chocar contra el suelo sin atravesarlo
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Cuando el jugador toque la lanza
        if (collision.gameObject.CompareTag("Player"))
        {
            // 1. Se la metemos en el inventario (Llamando a tu script)
            Inventario inv = collision.gameObject.GetComponent<Inventario>();
            if (inv != null)
            {
                inv.CollectItem("Spear");
            }

            // 2. Apagamos el suelo para que el jugador se caiga
            if (suelo1 != null) suelo1.SetActive(false);
            if (suelo2 != null) suelo2.SetActive(false);

            // REPRODUCCIÓN 2D
            if (sonidoRecogerLanza != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoRecogerLanza, volumenLanza);
            }

            // 3. Destruimos la lanza de la escena
            Destroy(gameObject);
        }
    }
}