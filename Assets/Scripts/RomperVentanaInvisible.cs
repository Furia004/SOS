using UnityEngine;

public class TuNombreDeScript : MonoBehaviour // <--- IMPORTANTE: Pon aquí el nombre exacto de tu archivo
{
    public SpriteRenderer dibujoAparte; 
    public Sprite spriteRoto;

    private void OnDisable()
    {
        // Esto se ejecuta solo y al instante cuando el componente se desactiva
        if (dibujoAparte != null && spriteRoto != null) 
        {
            dibujoAparte.sprite = spriteRoto;
        }
    }
}