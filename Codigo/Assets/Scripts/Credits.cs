using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// Script usado para controlar o botão de "Voltar ao Menu" na tela de ajuda
public class Credits : MonoBehaviour
{
    // Método público chamado quando o botão "Voltar" é pressionado
    public void BackToMainMenu()
    {
        // Carrega a cena com índice 0 (presumivelmente o menu principal)
        SceneManager.LoadScene(0);

        // Exibe no console que o menu foi carregado (apenas para depuração)
        Debug.Log("Menu");
    }
}
