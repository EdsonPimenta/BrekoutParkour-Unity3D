using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways] // Faz o script rodar no editor e em tempo de execução
public class VoxelMapper : MonoBehaviour
{
    [Header("References")]
    public LayerMask obstacleLayers; // Máscara para definir quais layers são considerados obstáculos na física

    [Header("Utils")]
    public Vector3Int gridRadius; // Raio do grid em voxels para cada eixo (x, y, z). Exemplo: (2,2,2) gera um grid 5x5x5 voxels
    public float voxelSize;       // Tamanho de cada voxel (comprimento de uma aresta do cubo)
    public float voxelSpacing;    // Espaço entre voxels (distância extra entre eles)
    public bool showGizmos = true; // Controla se os gizmos (visualização dos voxels) serão desenhados na cena

    [HideInInspector]
    public int[,,] localGrid;    // Grade 3D que guarda o estado dos voxels (0 = livre, 1 = bloqueado)
    private Vector3 lastPosition; // Guarda a última posição do objeto para saber se o grid precisa ser atualizado

    void OnEnable()
    {
        GenerateLocalGrid();       // Gera o grid ao ativar o script
        lastPosition = transform.position; // Atualiza a última posição
    }

    void OnValidate()
    {
        // Método chamado no editor quando alguma variável é alterada (ex: voxelSize, gridRadius)
        GenerateLocalGrid();       // Regenera o grid para refletir alterações
        lastPosition = transform.position; // Atualiza a última posição
    }

    public void GenerateLocalGrid()
    {
        // Calcula o tamanho total do grid somando o dobro do raio + 1
        // Exemplo: gridRadius = (2,2,2) -> size = (5,5,5)
        Vector3Int size = gridRadius * 2 + Vector3Int.one;
        
        // Inicializa a matriz 3D localGrid com as dimensões calculadas
        localGrid = new int[size.x, size.y, size.z];
        
        // Passo entre voxels = tamanho do voxel + espaçamento
        float step = voxelSize + voxelSpacing;
        
        // Meia extensão do voxel para a checagem de colisão (levar em conta o tamanho do voxel + uma pequena margem 0.01)
        Vector3 halfExtents = Vector3.one * (voxelSize / 2f + 0.01f);
        
        // Posição base do centro do grid (posição do objeto)
        Vector3 basePos = transform.position;

        // Loop para percorrer todos os voxels em X do grid, indo de -gridRadius até +gridRadius
        for (int x = -gridRadius.x; x <= gridRadius.x; x++)
        {
            // Índice positivo para acessar a matriz localGrid (vai de 0 até size.x-1)
            int xi = x + gridRadius.x;
            // Calcula posição X do centro do voxel atual: base + deslocamento * passo
            float posX = basePos.x + x * step;

            for (int y = -gridRadius.y; y <= gridRadius.y; y++)
            {
                int yi = y + gridRadius.y;
                float posY = basePos.y + y * step;

                for (int z = -gridRadius.z; z <= gridRadius.z; z++)
                {
                    int zi = z + gridRadius.z;
                    float posZ = basePos.z + z * step;

                    // Centro do voxel atual no mundo
                    Vector3 voxelCenter = new Vector3(posX, posY, posZ);
                    
                    // Verifica colisão com obstáculos usando CheckBox:
                    // Passa centro, meia extensão do voxel, rotação (nenhuma), e camada de obstáculos
                    bool isBlocked = Physics.CheckBox(voxelCenter, halfExtents, Quaternion.identity, obstacleLayers);
                    
                    // Marca voxel como 1 se bloqueado, 0 se livre
                    localGrid[xi, yi, zi] = isBlocked ? 1 : 0;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        // Não desenha nada se não estiver habilitado ou o grid não existir
        if (!showGizmos || localGrid == null) return;

        float step = voxelSize + voxelSpacing;
        Vector3 basePos = transform.position;
        Vector3Int size = gridRadius * 2 + Vector3Int.one;

        // Percorre todos os voxels para desenhar gizmos (caixinhas)
        for (int x = 0; x < size.x; x++)
        {
            // Calcula posição X do voxel na cena para o gizmo
            float posX = basePos.x + (x - gridRadius.x) * step;
            for (int y = 0; y < size.y; y++)
            {
                float posY = basePos.y + (y - gridRadius.y) * step;
                for (int z = 0; z < size.z; z++)
                {
                    float posZ = basePos.z + (z - gridRadius.z) * step;
                    Vector3 voxelPos = new Vector3(posX, posY, posZ);

                    // Se o voxel estiver bloqueado pinta vermelho, se livre pinta verde
                    Gizmos.color = localGrid[x, y, z] == 1 ? Color.red : Color.green;

                    // Desenha cubo wireframe com tamanho do voxel
                    Gizmos.DrawWireCube(voxelPos, Vector3.one * voxelSize);
                }
            }
        }
    }

    // Retorna lista de posições no mundo dos voxels livres (valor 0 na matriz)
    public List<Vector3> GetFreeVoxelWorldPositions()
    {
        List<Vector3> positions = new List<Vector3>();
        float step = voxelSize + voxelSpacing;
        Vector3 basePos = transform.position;

        // Pega tamanho da matriz em cada dimensão
        int sx = localGrid.GetLength(0);
        int sy = localGrid.GetLength(1);
        int sz = localGrid.GetLength(2);

        // Percorre toda matriz localGrid
        for (int x = 0; x < sx; x++)
        {
            // Calcula deslocamento para posição X no mundo considerando raio e passo
            float offsetX = (x - gridRadius.x) * step;
            for (int y = 0; y < sy; y++)
            {
                float offsetY = (y - gridRadius.y) * step;
                for (int z = 0; z < sz; z++)
                {
                    // Se voxel estiver livre (0), adiciona sua posição no mundo na lista
                    if (localGrid[x, y, z] == 0)
                    {
                        float offsetZ = (z - gridRadius.z) * step;
                        positions.Add(basePos + new Vector3(offsetX, offsetY, offsetZ));
                    }
                }
            }
        }

        return positions; // Retorna todas posições de voxels livres no mundo
    }

    // Converte posição no mundo para índice do voxel na matriz
    public Vector3Int WorldToVoxelIndex(Vector3 worldPos)
    {
        float step = voxelSize + voxelSpacing;
        // Calcula posição relativa ao centro do grid
        Vector3 localPos = worldPos - transform.position;

        // Divide pela distância entre voxels para obter índice aproximado
        // Usa RoundToInt para arredondar para o voxel mais próximo
        // Soma gridRadius para converter índice relativo (-radius..+radius) para índice da matriz (0..size-1)
        int x = Mathf.RoundToInt(localPos.x / step) + gridRadius.x;
        int y = Mathf.RoundToInt(localPos.y / step) + gridRadius.y;
        int z = Mathf.RoundToInt(localPos.z / step) + gridRadius.z;

        // Retorna índice do voxel na matriz localGrid
        return new Vector3Int(x, y, z);
    }

    // Converte índice do voxel na matriz para posição no mundo (centro do voxel)
    public Vector3 VoxelIndexToWorld(Vector3Int index)
    {
        float step = voxelSize + voxelSpacing;
        Vector3 basePos = transform.position;

        // Calcula deslocamento do voxel com base no índice, subtraindo o raio para voltar para sistema centrado
        Vector3 offset = new Vector3(
            (index.x - gridRadius.x) * step,
            (index.y - gridRadius.y) * step,
            (index.z - gridRadius.z) * step
        );

        // Retorna posição no mundo somando deslocamento à posição base do grid
        return basePos + offset;
    }

    // Retorna lista de voxels vizinhos livres (que podem ser alcançados), incluindo diagonais (até 26 vizinhos)
    public List<Vector3Int> GetNeighbors(Vector3Int currentIndex)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();
        
        // Posição no mundo do voxel atual
        Vector3 currentWorldPos = VoxelIndexToWorld(currentIndex);
        
        // Meio do voxel para testes de colisão
        Vector3 halfExtents = Vector3.one * (voxelSize / 2f + 0.01f);

        int sx = localGrid.GetLength(0);
        int sy = localGrid.GetLength(1);
        int sz = localGrid.GetLength(2);

        // Loop para verificar voxels adjacentes no eixo X (dx varia de -1 a 1)
        for (int dx = -1; dx <= 1; dx++)
        {
            int nx = currentIndex.x + dx;
            if (nx < 0 || nx >= sx) continue; // Ignora fora do grid

            for (int dy = -1; dy <= 1; dy++)
            {
                int ny = currentIndex.y + dy;
                if (ny < 0 || ny >= sy) continue;

                for (int dz = -1; dz <= 1; dz++)
                {
                    int nz = currentIndex.z + dz;
                    if (nz < 0 || nz >= sz) continue;

                    // Pula o voxel atual (dx=dy=dz=0)
                    if (dx == 0 && dy == 0 && dz == 0) continue;

                    // Se voxel vizinho está livre na matriz
                    if (localGrid[nx, ny, nz] == 0)
                    {
                        Vector3 neighborWorldPos = VoxelIndexToWorld(new Vector3Int(nx, ny, nz));

                        // Checa se o voxel vizinho está dentro de algum obstáculo (com CheckBox)
                        bool insideWall = Physics.CheckBox(neighborWorldPos, halfExtents, Quaternion.identity, obstacleLayers);
                        
                        // Checa se há linha de visão livre entre voxel atual e vizinho
                        if (!insideWall && !Physics.Linecast(currentWorldPos, neighborWorldPos, obstacleLayers))
                        {
                            neighbors.Add(new Vector3Int(nx, ny, nz)); // Adiciona vizinho válido
                        }
                    }
                }
            }
        }

        return neighbors; // Retorna lista de vizinhos possíveis para pathfinding ou navegação
    }

    // Retorna o voxel livre mais próximo da posição no mundo (usado para posicionar o player em um voxel válido)
    public Vector3Int GetNearestFreeVoxelFromWorld(Vector3 worldPos)
    {
        // Primeiro tenta converter a posição para índice de voxel
        Vector3Int index = WorldToVoxelIndex(worldPos);

        // Se o voxel correspondente estiver dentro do grid e for livre, retorna ele
        if (IsInsideGrid(index) && localGrid[index.x, index.y, index.z] == 0)
            return index;

        // Caso contrário, procura o voxel livre mais próximo em toda a grade
        Vector3Int bestIndex = index;
        float bestDist = float.MaxValue;

        int sx = localGrid.GetLength(0);
        int sy = localGrid.GetLength(1);
        int sz = localGrid.GetLength(2);

        // Percorre todos os voxels da matriz
        for (int x = 0; x < sx; x++)
        {
            for (int y = 0; y < sy; y++)
            {
                for (int z = 0; z < sz; z++)
                {
                    // Ignora voxels bloqueados
                    if (localGrid[x, y, z] != 0) continue;

                    Vector3Int candidate = new Vector3Int(x, y, z);

                    // Calcula a posição no mundo do voxel candidato
                    Vector3 worldCandidate = VoxelIndexToWorld(candidate);

                    // Calcula distância quadrada do candidato até a posição original (mais rápido que distância real)
                    float dist = Vector3.SqrMagnitude(worldCandidate - worldPos);

                    // Se essa distância for menor que a melhor encontrada até agora, atualiza o melhor candidato
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestIndex = candidate;
                    }
                }
            }
        }

        // Retorna o índice do voxel livre mais próximo encontrado
        return bestIndex;
    }

    // Verifica se o índice do voxel está dentro dos limites do grid
    private bool IsInsideGrid(Vector3Int index)
    {
        return index.x >= 0 && index.x < localGrid.GetLength(0) &&
               index.y >= 0 && index.y < localGrid.GetLength(1) &&
               index.z >= 0 && index.z < localGrid.GetLength(2);
    }
}
