using UnityEngine;

public class SkillUnlocker : MonoBehaviour
{
    [Header("References")]
    public LayerMask whatIsSkill;  // Defina no Inspector as layers das zonas de skill
    private SkillTree st;  // Conectar com arvore de skill

    private void Start()
    {
        st = GetComponent<SkillTree>();
    }

    // other = objeto que estamos colidindo
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto com o qual colidiu está na camada correta
        if (((1 << other.gameObject.layer) & whatIsSkill.value) != 0)
        {
            st.UnlockSkill();
            Destroy(other.gameObject);
        }
    }
}
