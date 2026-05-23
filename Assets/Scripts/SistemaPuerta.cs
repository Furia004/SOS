using UnityEngine;
using UnityEngine.Events; // Para hacerlo universal como el Parry

public class SistemaPuerta : MonoBehaviour
{
    [Header("Door Settings")]
    [Tooltip("Escribe 'Key' para esta puerta. Pon 'None' si está abierta por defecto.")]
    public string requiredItem = "Key"; 

    [Header("What happens when opened?")]
    public UnityEvent onDoorOpen; 

    private bool playerInRange = false;
    private Inventario playerInventory;

    void Update()
    {
        // Si el jugador está cerca y pulsa la tecla 'E' para interactuar
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (HasRequiredItem())
            {
                Debug.Log("¡Puerta abierta!");
                onDoorOpen.Invoke(); // Ejecuta lo que pongas en el Inspector
            }
            else
            {
                Debug.Log("La puerta está cerrada. Necesitas: " + requiredItem);
                // Opcional: Aquí podríamos lanzar un mensaje en pantalla diciendo "Cerrada con llave"
            }
        }
    }

    private bool HasRequiredItem()
    {
        if (playerInventory == null) return false;

        if (requiredItem == "None") return true;
        if (requiredItem == "Key" && playerInventory.hasKey) return true;
        // Si más adelante añades otra llave, la pones aquí

        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            playerInventory = collision.GetComponent<Inventario>(); 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            playerInventory = null;
        }
    }
}