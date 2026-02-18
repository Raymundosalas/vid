using UnityEngine;

public class GameLoop : MonoBehaviour
{
    public bool gameRunning = true;

    void Start()
    {
        InicializarJuego();
    }

    void Update()
    {
        if (gameRunning)
        {
            ProcesarEntrada();
            ActualizarLogica();
            Renderizar();
        }
    }

    void InicializarJuego()
    {
        Debug.Log("Juego iniciado");
    }

    void ProcesarEntrada()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameRunning = false;
            Debug.Log("Juego en pausa");
        }
    }

    void ActualizarLogica()
    {
        // Aquí irá la lógica del juego
    }

    void Renderizar()
    {
        // Aquí se actualizan animaciones o UI si es necesario
    }
}
