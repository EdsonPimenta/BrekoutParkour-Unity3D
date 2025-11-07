using UnityEngine;
using UnityEngine.UI; // Necessário para acessar Slider e Scrollbar
using TMPro;          // Para TextMeshPro Dropdown
using UnityEngine.SceneManagement; // Para carregar cenas

/// <summary>
/// Gerencia o menu de pausa, incluindo a ativação/desativação da UI,
/// controle do tempo do jogo, controle do cursor, volume e modo de tela.
/// </summary>
public class PauseMenuManager : MonoBehaviour
{
    [Header("Controle de Pause")]
    // Indica se o jogo está pausado. Static para ser acessível de outros scripts.
    public static bool isPaused = false;

    [Tooltip("Referência ao painel do menu de pausa")]
    public GameObject pauseMenuUI; // Objeto UI que contém todo o menu de pausa

    // Referência ao controle de volume (Scrollbar neste caso)
    public Scrollbar volumeScrollbar;

    // Dropdown para selecionar o modo de tela (fullscreen, janela, etc)
    public TMP_Dropdown screenModeDropdown;

    /// <summary>
    /// Awake é chamado quando o script é carregado,
    /// ideal para inicializar estados e buscar referências.
    /// </summary>
    private void Awake()
    {
        // Desativa o menu de pausa no início do jogo e configura o cursor e o tempo normal
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);    // Esconde o menu de pausa
            Time.timeScale = 1f;             // Tempo normal (não pausado)
            isPaused = false;                // Marca que o jogo não está pausado
            Cursor.lockState = CursorLockMode.Locked; // Trava cursor no centro da tela (modo jogo)
            Cursor.visible = false;          // Esconde cursor para o jogador
        }

        // Carrega o volume salvo, se existir, e aplica ao scrollbar e ao AudioManager
        if (PlayerPrefs.HasKey("Volume"))
        {
            // Lê volume salvo em dB
            float savedVolume = PlayerPrefs.GetFloat("Volume");
            // Converte volume de dB para valor linear (0-1) para o scrollbar
            volumeScrollbar.value = Mathf.Pow(10f, savedVolume / 20f);
            // Aplica o volume ao AudioManager
            AudioManager.Instance.SetVolume(savedVolume);
        }
        else
        {
            // Se não tiver volume salvo, usa o volume atual do AudioManager
            volumeScrollbar.value = Mathf.Pow(10f, AudioManager.Instance.GetVolume() / 20f);
        }

        // Inicializa o dropdown do modo de tela baseado na configuração atual do sistema
        switch (Screen.fullScreenMode)
        {
            case FullScreenMode.ExclusiveFullScreen:
                screenModeDropdown.value = 0; // Tela cheia exclusiva
                break;
            case FullScreenMode.Windowed:
                screenModeDropdown.value = 1; // Janela normal
                break;
            case FullScreenMode.FullScreenWindow:
                screenModeDropdown.value = 2; // Tela cheia em janela sem borda
                break;
        }
    }

    /// <summary>
    /// Update é chamado a cada frame, usado aqui para detectar tecla ESC e alternar pausa.
    /// </summary>
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // Quando pressionar ESC
        {
            if (isPaused)
            {
                Resume();  // Se estiver pausado, retoma o jogo
            }
            else
            {
                Pause();   // Se não estiver pausado, pausa o jogo
            }
        }
    }

    /// <summary>
    /// Retoma o jogo: esconde menu, despausa o tempo e trava o cursor.
    /// </summary>
    public void Resume()
    {
        pauseMenuUI.SetActive(false);      // Esconde o menu
        Time.timeScale = 1f;               // Tempo volta ao normal
        isPaused = false;                  // Marca que jogo não está pausado
        Cursor.lockState = CursorLockMode.Locked; // Trava cursor no centro da tela
        Cursor.visible = false;            // Esconde cursor
    }

    /// <summary>
    /// Pausa o jogo: mostra menu, congela tempo e libera cursor.
    /// </summary>
    void Pause()
    {
        pauseMenuUI.SetActive(true);       // Mostra o menu
        Time.timeScale = 0f;               // Congela o tempo (pausa o jogo)
        isPaused = true;                  // Marca que o jogo está pausado
        Cursor.lockState = CursorLockMode.None; // Libera o cursor para interagir
        Cursor.visible = true;             // Torna cursor visível para o jogador
    }

    /// <summary>
    /// Chamado pelo evento OnValueChanged do scrollbar de volume na UI.
    /// Ajusta o volume do jogo e salva a configuração.
    /// </summary>
    /// <param name="value">Valor do scrollbar (0.0 a 1.0)</param>
    public void OnVolumeChanged(float value)
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("AudioManager.Instance não encontrado na cena!");
            return; // Sai se não encontrar AudioManager para evitar erros
        }

        // Converte o valor linear (0-1) para decibéis (escala logarítmica)
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;

        // Aplica o volume no AudioManager
        AudioManager.Instance.SetVolume(dB);

        // Salva a configuração para manter o volume entre sessões
        PlayerPrefs.SetFloat("Volume", dB);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Função pública chamada pelo botão "Main Menu" no menu de pausa,
    /// destrói o AudioManager e carrega a cena principal (índice 0).
    /// </summary>
    public void MainMenu()
    {
        if (AudioManager.Instance != null)
        {
            Destroy(AudioManager.Instance.gameObject); // Remove objeto singleton do AudioManager
        }

        SceneManager.LoadScene(0); // Carrega a cena do menu principal (índice 0)
        Debug.Log("Menu");
    }
}
