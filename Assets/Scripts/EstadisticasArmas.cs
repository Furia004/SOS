using UnityEngine;

public class EstadisticasArmas : MonoBehaviour
{
    [Header("Estadísticas del Arma")]
    public float damage = 20f; 
    public bool esArmaDelBoss = true; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // CHIVATO 1: ¿La hitbox llega a tocar ALGO?
        Debug.Log("1. HITBOX ACTIVA: Ha chocado con el objeto llamado: " + collision.name);

        // 1. Si el arma es del BOSS y choca contra el JUGADOR
        if (esArmaDelBoss)
        {
            if (collision.CompareTag("Player"))
            {
                EstadisticasJugador statsJugador = collision.GetComponent<EstadisticasJugador>();
                if (statsJugador != null)
                {
                    statsJugador.RecibirDamage(damage, transform.parent);
                }
            }
        }
        // 2. Si el arma es de DON QUIJOTE (esArmaDelBoss es false) y choca contra el BOSS
        else 
        {
            // CHIVATO 2: El script sabe que es el arma del jugador. ¿Detecta la etiqueta 'Boss'?
            if (collision.CompareTag("Boss"))
            {
                Debug.Log("2. ETIQUETA DETECTADA: El objeto tiene el Tag 'Boss'. Buscando el script BossIA...");

                // Buscamos el script en el objeto o en sus padres por si acaso
                BossIA boss = collision.GetComponent<BossIA>();
                if (boss == null)
                {
                    boss = collision.GetComponentInParent<BossIA>();
                }

                if (boss != null)
                {
                    // CHIVATO 3: ¡Todo correcto! Se envía el daño
                    Debug.Log("3. SCRIPT ENCONTRADO: Enviando " + (int)damage + " de daño al Boss.");
                    boss.RecibirDamage((int)damage);
                }
                else
                {
                    // CHIVATO ERROR: Encontró el objeto, pero no tiene el script BossIA
                    Debug.LogError("¡ERROR! El objeto tiene el Tag 'Boss' pero NO se encuentra el script BossIA por ningún lado.");
                }
            }
            else
            {
                // CHIVATO 4: Toca algo que no es el Boss (el suelo, un muro, etc.)
                Debug.Log("4. IMPACTO FALLIDO: Ha chocado con " + collision.name + " pero no tiene el Tag 'Boss' (Su Tag actual es: " + collision.tag + ")");
            }
        }
    }
}