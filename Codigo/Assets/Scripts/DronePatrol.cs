using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Exige que o componente VoxelMapper esteja presente no mesmo GameObject
[RequireComponent(typeof(VoxelMapper))]
public class DronePatrol : MonoBehaviour
{
    // Referência ao componente que gerencia o grid local de voxels
    private VoxelMapper voxelGrid;
    // Guarda a posição base atual do drone para movimentação
    private Vector3 basePos;

    [Header("Utils")]
    // Velocidade de movimento do drone durante a patrulha
    public float moveSpeed;
    // Tempo que o drone espera parado ao chegar ao destino
    public float waitTime;
    // Distância mínima para considerar que o drone "chegou" ao destino (em termos quadrados para otimização)
    public float arrivalThreshold = 0.1f;

    // Lista reutilizável para armazenar posições livres (sem obstáculos)
    // Reusar para evitar alocações desnecessárias e melhorar performance
    private List<Vector3> freePositions = new List<Vector3>();

    void Start()
    {
        // Obtém a referência para o componente VoxelMapper anexado ao GameObject
        voxelGrid = GetComponent<VoxelMapper>();
        // Começa o comportamento de patrulha
        StartPatrol();
    }

    // Método público para parar a patrulha (para o coroutine)
    public void StopPatrol()
    {
        // Para todos os coroutines ativos neste componente, interrompendo a patrulha
        StopAllCoroutines();
    }

    // Método público para iniciar (ou reiniciar) a patrulha
    public void StartPatrol()
    {
        // Para quaisquer coroutines ativos antes de começar um novo loop
        StopAllCoroutines();
        // Inicia o coroutine principal que controla a patrulha contínua
        StartCoroutine(PatrolLoop());
    }

    // Coroutine que controla o loop contínuo de patrulha do drone
    private IEnumerator PatrolLoop()
    {
        // Loop infinito: o drone patrulha indefinidamente até ser parado
        while (true)
        {
            // Gera ou atualiza o grid local de voxels ao redor do drone
            voxelGrid.GenerateLocalGrid();
            // Atualiza a posição base para a posição atual do drone (ponto de partida)
            basePos = transform.position;

            // Tenta obter uma posição aleatória livre dentro do grid para se mover
            Vector3? nextTarget = GetRandomFreeVoxel();

            // Se encontrou uma posição válida (não nula)
            if (nextTarget.HasValue)
            {
                Vector3 target = nextTarget.Value;

                // Enquanto o drone não chegou perto do destino (distância maior que o threshold)
                // Utiliza sqrMagnitude para evitar o custo da raiz quadrada
                while ((basePos = transform.position) != null &&
                       (basePos - target).sqrMagnitude > arrivalThreshold * arrivalThreshold)
                {
                    // Move o drone em direção ao target com velocidade ajustada pelo deltaTime
                    transform.position = Vector3.MoveTowards(basePos, target, moveSpeed * Time.deltaTime);
                    // Espera até o próximo frame para continuar o movimento (suaviza a movimentação)
                    yield return null;
                }
                // Após chegar no destino, espera um tempo definido para "pausar" a patrulha
                yield return new WaitForSeconds(waitTime);
            }
            else
            {
                // Caso não tenha encontrado nenhuma posição livre no grid
                // Espera 1 segundo antes de tentar novamente, evitando loop pesado
                yield return new WaitForSeconds(1f);
            }
        }
    }

    // Método para buscar uma posição aleatória livre (sem obstáculos) no grid local
    private Vector3? GetRandomFreeVoxel()
    {
        // Limpa a lista de posições livres para reutilizar
        freePositions.Clear();

        // Obtém as dimensões do grid local em cada eixo
        int sx = voxelGrid.localGrid.GetLength(0);
        int sy = voxelGrid.localGrid.GetLength(1);
        int sz = voxelGrid.localGrid.GetLength(2);

        // Raio do grid em número de voxels (centralizado no drone)
        Vector3Int radius = voxelGrid.gridRadius;

        // Calcula o espaçamento entre voxels considerando tamanho e espaçamento adicional
        float step = voxelGrid.voxelSize + voxelGrid.voxelSpacing;

        // Origem do grid é a posição atual do drone
        Vector3 origin = transform.position;

        // Percorre todas as posições no grid local (x, y, z)
        for (int x = 0; x < sx; x++)
        {
            // Calcula o offset em X em relação ao centro do grid (drone)
            float offsetX = (x - radius.x) * step;
            for (int y = 0; y < sy; y++)
            {
                // Offset em Y
                float offsetY = (y - radius.y) * step;
                for (int z = 0; z < sz; z++)
                {
                    // Verifica se o voxel está ocupado no grid local (diferente de zero)
                    // Se sim, pula para o próximo voxel (não livre)
                    if (voxelGrid.localGrid[x, y, z] != 0) continue;

                    // Offset em Z
                    float offsetZ = (z - radius.z) * step;

                    // Converte a posição do voxel para coordenadas mundiais
                    Vector3 worldPos = origin + new Vector3(offsetX, offsetY, offsetZ);

                    // Verifica se existe algum obstáculo entre a origem e essa posição usando CheckCapsule
                    // O raio da cápsula é igual ao voxelSize, para verificar colisores nas camadas definidas
                    if (!Physics.CheckCapsule(
                        origin + Vector3.up * voxelGrid.voxelSize,    // Ponto superior da cápsula (origem elevada)
                        worldPos + Vector3.up * voxelGrid.voxelSize,  // Ponto superior da cápsula (destino elevado)
                        voxelGrid.voxelSize,                           // Raio da cápsula
                        voxelGrid.obstacleLayers))                     // Máscara de camadas para obstáculos
                    {
                        // Se não há obstáculos na cápsula, essa posição é livre, adiciona na lista
                        freePositions.Add(worldPos);
                    }
                }
            }
        }

        // Se não encontrou nenhuma posição livre, retorna null
        if (freePositions.Count == 0)
            return null;

        // Retorna uma posição aleatória da lista de posições livres
        return freePositions[Random.Range(0, freePositions.Count)];
    }
}
