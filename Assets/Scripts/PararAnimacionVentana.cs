using UnityEngine;

public class PararAnimacionVentana : MonoBehaviour
{
    [Header("Referencias de SpriteVentana")]
    public Animator animatorVentana;           // El Animator de la otra ventana
    public SpriteRenderer spriteRendererVentana; // El SpriteRenderer de la otra ventana
    public Sprite spriteEstatico;              // El dibujo fijo que quieres dejar

    private void OnDisable()
    {
        // 1. Apagamos el Animator para que no siga pisando el dibujo
        if (animatorVentana != null)
        {
            animatorVentana.enabled = false;
        }

        // 2. Le clavamos el sprite estático que tú elijas
        if (spriteRendererVentana != null && spriteEstatico != null)
        {
            spriteRendererVentana.sprite = spriteEstatico;
        }
    }
}