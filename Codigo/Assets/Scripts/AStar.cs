using System;
using System.Collections.Generic;
using UnityEngine;

public class AStar
{
    // Método principal para encontrar o caminho entre dois pontos no grid 3D (start -> goal)
    // 'getNeighbors' é uma função passada que retorna os vizinhos válidos de um dado ponto
    public static List<Vector3Int> FindPath(
        Vector3Int start,                // Ponto inicial da busca
        Vector3Int goal,                 // Ponto alvo (destino)
        Func<Vector3Int, List<Vector3Int>> getNeighbors) // Função que retorna vizinhos válidos
    {
        // Conjunto de nós para explorar, ordenado pela prioridade do custo estimado (fScore)
        var openSet = new PriorityQueue<Vector3Int>();

        // Adiciona o nó inicial com prioridade 0 (pois é o início da busca)
        openSet.Enqueue(start, 0f);

        // Guarda o custo real do caminho do ponto inicial até cada nó
        // Começa com 0 para o ponto inicial, pois não gastamos nada para estar nele
        var gScore = new Dictionary<Vector3Int, float> { [start] = 0f };

        // Guarda o custo estimado total do caminho (gScore + heurística) para cada nó
        // Inicialmente, para o ponto inicial, usamos apenas a heurística para o objetivo
        var fScore = new Dictionary<Vector3Int, float> { [start] = Heuristic(start, goal) };

        // Guarda de qual nó cada nó veio (pai), para reconstruir o caminho final depois
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>();

        // Loop principal da busca enquanto houver nós a explorar
        while (openSet.Count > 0)
        {
            // Remove e obtém o nó com menor custo estimado (melhor próximo candidato)
            var current = openSet.Dequeue();

            // Se chegamos ao objetivo, reconstruímos o caminho e retornamos
            if (current == goal)
                return ReconstructPath(cameFrom, current);

            // Para cada vizinho válido do nó atual
            foreach (var neighbor in getNeighbors(current))
            {
                // Calcula o custo real para chegar no vizinho passando pelo nó atual
                // Soma o custo do caminho até o atual (gScore[current]) com o custo do movimento até o vizinho
                float tentativeG = gScore[current] + MovementCost(current, neighbor);

                // Se o vizinho ainda não foi visitado ou encontramos um caminho melhor (menor custo)
                if (!gScore.TryGetValue(neighbor, out float neighborG) || tentativeG < neighborG)
                {
                    // Atualiza a origem do vizinho para o nó atual, pois este é o melhor caminho até agora
                    cameFrom[neighbor] = current;

                    // Atualiza o custo real para chegar no vizinho
                    gScore[neighbor] = tentativeG;

                    // Calcula o custo estimado total até o objetivo a partir do vizinho
                    float f = tentativeG + Heuristic(neighbor, goal);
                    fScore[neighbor] = f;

                    // Se o vizinho já está na lista de nós a explorar, atualiza sua prioridade
                    if (openSet.Contains(neighbor))
                        openSet.UpdatePriority(neighbor, f);
                    else
                        // Se não estava, adiciona o vizinho para exploração futura
                        openSet.Enqueue(neighbor, f);
                }
            }
        }

        // Se o loop terminou sem encontrar o objetivo, retorna nulo indicando falha
        return null;
    }

    // Função heurística que estima a distância entre dois pontos (a e b)
    // Usa a distância de Chebyshev (considera movimentos diagonais com custo igual)
    private static float Heuristic(Vector3Int a, Vector3Int b)
    {
        int dx = Mathf.Abs(a.x - b.x); // Diferença no eixo X
        int dy = Mathf.Abs(a.y - b.y); // Diferença no eixo Y
        int dz = Mathf.Abs(a.z - b.z); // Diferença no eixo Z
        // Distância máxima entre as diferenças, para movimentação em 3D com diagonais
        return Mathf.Max(dx, Mathf.Max(dy, dz));
    }

    // Calcula o custo para se mover de um ponto para outro vizinho
    // Movimentos retos custam 1, diagonais em 2 eixos custam raiz de 2 (~1.414), diagonais em 3 eixos custam raiz de 3 (~1.732)
    private static float MovementCost(Vector3Int from, Vector3Int to)
    {
        int dx = Mathf.Abs(from.x - to.x);
        int dy = Mathf.Abs(from.y - to.y);
        int dz = Mathf.Abs(from.z - to.z);

        // Soma das diferenças indica quantos eixos foram movidos simultaneamente
        int moveCount = dx + dy + dz;

        switch (moveCount)
        {
            case 1: return 1f;           // Movimento em um único eixo (horizontal, vertical ou profundidade)
            case 2: return 1.4142135f;   // Movimento diagonal em 2 eixos (exemplo: frente + cima)
            case 3: return 1.7320508f;   // Movimento diagonal em 3 eixos (exemplo: frente + cima + lado)
            default: return moveCount;   // Caso estranho, retorna a soma (não usado normalmente)
        }
    }

    // Reconstrói o caminho completo do destino até a origem, usando o dicionário 'cameFrom'
    private static List<Vector3Int> ReconstructPath(
        Dictionary<Vector3Int, Vector3Int> cameFrom,
        Vector3Int current)
    {
        // Começa o caminho pelo ponto atual (destino)
        var path = new List<Vector3Int> { current };

        // Enquanto existir um nó anterior para o nó atual
        while (cameFrom.TryGetValue(current, out Vector3Int prev))
        {
            // Vai para o nó anterior
            current = prev;

            // Insere o nó anterior no início da lista, para manter a ordem do caminho do início ao fim
            path.Insert(0, current);
        }

        // Retorna o caminho reconstruído
        return path;
    }
}

// Implementação de uma fila de prioridade (Priority Queue) usando heap binário
// Serve para gerenciar os nós que serão explorados, priorizando os de menor custo estimado
public class PriorityQueue<T>
{
    // Lista que armazena os elementos do heap: cada elemento é uma tupla (item, prioridade)
    private List<(T item, float priority)> heap = new();

    // Dicionário que guarda o índice de cada item dentro do heap para acesso rápido
    private Dictionary<T, int> indices = new();

    // Propriedade para obter a quantidade atual de itens na fila
    public int Count => heap.Count;

    // Adiciona um item novo com prioridade na fila
    public void Enqueue(T item, float priority)
    {
        heap.Add((item, priority)); // Adiciona o item no fim da lista (heap)
        int ci = heap.Count - 1;    // Índice do item recém-adicionado
        indices[item] = ci;         // Mapeia o item para seu índice para futuras atualizações
        HeapifyUp(ci);              // Ajusta a posição do item subindo no heap para manter a propriedade de heap
    }

    // Remove e retorna o item com menor prioridade (o topo do heap)
    public T Dequeue()
    {
        var frontItem = heap[0].item;   // Item que está no topo do heap, com menor prioridade
        Swap(0, heap.Count - 1);        // Troca o topo com o último elemento do heap
        heap.RemoveAt(heap.Count - 1);  // Remove o último elemento (antigo topo)
        indices.Remove(frontItem);      // Remove o item do dicionário de índices
        HeapifyDown(0);                 // Ajusta o heap descendo o novo topo para manter a propriedade
        return frontItem;               // Retorna o item removido (menor prioridade)
    }

    // Verifica se um item está presente na fila (útil para decidir se adiciona ou atualiza prioridade)
    public bool Contains(T item)
    {
        return indices.ContainsKey(item);
    }

    // Atualiza a prioridade de um item já existente na fila
    public void UpdatePriority(T item, float newPriority)
    {
        // Tenta encontrar o índice do item no heap
        if (!indices.TryGetValue(item, out int i))
            return; // Se não existe, não faz nada

        float oldPriority = heap[i].priority;  // Guarda a prioridade antiga
        heap[i] = (item, newPriority);          // Atualiza a prioridade para a nova

        // Se a nova prioridade é menor, o item pode subir no heap para manter a ordem
        if (newPriority < oldPriority)
            HeapifyUp(i);
        else
            // Se a prioridade aumentou, o item deve descer no heap para manter a ordem
            HeapifyDown(i);
    }

    // Ajusta o item subindo no heap enquanto sua prioridade for menor que a do pai
    private void HeapifyUp(int i)
    {
        while (i > 0)
        {
            int pi = (i - 1) / 2; // Índice do pai no heap

            // Se o item já está em posição correta, para o loop
            if (heap[i].priority >= heap[pi].priority)
                break;

            Swap(i, pi); // Troca o item com o pai
            i = pi;      // Continua subindo
        }
    }

    // Ajusta o item descendo no heap enquanto algum filho tiver prioridade menor
    private void HeapifyDown(int i)
    {
        int count = heap.Count;

        while (true)
        {
            int left = 2 * i + 1;   // Índice do filho esquerdo
            int right = 2 * i + 2;  // Índice do filho direito
            int smallest = i;       // Assume que o menor é o atual

            // Verifica se o filho esquerdo tem prioridade menor que o atual
            if (left < count && heap[left].priority < heap[smallest].priority)
                smallest = left;

            // Verifica se o filho direito tem prioridade ainda menor
            if (right < count && heap[right].priority < heap[smallest].priority)
                smallest = right;

            // Se já está na posição correta, sai do loop
            if (smallest == i)
                break;

            // Troca o item com o filho de menor prioridade para continuar descendo
            Swap(i, smallest);
            i = smallest;
        }
    }

    // Troca dois elementos no heap e atualiza o dicionário de índices para refletir as novas posições
    private void Swap(int i, int j)
    {
        (T item, float priority) temp = heap[i];
        heap[i] = heap[j];
        heap[j] = temp;

        // Atualiza o índice de cada item após a troca
        indices[heap[i].item] = i;
        indices[heap[j].item] = j;
    }
}
