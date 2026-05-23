using UnityEngine;

public class GestorMusica : MonoBehaviour
{
    // Esta variable estática nos permite llamarlo desde el Boss sin tener que arrastrar nada
    public static GestorMusica instancia;

    [Header("Música del Nivel (Normal)")]
    public AudioClip musicaFondo;
    [Range(0f, 1f)] public float volumenFondo = 0.5f;

    private AudioSource altavoz;

    void Awake()
    {
        // Si no hay otro gestor de música, este se asigna como el jefe
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Creamos el altavoz
        altavoz = gameObject.AddComponent<AudioSource>();
        altavoz.spatialBlend = 0f; // 2D
        altavoz.loop = true; // Que la música se repita
        altavoz.clip = musicaFondo;
        altavoz.volume = volumenFondo;
        altavoz.playOnAwake = false;
    }

    void Start()
    {
        // Al empezar el juego, suena la música normal
        if (altavoz.clip != null) altavoz.Play();
    }

    public void PausarMusica()
    {
        if (altavoz != null && altavoz.isPlaying) altavoz.Pause();
    }

    public void ReanudarMusica()
    {
        if (altavoz != null && !altavoz.isPlaying) altavoz.Play();
    }
}