using UnityEngine;
using UnityEngine.SceneManagement;

// Script que controla os botões do menu principal do jogo
public class Menu : MonoBehaviour
{
    // Chamado automaticamente ao iniciar a cena
    private void Start()
    {
        // Verifica se o AudioManager foi corretamente instanciado
        if (AudioManager.Instance != null)
        {
            // Se houver volume salvo no PlayerPrefs, aplica esse volume
            if (PlayerPrefs.HasKey("Volume"))
            {
                float savedVolume = PlayerPrefs.GetFloat("Volume");
                AudioManager.Instance.SetVolume(savedVolume); // Aplica o volume salvo
            }
            else
            {
                AudioManager.Instance.InitializeAudio(); // Inicializa o áudio com volume padrão
            }
        }

        // Garante que o jogo entre em tela cheia no modo exclusivo
        Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true); // Usa resolução atual do monitor
    }

    // Método chamado quando o botão "Play" é pressionado
    public void Play()
    {
        // Destroi o objeto do AudioManager para evitar duplicatas ao carregar a próxima cena
        if (AudioManager.Instance != null)
        {
            Destroy(AudioManager.Instance.gameObject);
        }

        // Carrega a cena de índice 2 (jogo principal)
        SceneManager.LoadScene(2);
        Debug.Log("Play");
    }

    // Método chamado quando o botão "Options" é pressionado
    public void Options()
    {
        // Carrega a cena de opções (índice 1)
        SceneManager.LoadScene(1);
        Debug.Log("Options");
    }

    // Método chamado quando o botão "Help" é pressionado
    public void Help()
    {
        // Carrega a cena de ajuda (índice 4)
        SceneManager.LoadScene(4);
        Debug.Log("Help");
    }

    // Método chamado quando o botão "Credits" é pressionado
    public void Credits()
    {
        SceneManager.LoadScene(5);
        Debug.Log("Credits");
    }

    // Método chamado quando o botão "Quit" é pressionado
    public void Quit()
    {
        // Encerra a aplicação (funciona apenas em build, não no editor)
        Application.Quit();
        Debug.Log("Quit");
    }


}
