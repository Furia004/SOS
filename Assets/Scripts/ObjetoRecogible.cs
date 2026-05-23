using UnityEngine;

public class ObjetoRecogible : MonoBehaviour
{
    [Header("Item Settings")]
    public string itemName; 
    
    [TextArea] 
    public string tutorialMessage; 

    [Header("Sonido")] 
    public AudioClip sonidoRecoger;
    
    [Range(0f, 1f)]
    [Tooltip("Controla el volumen del sonido (0 es silencio, 1 es el máximo)")]
    public float volumen = 1f; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Inventario inv = collision.GetComponent<Inventario>();
            if (inv != null)
            {
                inv.CollectItem(itemName);
                
                // REPRODUCIMOS EL SONIDO DIRECTO EN LA CÁMARA (2D)
                if (sonidoRecoger != null && Camera.main != null)
                {
                    Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoRecoger, volumen);
                }
                
                // Buscamos el gestor de mensajes y le pasamos nuestro texto
                GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
                if (gestor != null)
                {
                    gestor.ShowMessage(tutorialMessage);       
                }

                Destroy(gameObject);
            }
        }
    }
}