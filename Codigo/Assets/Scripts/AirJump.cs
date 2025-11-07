using UnityEngine;

public class AirJump : MonoBehaviour
{
    [Header("Air Jump")]
    // Força aplicada no pulo extra no ar. Controla a intensidade do impulso para o pulo duplo.
    public float airJumpForce;

    // Controla se o jogador pode realizar o pulo extra (pulo no ar).
    private bool canAirJump;

    // Referência ao Rigidbody do jogador, usado para aplicar forças físicas.
    private Rigidbody rb;

    // Referência ao script PlayerMovement que controla o movimento e estado do jogador.
    private PlayerMovement pm;

    void Start()
    {
        // Obtém o componente Rigidbody anexado ao mesmo GameObject para manipular a física.
        rb = GetComponent<Rigidbody>();

        // Obtém o componente PlayerMovement para acessar informações sobre o estado do jogador.
        pm = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        // Sempre que o jogador estiver no chão, resetamos a possibilidade do pulo extra.
        // Isso garante que o jogador só possa pular no ar uma vez por vez que estiver no chão.
        if (pm.grounded)
            canAirJump = true;

        // Verifica se o jogador apertou a tecla de pular (definida em PlayerMovement),
        // está no estado de estar no ar (não tocando no chão) e ainda pode usar o pulo extra.
        if (Input.GetKeyDown(pm.jumpKey) && pm.state == PlayerMovement.MovementState.air && canAirJump)
        {
            // Executa o pulo extra no ar.
            PerformAirJump();

            // Desativa o pulo extra para que não possa ser usado novamente antes de tocar o chão.
            canAirJump = false;
        }
    }

    private void PerformAirJump()
    {
        // Antes de aplicar a força para o pulo no ar, zera a velocidade vertical atual do Rigidbody.
        // Isso evita que o impulso anterior de queda ou pulo acumule e cause um pulo irregular.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Aplica uma força instantânea para cima (no eixo Y) usando ForceMode.Impulse,
        // que simula o impulso do pulo no ar com a força configurada em airJumpForce.
        rb.AddForce(transform.up * airJumpForce, ForceMode.Impulse);
    }
}
