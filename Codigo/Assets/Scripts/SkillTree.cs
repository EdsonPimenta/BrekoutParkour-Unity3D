using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillTree : MonoBehaviour
{
    [Header("References")]
    public MonoBehaviour[] allSkills; // Array de MonoBehaviour para os scripts
    public MessageDisplay messageDisplay;  // Mostar a skill desbloqueada
    private Dictionary<MonoBehaviour, List<MonoBehaviour>> skillGraph = new Dictionary<MonoBehaviour, List<MonoBehaviour>>(); // Grafo de habilidades
    private List<MonoBehaviour> unlockedSkills = new List<MonoBehaviour>();  // Lista de habilidades desbloqueadas
    public GameObject endDoor; // Porta para o final do mapa


    private void Start()
    {
        // Embaralha o array de skills
        ShuffleArray(allSkills);

        // Desabilita todas as skills no início
        DisableAllSkills();

        // Gera um grafo aleatório de habilidades
        GenerateRandomGraph();

        // Exibe o grafo no console
        PrintGraph();
    }

    // Função para embaralhar o array utilizando o algoritmo Fisher-Yates
    private void ShuffleArray(MonoBehaviour[] array)
    {
        System.Random rng = new System.Random();
        int n = array.Length;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            MonoBehaviour value = array[k];
            array[k] = array[n];
            array[n] = value;
        }
    }

    // Função para gerar o grafo aleatório (DAG)
    private void GenerateRandomGraph()
    {
        // Inicializa o grafo
        foreach (var skill in allSkills)
        {
            skillGraph[skill] = new List<MonoBehaviour>();
        }

        HashSet<MonoBehaviour> visited = new HashSet<MonoBehaviour>();
        List<MonoBehaviour> available = new List<MonoBehaviour>(allSkills);
        List<MonoBehaviour> topologicalOrder = new List<MonoBehaviour>();

        // Começa com o primeiro vértice
        MonoBehaviour current = allSkills[0];
        visited.Add(current);
        available.Remove(current);
        topologicalOrder.Add(current);

        while (available.Count > 0)
        {
            // Escolhe aleatoriamente um vértice ainda não visitado
            int nextIndex = UnityEngine.Random.Range(0, available.Count);
            MonoBehaviour next = available[nextIndex];

            // Cria aresta current -> next
            skillGraph[current].Add(next);
            available.RemoveAt(nextIndex);

            // Move para o próximo
            current = next;
            visited.Add(current);

            // Adiciona na ordem topologica para gerar futuras arestas sem ciclo
            topologicalOrder.Add(current);
        }

        // Adiciona arestas extras sem formar ciclos
        for (int i = 0; i < topologicalOrder.Count; i++)
        {
            for (int j = i + 1; j < topologicalOrder.Count; j++)
            {
                var from = topologicalOrder[i];
                var to = topologicalOrder[j];

                // Adiciona aresta se ela nao existir
                if (!skillGraph[from].Contains(to))
                {
                    skillGraph[from].Add(to);
                }
            }
        }
    }

    // Função para desbloquear uma skill base (chamada a cada vez que quiser desbloquear uma habilidade)
    public void UnlockSkill()
    {
        // Encontrar a base do grafo (skills que não são dependidas por outras)
        List<MonoBehaviour> baseSkills = new List<MonoBehaviour>();

        // Identifica as habilidades que não são dependências de nenhuma outra skill
        foreach (var skill in skillGraph)
        {
            bool isBaseSkill = true;

            // Verifica se alguma skill depende da skill atual
            foreach (var s in skillGraph)
            {
                if (s.Value.Contains(skill.Key))
                {
                    isBaseSkill = false;
                    break;
                }
            }

            if (isBaseSkill)
            {
                baseSkills.Add(skill.Key);
            }
        }

        // Se existirem habilidades base, desbloqueie uma delas aleatoriamente
        if (baseSkills.Count > 0)
        {
            MonoBehaviour skillToUnlock = baseSkills[UnityEngine.Random.Range(0, baseSkills.Count)];
            UnlockSkillBase(skillToUnlock);

            // Exibe as skills desbloqueadas
            PrintUnlockedSkills();

            // Limpa todas as referências dessa skill nas listas de dependentes
            foreach (var entry in skillGraph)
            {
                entry.Value.Remove(skillToUnlock);
            }

            // Remover a skill base desbloqueada do grafo
            skillGraph.Remove(skillToUnlock);

            // Exibe o grafo atualizado após a remoção
            PrintGraph();
        }
        else
        {
            Debug.Log("Não há mais habilidades base disponíveis para desbloquear. \n");
            
            if (endDoor != null)
            {
                Destroy(endDoor);

                if (messageDisplay != null)
                    messageDisplay.ShowMessage("Uma porta foi aberta!");
            }
        }
    }

    // Função para desbloquear uma skill base
    private void UnlockSkillBase(MonoBehaviour skill)
    {
        unlockedSkills.Add(skill);
        EnableSkill(skill);  // Habilita a skill desbloqueada
        Debug.Log(skill.GetType().Name + " Unloked\n");

        if (messageDisplay != null)
            messageDisplay.ShowMessage(skill.GetType().Name + " Unloked!");
        
    }

    // Função para desabilitar todas as skills
    private void DisableAllSkills()
    {
        foreach (MonoBehaviour skill in allSkills)
        {
            DisableSkill(skill);
        }
    }

    // Função para desabilitar uma skill
    private void DisableSkill(MonoBehaviour skill)
    {
        skill.enabled = false;  // Desabilita o componente MonoBehaviour
    }

    // Função para habilitar uma skill
    private void EnableSkill(MonoBehaviour skill)
    {
        skill.enabled = true;  // Habilita o componente MonoBehaviour
    }

    // Printar todas skills desbloqueadas
    private void PrintUnlockedSkills()
    {
        string unlockedSkillsMessage = "Skills desbloqueadas: \n";

        foreach (MonoBehaviour skill in unlockedSkills)
        {
            unlockedSkillsMessage += skill.GetType().Name + "\n";  // Adiciona cada skill à string com uma nova linha
        }
        
        Debug.Log(unlockedSkillsMessage);  // Print uma vez no final
    }


    // Função para exibir o grafo no console
    private void PrintGraph()
    {
        string graphMessage = "Imprimindo o Grafo: \n";  // Inicializa uma string vazia para armazenar a mensagem do grafo

        foreach (var entry in skillGraph)
        {
            MonoBehaviour skill = entry.Key;
            List<MonoBehaviour> dependents = entry.Value;
            string dependentsList = dependents.Count > 0 ? string.Join(", ", dependents.ConvertAll(s => s.GetType().Name)) : "Nenhuma";

            graphMessage += skill.GetType().Name + " desbloqueia: " + dependentsList + "\n";
        }

        Debug.Log(graphMessage);  // Print uma vez no final
    }
}
