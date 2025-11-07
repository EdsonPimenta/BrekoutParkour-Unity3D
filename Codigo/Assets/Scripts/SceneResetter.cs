using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneResetter : MonoBehaviour
{
    [Header("Reference")]
    public MessageDisplay messageDisplay;  // Referência ao script que exibe mensagens como Game Over

    [Header("Utils")]
    public float gameOverTime;  // Tempo de duração do fade/exibição da tela de Game Over (em segundos)
    public float pauseTime;     // Tempo adicional para pausar o jogo antes de reiniciar a cena

    // Método público para iniciar o processo de reset da cena com Game Over
    public void ResetScene()
    {
        // Inicia a coroutine que controla o fluxo de exibição do Game Over e reinício da cena
        StartCoroutine(ResetAfterGameOver());
    }

    // Coroutine que gerencia o processo de mostrar Game Over, pausar e reiniciar a cena
    private IEnumerator ResetAfterGameOver()
    {
        // Se a referência ao MessageDisplay existir, chama o método para mostrar a tela de Game Over
        if (messageDisplay != null)
            messageDisplay.ShowGameOver();

        // Aguarda o tempo definido para a duração do fade ou exibição do Game Over
        // Usa WaitForSecondsRealtime para ignorar Time.timeScale, ou seja, mesmo que o jogo esteja pausado, o tempo real é contado
        yield return new WaitForSecondsRealtime(gameOverTime);

        // Pausa o jogo definindo o Time.timeScale para zero (tempo do jogo congelado)
        Time.timeScale = 0f;

        // Espera o tempo de pausa definido, ainda usando WaitForSecondsRealtime para contar o tempo real
        yield return new WaitForSecondsRealtime(pauseTime);

        // Restaura o tempo do jogo para normal (1f)
        Time.timeScale = 1f;

        // Obtém a cena atual para recarregá-la
        Scene currentScene = SceneManager.GetActiveScene();

        // Recarrega a cena atual, efetivamente reiniciando o jogo
        SceneManager.LoadScene(currentScene.name);
    }
}
