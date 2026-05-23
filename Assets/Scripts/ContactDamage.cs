using UnityEngine;

public class ContactoDamage : MonoBehaviour
{
    [Header("Configuración de Contacto")]
    public float damagePorContacto = 10f;
    public float tiempoEntreDamage = 1f; // Segundos de invulnerabilidad tras tocarlo

    private float temporizador = 0f;

    private void Update()
    {
        if (temporizador > 0)
        {
            temporizador -= Time.deltaTime;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (temporizador <= 0f)
            {
                EstadisticasJugador statsJugador = collision.gameObject.GetComponent<EstadisticasJugador>();
                
                if (statsJugador != null)
                {
                    // Llamamos a la función con el nuevo nombre
                    statsJugador.RecibirDamage(damagePorContacto, transform);
                    temporizador = tiempoEntreDamage;
                }
            }
        }
    }
}