using UnityEngine;

public class EventoInicial : MonoBehaviour
{
    [Header("Cell Elements")]
    public GameObject closedWindow;
    public GameObject openWindow;
    public Rigidbody2D branchRB;
    public Rigidbody2D keyRB;

    [Header("Explosion Force")]
    public float sideForce = 1f; // Fuerza hacia los lados
    public float upForce = 0f;   // Fuerza hacia arriba (para que hagan una curva)

    private bool eventTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !eventTriggered)
        {
            TriggerStorm();
            eventTriggered = true;
        }
    }

    void TriggerStorm()
    {
        // 1. Cambiamos la ventana
        if(closedWindow) closedWindow.SetActive(false);
        if(openWindow) openWindow.SetActive(true);

        // 2. Despertamos los objetos (¡AQUÍ LOS ACTIVAMOS PRIMERO!)
        if(branchRB) 
        {
            branchRB.gameObject.SetActive(true); // <--- Enciende la rama
            branchRB.bodyType = RigidbodyType2D.Dynamic;
            // Empujamos la rama: Izquierda (-sideForce) y Arriba (upForce)
            branchRB.AddForce(new Vector2(-sideForce, upForce), ForceMode2D.Impulse);
        }

        if(keyRB) 
        {
            keyRB.gameObject.SetActive(true); // <--- Enciende la llave
            keyRB.bodyType = RigidbodyType2D.Dynamic;
            // Empujamos la llave: Derecha (sideForce) y Arriba (upForce)
            keyRB.AddForce(new Vector2(sideForce, upForce), ForceMode2D.Impulse);
        }

        Debug.Log("Storm event triggered! Items popped out.");
    }
}