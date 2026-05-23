using UnityEngine;

public class ActivadorBoss : MonoBehaviour
{
    [Header("Referencias (Arrastra aquí)")]
    public BossIA scriptBoss;           // El componente del Boss que se va a despertar
    public GameObject barraVidaBoss;    // El objeto 'BarraVidaBoss' de tu Canvas

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si Don Quijote cruza la línea/bloque invisible
        if (collision.CompareTag("Player"))
        {
            // 1. Despertamos al Boss (su Update empezará a funcionar)
            if (scriptBoss != null)
            {
                scriptBoss.estaActivo = true;
                Debug.Log("¡Boss activado! Que empiece el combate.");
            }

            // 2. Encendemos la barra de vida gigante del Boss en el Canvas
            if (barraVidaBoss != null)
            {
                barraVidaBoss.SetActive(true);
            }

            // 3. Destruimos esta caja invisible para que no vuelva a saltar el código
            Destroy(gameObject);
        }
    }
}