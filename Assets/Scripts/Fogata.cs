using UnityEngine;
using UnityEngine.Events; 

public class Fogata : MonoBehaviour
{
    [Header("Diálogo")]
    [TextArea(3, 5)] 
    public string dialogueText; 

    [Header("Recompensas")]
    public string itemToGive = "Flask"; 
    
    [Header("Eventos de Escenario")]
    [Tooltip("Pon aquí la pared invisible para desactivarla al pulsar E")]
    public UnityEvent alInteractuar; 

    private bool interactionDone = false; 
    private bool playerInRange = false;
    private GameObject playerObject;

    void Update()
    {
        // Ahora comprobamos solo si estás cerca y pulsas E (Para que puedas usarla infinitas veces)
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // --- 1. LO QUE PASA SIEMPRE QUE LA TOCAS (Curar y Guardar) ---
            if (playerObject != null)
            {
                EstadisticasJugador stats = playerObject.GetComponent<EstadisticasJugador>();
                if (stats != null) stats.InteraccionFogata(); // Cura al 100 y da 3 frascos
            }

            EstadisticasJugador.posicionCheckpoint = transform.position;
            Debug.Log("Fogata usada: Salud y frascos al máximo. Checkpoint guardado.");

            // --- 2. LO QUE PASA SOLO LA PRIMERA VEZ (Diálogo, HUD y Pared) ---
            if (!interactionDone)
            {
                interactionDone = true; 
                
                GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
                if (gestor != null) gestor.ShowMessage(dialogueText);

                HUDManager hud = FindFirstObjectByType<HUDManager>();
                if (hud != null) hud.ActivarVidaYFrascos();

                if (playerObject != null)
                {
                    Inventario inv = playerObject.GetComponent<Inventario>();
                    if (inv != null) inv.CollectItem(itemToGive);
                }

                alInteractuar.Invoke();
                Debug.Log("Primera vez en la fogata: HUD activado y pared destruida.");
            }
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
}