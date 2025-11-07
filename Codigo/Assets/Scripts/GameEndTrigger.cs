using UnityEngine;
using System.Collections.Generic;

public class GameEndTrigger : MonoBehaviour
{
    [Header("References")]
    public LayerMask playerLayer;                 // Máscara de layer usada para detectar o player
    public MessageDisplay messageDisplay;         // Referência ao script que mostra a mensagem de vitória
    public List<GameObject> dronesToDisable;      // Lista manual de drones que devem ser desativados ao final do jogo

    private bool hasEnded = false;                // Controle interno para garantir que o final só aconteça uma vez

    // Evento chamado automaticamente quando algum collider entra em contato com este trigger
    private void OnTriggerEnter(Collider other)
    {
        // Se o jogo já foi finalizado, não faz nada
        if (hasEnded) return;

        // Verifica se o collider que entrou pertence à layer do player
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            // Garante que a referência ao MessageDisplay foi atribuída corretamente
            if (messageDisplay != null)
            {
                hasEnded = true; // Marca o jogo como finalizado

                messageDisplay.ShowYouWin(); // Mostra a mensagem de vitória ao jogador
                Debug.Log("Final do jogo alcançado."); // Log no console

                DisableDroneScripts(); // Desativa todos os scripts dos drones especificados

                Destroy(gameObject); // Destroi o trigger para impedir múltiplas ativações
            }
            else
            {
                Debug.LogWarning("MessageDisplay não atribuído no GameEndTrigger."); // Aviso caso falte referência
            }
        }
    }

    // Método que desativa todos os scripts dos drones e de seus filhos
    private void DisableDroneScripts()
    {
        foreach (GameObject drone in dronesToDisable)
        {
            if (drone == null) continue; // Ignora entradas nulas

            // Busca todos os scripts que herdam de MonoBehaviour dentro do drone e seus filhos (inclusive desativados)
            MonoBehaviour[] scripts = drone.GetComponentsInChildren<MonoBehaviour>(true);

            foreach (MonoBehaviour script in scripts)
            {
                script.StopAllCoroutines(); // Para todas as corrotinas desse script
                script.enabled = false;     // Desativa o script para congelar o comportamento
            }
        }

        Debug.Log("Todos os scripts dos drones e seus filhos foram desativados e corrotinas encerradas.");
    }
}
