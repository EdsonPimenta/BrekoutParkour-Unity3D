using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Este componente exige que o objeto também tenha um DronePatrol
// Isso garante que o componente de patrulha estará presente no mesmo objeto
[RequireComponent(typeof(DronePatrol))]
public class DroneChase : MonoBehaviour
{
    [Header("Referência")]
    public Transform player;             // Referência ao Transform do jogador (posição a ser perseguida)
    public VoxelMapper voxelGrid;        // Referência ao sistema de navegação baseado em voxels
    private DronePatrol patrolScript;    // Armazena o script de patrulha para ser ativado/desativado

    [Header("Utilidades")]
    public float chaseSpeed;             // Velocidade de movimento do drone durante a perseguição
    public float verifyCanChaseTime;     // Intervalo de tempo entre verificações de distância ao jogador
    public float detectionRadius;        // Raio de detecção: se o jogador entrar nesse raio, o drone começa a persegui-lo

    private bool chasing = false;        // Indica se o drone está perseguindo atualmente
    private Coroutine updatePathRoutine; // Corrotina responsável por recalcular o caminho
    private Coroutine followPathRoutine; // Corrotina responsável por seguir o caminho

    private List<Vector3> path = new List<Vector3>(); // Lista com os pontos no mundo que formam o caminho até o jogador
    private int currentPathIndex = 0;                 // Índice do ponto atual que o drone está seguindo

    void Start()
    {
        // Obtém o componente DronePatrol presente no mesmo objeto
        patrolScript = GetComponent<DronePatrol>();

        // Inicia a verificação contínua da distância entre o drone e o jogador
        StartCoroutine(CheckPlayerDistanceRoutine());
    }

    // Corrotina que verifica se o jogador está próximo o suficiente para iniciar ou parar a perseguição
    IEnumerator CheckPlayerDistanceRoutine()
    {
        // Cria um tempo de espera reaproveitável entre as verificações
        WaitForSeconds wait = new WaitForSeconds(verifyCanChaseTime);

        while (true) // Loop contínuo (infinito) enquanto o objeto estiver ativo
        {
            // Calcula a distância ao quadrado (evita custo do Mathf.Sqrt)
            float distanceSqr = (transform.position - player.position).sqrMagnitude;

            // Se o jogador está dentro do raio de detecção
            if (distanceSqr <= detectionRadius * detectionRadius)
            {
                if (!chasing) // Se ainda não está perseguindo
                {
                    chasing = true; // Marca como perseguindo
                    patrolScript.StopPatrol(); // Para o comportamento de patrulha

                    // Para corrotinas antigas, se existirem
                    if (updatePathRoutine != null)
                        StopCoroutine(updatePathRoutine);
                    if (followPathRoutine != null)
                        StopCoroutine(followPathRoutine);

                    // Inicia as corrotinas de perseguição
                    updatePathRoutine = StartCoroutine(UpdatePathRoutine());
                    followPathRoutine = StartCoroutine(FollowPathRoutine());
                }
            }
            else // Jogador fora do raio
            {
                if (chasing) // Se estava perseguindo
                {
                    chasing = false; // Para de perseguir

                    // Para corrotinas relacionadas à perseguição
                    if (updatePathRoutine != null)
                        StopCoroutine(updatePathRoutine);
                    if (followPathRoutine != null)
                        StopCoroutine(followPathRoutine);

                    patrolScript.StartPatrol(); // Retorna ao comportamento de patrulha
                }
            }

            yield return wait; // Aguarda até a próxima verificação
        }
    }

    // Corrotina que recalcula o caminho até o jogador em intervalos curtos
    IEnumerator UpdatePathRoutine()
    {
        // Espera mais frequente que a verificação de raio para resposta mais rápida
        WaitForSeconds waitHalf = new WaitForSeconds(verifyCanChaseTime * 0.25f);

        while (chasing) // Executa enquanto estiver perseguindo
        {
            // Atualiza os voxels próximos do drone
            voxelGrid.GenerateLocalGrid();

            // Converte a posição atual do drone para índice de voxel
            Vector3Int droneVoxel = voxelGrid.WorldToVoxelIndex(transform.position);

            // Converte a posição do jogador para o voxel mais próximo que esteja livre
            Vector3Int playerVoxel = voxelGrid.GetNearestFreeVoxelFromWorld(player.position);

            // Executa o algoritmo A* para encontrar o caminho entre os voxels
            List<Vector3Int> voxelPath = AStar.FindPath(droneVoxel, playerVoxel, voxelGrid.GetNeighbors);

            // Se encontrou um caminho válido
            if (voxelPath != null && voxelPath.Count > 0)
            {
                path.Clear(); // Limpa caminho anterior

                // Converte cada voxel do caminho em posição do mundo e adiciona à lista
                foreach (var voxel in voxelPath)
                    path.Add(voxelGrid.VoxelIndexToWorld(voxel));

                currentPathIndex = 0; // Reinicia do primeiro ponto do novo caminho
            }
            else
            {
                // Se não encontrou caminho, limpa a rota atual e mostra aviso
                path.Clear();
                Debug.LogWarning("Caminho até o player não encontrado. Pausando tentativas temporariamente.");
                yield return 1f; // Espera mais antes de tentar de novo
            }

            yield return waitHalf; // Aguarda antes de atualizar o caminho novamente
        }
    }

    // Corrotina responsável por mover o drone ao longo do caminho atual
    IEnumerator FollowPathRoutine()
    {
        float arriveThresholdSqr = 0.01f; // Distância mínima (ao quadrado) para considerar que chegou ao ponto

        while (chasing) // Executa enquanto estiver perseguindo
        {
            // Se não tem caminho ou já terminou todos os pontos
            if (path.Count == 0 || currentPathIndex >= path.Count)
            {
                yield return null; // Espera o próximo frame e continua
                continue;
            }

            // Ponto atual no caminho que o drone está se movendo em direção
            Vector3 targetPos = path[currentPathIndex];

            // Enquanto o drone estiver longe do ponto e ainda estiver perseguindo
            while ((transform.position - targetPos).sqrMagnitude > arriveThresholdSqr && chasing)
            {
                // Move o drone suavemente em direção ao ponto atual do caminho
                transform.position = Vector3.MoveTowards(transform.position, targetPos, chaseSpeed * Time.deltaTime);
                yield return null; // Espera o próximo frame
            }

            currentPathIndex++; // Passa para o próximo ponto no caminho
            yield return null;
        }
    }

    // Método de debug visual — desenha elementos na cena visíveis apenas no editor
    void OnDrawGizmosSelected()
    {
        // Desenha uma esfera vermelha representando o raio de detecção
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        // Se houver caminho atual, desenha linhas entre os pontos
        if (path != null && path.Count > 0)
        {
            Gizmos.color = Color.cyan;
            for (int i = currentPathIndex; i < path.Count - 1; i++)
            {
                Gizmos.DrawLine(path[i], path[i + 1]);
            }
        }
    }
}
