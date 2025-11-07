using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MessageDisplay : MonoBehaviour
{
    [Header("References")]
    public Canvas MessageToPlayer;             // Ativar o canvas no início
    public TextMeshProUGUI messageText;        // Texto para mensagens comuns (temporárias)
    public TextMeshProUGUI WinOrOver;          // Texto para "GAME OVER" ou "YOU WIN"
    public TextMeshProUGUI timerRun;           // Texto do cronômetro da run
    public Image blackPanel;                   // Painel preto para efeito de fade

    [Header("Settings")]
    public float messageDuration;              // Duração da mensagem temporária na tela
    public float fadeInDuration;               // Tempo de transição (fade-in)
    public float waitAfterFade;                // Tempo de espera após o fade-in
    public float fadeOutDuration;              // Tempo de transição (fade-out)

    private Coroutine currentCoroutine;        // Referência à coroutine de mensagem temporária
    private Coroutine timerCoroutine;          // Referência à coroutine do cronômetro
    private float timerValue = 0f;             // Tempo total da run

    private bool hasEnded = false;             // Garante que Game Over e Win não se sobrepõem

    void Start()
    {
        // Ativa o canvas principal
        MessageToPlayer.enabled = true;

        // Desativa e limpa o texto de mensagem temporária
        if (messageText != null)
        {
            messageText.enabled = false;
            messageText.text = "";
        }

        // Desativa e limpa o texto de vitória/derrota
        if (WinOrOver != null)
        {
            WinOrOver.enabled = false;
            WinOrOver.text = "";
        }

        // Deixa o painel preto invisível no início
        if (blackPanel != null)
        {
            Color color = blackPanel.color;
            color.a = 0f;
            blackPanel.color = color;
            blackPanel.enabled = false;
        }

        // Inicia o cronômetro zerado e visível
        if (timerRun != null)
        {
            timerRun.enabled = true;
            timerRun.text = "00:00.0";
        }

        // Começa a contagem do tempo
        StartTimer();
    }

    // Inicia o cronômetro do jogador
    public void StartTimer()
    {
        timerValue = 0f;

        if (timerRun != null)
        {
            timerRun.enabled = true;
        }

        // Para a coroutine anterior, se existir
        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        // Inicia a coroutine do cronômetro
        timerCoroutine = StartCoroutine(TimerRoutine());
    }

    // Pausa o cronômetro da run
    public void PauseTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    // Mostra mensagem temporária e depois faz fade-out
    public void ShowMessage(string message)
    {
        Debug.Log("Mostrando mensagem na tela: " + message);

        // Para mensagem anterior se estiver ativa
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        // Inicia nova mensagem
        currentCoroutine = StartCoroutine(DisplayRoutine(message));
    }

    // Mostra tela de Game Over e pausa cronômetro
    public void ShowGameOver()
    {
        if (hasEnded) return; // Impede execução se já foi finalizado
        hasEnded = true;

        Debug.Log("Iniciando tela de GAME OVER...");
        PauseTimer();
        StartCoroutine(GameOverRoutine());
    }

    // Mostra tela de Vitória com tempo final
    public void ShowYouWin()
    {
        if (hasEnded) return; // Impede execução se já foi finalizado
        hasEnded = true;

        Debug.Log("Iniciando tela de VITÓRIA...");
        PauseTimer();
        StartCoroutine(YouWinRoutine());
    }

    // Coroutine que atualiza o cronômetro em tempo real
    private IEnumerator TimerRoutine()
    {
        while (true)
        {
            timerValue += Time.deltaTime;

            int minutes = Mathf.FloorToInt(timerValue / 60f);
            float seconds = timerValue % 60f;

            if (timerRun != null)
                timerRun.text = string.Format("{0:00}:{1:00.0}", minutes, seconds);

            yield return null;
        }
    }

    // Mostra tela de Game Over com fade-in
    private IEnumerator GameOverRoutine()
    {
        Debug.Log("GameOverRoutine iniciado");

        if (blackPanel != null)
        {
            blackPanel.enabled = true;

            // Começa com painel totalmente transparente
            Color panelColor = blackPanel.color;
            panelColor.a = 0f;
            blackPanel.color = panelColor;

            // Define e exibe o texto "GAME OVER"
            WinOrOver.text = "GAME OVER";
            WinOrOver.enabled = true;

            float t = 0f;

            // Aumenta a opacidade do painel gradualmente
            while (t < fadeInDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 1f, t / fadeInDuration);
                panelColor.a = alpha;
                blackPanel.color = panelColor;
                yield return null;
            }

            // Garante opacidade total ao final
            panelColor.a = 1f;
            blackPanel.color = panelColor;

            // Espera um tempo antes de encerrar
            yield return new WaitForSeconds(waitAfterFade);
        }
    }

    // Mostra tela de Vitória com fade-in e redireciona para menu
    private IEnumerator YouWinRoutine()
    {
        Debug.Log("YouWinRoutine iniciado");

        if (blackPanel != null)
        {
            blackPanel.enabled = true;

            // Começa com painel transparente
            Color panelColor = blackPanel.color;
            panelColor.a = 0f;
            blackPanel.color = panelColor;

            // Mostra texto com tempo final da run
            WinOrOver.text = "ESCAPE SUCCESSFUL\n\nTime: " + FormatTime(timerValue);
            WinOrOver.enabled = true;

            float t = 0f;

            // Aumenta opacidade do painel
            while (t < fadeInDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 1f, t / fadeInDuration);
                panelColor.a = alpha;
                blackPanel.color = panelColor;
                yield return null;
            }

            // Painel totalmente opaco
            panelColor.a = 1f;
            blackPanel.color = panelColor;

            // Espera tempo definido após fade
            yield return new WaitForSeconds(waitAfterFade);
            
            // Libera cursor para voltar ao menu
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Destroi objeto do AudioManager (persistente entre cenas)
            if (AudioManager.Instance != null)
            {
                Destroy(AudioManager.Instance.gameObject);
            }

            // Retorna para a cena 0 (Menu principal)
            SceneManager.LoadScene(0);
        }
    }

    // Coroutine que mostra uma mensagem temporária com fade-out gradual
    private IEnumerator DisplayRoutine(string message)
    {
        // Define e exibe mensagem
        messageText.text = message;
        messageText.enabled = true;

        // Começa com opacidade total
        Color originalColor = messageText.color;
        originalColor.a = 1f;
        messageText.color = originalColor;

        // Aguarda tempo de exibição
        yield return new WaitForSeconds(messageDuration);

        float t = 0f;

        // Reduz opacidade até desaparecer
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeOutDuration);
            Color fadedColor = messageText.color;
            fadedColor.a = alpha;
            messageText.color = fadedColor;
            yield return null;
        }

        // Desativa texto e reseta opacidade
        messageText.enabled = false;
        originalColor.a = 1f;
        messageText.color = originalColor;
    }

    // Formata o tempo final como string no formato 00:00.0
    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        float seconds = time % 60f;
        return string.Format("{0:00}:{1:00.0}", minutes, seconds);
    }
}
