using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// Script responsável por controlar as opções no menu de configurações
public class MenuOp : MonoBehaviour
{
    [Header("References")]
    public Scrollbar volumeScrollbar;             // Referência ao scrollbar de volume
    public TMP_Dropdown screenModeDropdown;       // Referência ao dropdown para modo de tela

    private void Start()
    {
        // Verifica se há um volume salvo anteriormente
        if (PlayerPrefs.HasKey("Volume"))
        {
            // Converte o volume salvo (em decibéis) para valor linear e atualiza o scrollbar
            float savedVolume = PlayerPrefs.GetFloat("Volume");
            volumeScrollbar.value = Mathf.Pow(10f, savedVolume / 20f); // dB → linear

            // Aplica o volume salvo no AudioManager
            AudioManager.Instance.SetVolume(savedVolume);
        }
        else
        {
            // Se não há volume salvo, pega o volume atual do AudioManager e atualiza o scrollbar
            volumeScrollbar.value = Mathf.Pow(10f, AudioManager.Instance.GetVolume() / 20f); // dB → linear
        }

        // Define a opção inicial do dropdown com base no modo de tela atual
        switch (Screen.fullScreenMode)
        {
            case FullScreenMode.ExclusiveFullScreen:
                screenModeDropdown.value = 0; // Tela cheia exclusiva
                break;
            case FullScreenMode.Windowed:
                screenModeDropdown.value = 1; // Janela
                break;
            case FullScreenMode.FullScreenWindow:
                screenModeDropdown.value = 2; // Tela cheia em janela
                break;
        }
    }

    // Método chamado sempre que o usuário muda o volume pelo scrollbar
    public void OnVolumeChanged(float value)
    {
        // Converte o valor linear (0-1) para decibéis
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;

        // Aplica o novo volume no AudioManager
        AudioManager.Instance.SetVolume(dB);

        // Salva o volume em dB nas preferências do jogador
        PlayerPrefs.SetFloat("Volume", dB);
        PlayerPrefs.Save();
    }

    // Método chamado sempre que o usuário muda o modo de tela pelo dropdown
    public void OnScreenModeChanged(int index)
    {
        // Aplica o modo de tela correspondente ao índice selecionado
        switch (index)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            case 2:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
        }
    }

    // Método chamado quando o botão "Voltar" é pressionado
    public void BackToMainMenu()
    {
        // Carrega a cena principal (menu)
        SceneManager.LoadScene(0);
        Debug.Log("Menu");
    }
}
