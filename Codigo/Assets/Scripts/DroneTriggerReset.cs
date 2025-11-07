using UnityEngine;

public class DroneTriggerReset : MonoBehaviour
{
    [Header("References")]
    // Referência ao componente responsável por resetar a cena
    public SceneResetter resetter;

    // Máscara de camada (LayerMask) para identificar a camada do player
    // Deve ser configurada no Inspector para apontar para a Layer usada pelo player
    public LayerMask playerLayer;

    private bool alreadyTriggered = false;

    // Evento chamado automaticamente pelo Unity quando outro collider entra no trigger deste objeto
    private void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered || !enabled)
            return; // Evita múltiplas ativações

        // Verifica se o objeto que entrou no trigger está na camada configurada como playerLayer
        // ((1 << other.gameObject.layer) & playerLayer) != 0
        // 1 << layer converte a layer do objeto em um bit único na máscara,
        // & playerLayer verifica se esse bit está presente na máscara configurada,
        // se diferente de zero, significa que o objeto está na camada desejada.
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            // Se a referência para o resetter está atribuída (não nula)
            if (resetter != null)
            {
                Debug.Log("Reset de cena");
                alreadyTriggered = true; // Marca que já foi chamado
                // Chama o método para resetar a cena
                resetter.ResetScene();
            }
            else
            {
                // Caso o resetter não tenha sido configurado, exibe um aviso no console
                Debug.LogWarning("SceneResetter não atribuído no DroneTriggerReset ou foi desativado");
            }
        }
    }
}
