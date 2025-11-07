using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("References")]
    private static MusicManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Mantém o objeto ao mudar de cena
        }
        else
        {
            Destroy(gameObject); // Garante que não existam duplicatas
        }
    }
}
