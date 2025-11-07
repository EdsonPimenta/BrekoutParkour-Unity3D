using UnityEngine; 
// Importa o namespace UnityEngine, que contém as classes essenciais para o funcionamento do Unity, 
// como MonoBehaviour, GameObject, componentes, física, etc.

public class ActivationDrone : MonoBehaviour
{
    // Declara um GameObject público chamado targetObject
    // Este objeto é onde estão os scripts do drone que queremos ativar (por exemplo, patrulha e perseguição)
    // Como é público, será possível atribuí-lo no Inspector do Unity
    public GameObject targetObject;

    // Declara uma LayerMask pública chamada playerLayer
    // Essa máscara serve para definir quais layers são consideradas "jogador" para esse script
    // Configurada no Inspector, permite identificar facilmente se o objeto que entrou no trigger é o jogador
    public LayerMask playerLayer;

    // Método chamado automaticamente pelo Unity quando outro collider entra no collider deste GameObject (se ele estiver configurado como Trigger)
    void OnTriggerEnter(Collider other)
    {
        // Aqui é verificado se o objeto que entrou no trigger pertence à layer definida como playerLayer
        // O operador bit a bit (1 << other.gameObject.layer) cria uma máscara com um bit ativo na posição da layer do objeto que entrou
        // Ao fazer a operação AND (&) com playerLayer, verificamos se essa layer está ativa na máscara playerLayer
        // Se o resultado for diferente de zero, o objeto pertence à layer do jogador
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            // Se o targetObject foi atribuído (não é nulo)
            if (targetObject != null)
            {
                // Pega o componente DronePatrol do targetObject, caso exista
                // Isso permite ativar especificamente o script de patrulha do drone
                var patrol = targetObject.GetComponent<DronePatrol>();

                // Pega o componente DroneChase do targetObject, caso exista
                // Esse é o script que faz o drone perseguir o jogador
                var chase = targetObject.GetComponent<DroneChase>();

                // Se o componente DronePatrol foi encontrado, ativa ele (habilita seu script)
                // Isso faz o drone começar a patrulhar, por exemplo
                if (patrol != null) patrol.enabled = true;

                // Se o componente DroneChase foi encontrado, ativa ele também
                // Faz o drone começar a perseguir o jogador quando apropriado
                if (chase != null) chase.enabled = true;

                // Exibe uma mensagem no console do Unity, informando que o jogador entrou na zona de ativação
                // Útil para debugar e confirmar que o código está sendo executado corretamente
                Debug.Log("Player entrou na zona de ativação (por Layer)!");
            }

            // Depois de ativar os scripts, desativa o GameObject que contém esse script
            // Isso evita que essa ativação aconteça várias vezes, já que a zona de ativação some da cena
            gameObject.SetActive(false);
        }
    }
}
