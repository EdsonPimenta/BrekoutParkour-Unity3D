using UnityEngine;

public class Dashing : MonoBehaviour
{
    [Header("References")]
    public Transform orientation; // Referência para a direção (orientação) do jogador
    public Transform playerCam;   // Referência para a câmera do jogador
    private Rigidbody rb;         // Rigidbody usado para aplicar física no jogador
    private PlayerMovement pm;    // Script de movimento do jogador

    [Header("Dashing")]
    public float dashForce;         // Força horizontal aplicada no dash
    public float dashUpwardForce;   // Força vertical aplicada no dash (pulo durante dash)
    public float maxDashYSpeed;     // Velocidade máxima permitida no eixo Y durante dash
    public float dashDuration;      // Tempo de duração do dash

    [Header("CameraEffects")]
    public PlayerCam cam;        // Script que controla os efeitos de câmera (ex: FOV)
    public float dashFov;        // Campo de visão (FOV) da câmera durante o dash

    [Header("Settings")]
    public bool useCameraForward = true;   // Se verdadeiro, o dash usará a direção da câmera
    public bool allowAllDirections = true; // Se verdadeiro, o jogador pode dar dash em qualquer direção
    public bool disableGravity = false;    // Se verdadeiro, a gravidade é desativada durante o dash
    public bool resetVel = true;           // Se verdadeiro, zera a velocidade antes de aplicar o dash

    [Header("Cooldown")]
    public float dashCd;           // Tempo de espera entre dashes
    private float dashCdTimer;    // Temporizador de cooldown do dash

    [Header("Input")]
    public KeyCode dashKey = KeyCode.E; // Tecla usada para ativar o dash

    private void Start()
    {
        rb = GetComponent<Rigidbody>();        // Pega o Rigidbody do jogador
        pm = GetComponent<PlayerMovement>();   // Pega o script de movimentação do jogador
    }

    private void Update()
    {
        if (Input.GetKeyDown(dashKey)) // Verifica se a tecla de dash foi pressionada
            Dash(); // Executa o dash

        if (dashCdTimer > 0) // Se o cooldown ainda estiver ativo
            dashCdTimer -= Time.deltaTime; // Reduz o tempo restante do cooldown
    }

    private void Dash()
    {
        if (dashCdTimer > 0) return; // Se ainda estiver no cooldown, não faz nada
        else dashCdTimer = dashCd;   // Reinicia o cooldown

        pm.dashing = true;               // Indica que o jogador está dashing
        pm.maxYSpeed = maxDashYSpeed;   // Define a velocidade máxima vertical

        cam.DoFov(dashFov); // Altera o FOV da câmera para dar sensação de velocidade

        Transform forwardT; // Define a referência de direção do dash

        if (useCameraForward)
            forwardT = playerCam; // Se for usar a câmera como direção
        else
            forwardT = orientation; // Senão, usa a orientação do corpo do jogador

        Vector3 direction = GetDirection(forwardT); // Calcula a direção do dash

        // Calcula a força total do dash (horizontal + vertical)
        Vector3 forceToApply = direction * dashForce + orientation.up * dashUpwardForce;

        if (disableGravity) // Se for desativar a gravidade durante o dash
            rb.useGravity = false;

        delayedForceToApply = forceToApply; // Armazena a força para aplicar com atraso
        Invoke(nameof(DelayedDashForce), 0.025f); // Aplica a força com pequeno delay

        Invoke(nameof(ResetDash), dashDuration); // Agenda o fim do dash
    }

    private Vector3 delayedForceToApply; // Armazena a força a ser aplicada no dash

    private void DelayedDashForce()
    {
        if (resetVel)
            rb.linearVelocity = Vector3.zero; // Zera a velocidade atual antes de aplicar a força

        rb.AddForce(delayedForceToApply, ForceMode.Impulse); // Aplica a força como impulso
    }

    private void ResetDash()
    {
        pm.dashing = false;       // Indica que o dash acabou
        pm.maxYSpeed = 0;         // Reseta a velocidade máxima vertical

        cam.DoFov(85f); // Retorna o FOV da câmera ao normal

        if (disableGravity) // Se a gravidade foi desativada, reativa
            rb.useGravity = true;
    }

    private Vector3 GetDirection(Transform forwardT)
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal"); // Entrada horizontal (A/D ou seta esquerda/direita)
        float verticalInput = Input.GetAxisRaw("Vertical");     // Entrada vertical (W/S ou seta cima/baixo)

        Vector3 direction = new Vector3(); // Inicializa direção como zero

        if (allowAllDirections)
            // Combina a direção frontal e lateral, baseado nos inputs
            direction = forwardT.forward * verticalInput + forwardT.right * horizontalInput;
        else
            direction = forwardT.forward; // Apenas para frente

        if (verticalInput == 0 && horizontalInput == 0)
            direction = forwardT.forward; // Se não houver input, ainda assim dash para frente

        return direction.normalized; // Normaliza o vetor para manter a direção, mas com magnitude 1
    }
}
