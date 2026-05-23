using UnityEngine;
using UnityEngine.Events; // ¡Magia para hacerlo universal!

public class SistemaParry : MonoBehaviour
{
    [Header("Parry Requirements")]
    [Tooltip("Escribe 'Branch' para la ventana, 'Spear' para más adelante, o 'None' si no necesita arma")]
    public string requiredItem = "Branch"; 

    [Header("What happens on Parry?")]
    public UnityEvent onParrySuccess; // Aquí conectaremos la destrucción de la ventana o lo que sea

    private bool playerInRange = false;
    private Inventario playerInventory;

    void Update()
    {
        // Si el jugador está cerca y pulsa J
        if (playerInRange && Input.GetKeyDown(KeyCode.J))
        {
            if (HasRequiredItem())
            {
                Debug.Log("¡Parry successful on " + gameObject.name + "!");
                
                // Ejecuta TODO lo que le pongamos en el Inspector de Unity
                onParrySuccess.Invoke(); 
            }
            else
            {
                Debug.Log("You don't have the required item: " + requiredItem);
            }
        }
    }

    // Comprueba si tienes el arma correcta en tu inventario
    private bool HasRequiredItem()
    {
        if (playerInventory == null) return false;

        if (requiredItem == "None") return true;
        if (requiredItem == "Branch" && playerInventory.hasBranch) return true;
        if (requiredItem == "Spear" && playerInventory.hasSpear) return true;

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