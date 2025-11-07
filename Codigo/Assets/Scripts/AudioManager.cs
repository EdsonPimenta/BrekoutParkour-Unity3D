using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Header("References")]

    // Instância estática única do AudioManager (Singleton)
    public static AudioManager Instance;

    // Referência ao AudioMixer do Unity para controlar volumes e mixagem
    public AudioMixer audioMixer;

    // Armazena o volume atual aplicado no mixer
    private float actualVolume;

    private void Awake()
    {
        // Verifica se já existe uma instância do AudioManager
        if (Instance == null)
        {
            // Se não existir, define essa como a instância única
            Instance = this;

            // Garante que esse objeto não seja destruído ao trocar de cena
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Se já existir outra instância, destrói essa para evitar duplicação
            Destroy(gameObject);
        }

        // Verifica se existe um volume salvo nas configurações do jogador (PlayerPrefs)
        if (PlayerPrefs.HasKey("Volume"))
        {
            // Recupera o volume salvo
            actualVolume = PlayerPrefs.GetFloat("Volume");

            // Aplica o volume salvo ao AudioMixer (parâmetro chamado "MasterVolume")
            audioMixer.SetFloat("MasterVolume", actualVolume);
        }
        else
        {
            // Se não existir volume salvo, inicializa com valor padrão
            InitializeAudio();
        }
    }

    // Inicializa o volume do áudio com um valor padrão (exemplo: -20 dB)
    public void InitializeAudio()
    {
        actualVolume = -20f;

        // Aplica o volume padrão no AudioMixer
        audioMixer.SetFloat("MasterVolume", actualVolume);
    }

    // Define o volume atual e atualiza o AudioMixer
    public void SetVolume(float volume)
    {
        actualVolume = volume;

        // Aplica o volume recebido ao parâmetro "MasterVolume"
        audioMixer.SetFloat("MasterVolume", actualVolume);
    }

    // Retorna o volume atual armazenado
    public float GetVolume()
    {
        return actualVolume;
    }
}
