using UnityEngine;

public class ConfigJuego : MonoBehaviour
{
    public static ConfigJuego instancia;
    public static string dificultad = "Normal";

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
}