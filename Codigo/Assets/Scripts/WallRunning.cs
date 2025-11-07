using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Essa classe gerencia a mecânica de wallrunning, permitindo que o jogador corra pelas paredes.
public class WallRunning : MonoBehaviour
{
    // ── Configurações Gerais de Wallrunning ──
    [Header("Wallrunning")]
    public LayerMask whatIsWall; // Define quais camadas serão consideradas paredes.
    public LayerMask whatIsGround; // Camadas consideradas como chão.
    public float wallRunForce; // Força aplicada para manter o movimento ao longo da parede.
    public float wallJumpUpForce; // Força vertical aplicada no pulo a partir da parede.
    public float wallJumpSideForce; // Força lateral aplicada no pulo para afastar da parede.
    public float wallClimbSpeed; // Velocidade de subida ou descida enquanto está na parede.
    public float maxWallRunTime; // Tempo máximo permitido para o wallrunning.
    public float wallRunFov;
    private float wallRunTimer; // Temporizador para controlar a duração do wallrunning.

    // ── Configurações de Input ──
    [Header("Input")]
    public KeyCode upwardsRunKey = KeyCode.LeftShift; // Tecla para correr para cima na parede.
    public KeyCode downwardsRunKey = KeyCode.LeftControl; // Tecla para correr para baixo na parede.
    public KeyCode jumpKey = KeyCode.Space; // Tecla para executar o wall jump.
    private bool upwardsRunning; // Flag que indica se o jogador está tentando subir.
    private bool downwardsRunning; // Flag que indica se o jogador está tentando descer.
    private float horizontalInput; // Armazena o input horizontal do jogador.
    private float verticalInput; // Armazena o input vertical do jogador.

    // ── Configurações de Detecção ──
    [Header("Detection")]
    public float wallCheckDistance; // Distância máxima para detectar a parede usando raycast.
    public float minJumpHeight; // Altura mínima necessária para permitir wallrunning.
    private RaycastHit leftWallhit; // Armazena dados do raycast na direção esquerda.
    private RaycastHit rightWallhit; // Armazena dados do raycast na direção direita.
    private bool wallLeft; // Indica se há parede à esquerda.
    private bool wallRight; // Indica se há parede à direita.

    // ── Configurações para Sair da Parede ──
    [Header("Exiting")]
    private bool exitingWall; // Flag que indica se o jogador está saindo da parede.
    public float exitWallTime; // Tempo para concluir a saída da parede.
    private float exitWallTimer; // Temporizador para controlar o tempo de saída.

    // ── Configurações de Gravidade ──
    [Header("Gravity")]
    public bool useGravity; // Determina se a gravidade será aplicada durante o wallrunning.
    public float gravityCounterForce; // Força contrária à gravidade para manter a posição na parede.

    // ── Outras Referências ──
    [Header("References")]
    public Transform orientation; // Define a direção para frente e os lados do jogador.
    public PlayerCam cam; // Referência à câmera do jogador para efeitos visuais (FOV e inclinação).
    private PlayerMovement pm; // Script que gerencia outros movimentos do jogador.
    private Rigidbody rb; // Componente de física que controla o movimento do jogador.

    // ── Inicialização ──
    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtém o componente Rigidbody.
        pm = GetComponent<PlayerMovement>(); // Obtém o script de movimento do jogador.
    }

    // ── Atualização a cada frame ──
    private void Update()
    {
        CheckForWall(); // Verifica se há paredes próximas para wallrunning.
        StateMachine(); // Gerencia os estados (iniciar, manter ou parar o wallrunning).
    }

    // ── Atualização de Física ──
    private void FixedUpdate()
    {
        // Se o jogador estiver em wallrunning, aplica o movimento específico.
        if (pm.wallrunning)
            WallRunningMovement();
    }

    // ── Verifica a presença de paredes à esquerda e à direita ──
    private void CheckForWall()
    {
        // Lança um raycast para a direita para detectar parede.
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallhit, wallCheckDistance, whatIsWall);
        // Lança um raycast para a esquerda para detectar parede.
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallhit, wallCheckDistance, whatIsWall);
    }

    // ── Verifica se o jogador está acima do chão, permitindo wallrunning somente em locais adequados ──
    private bool AboveGround()
    {
        // Retorna true se não houver chão dentro da distância mínima (ou seja, o jogador está acima de uma altura mínima).
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    // ── Máquina de Estados para controlar o wallrunning ──
    private void StateMachine()
    {
        // Lê os inputs do jogador para movimentos horizontal e vertical.
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Verifica se o jogador está pressionando as teclas de correr para cima ou para baixo.
        upwardsRunning = Input.GetKey(upwardsRunKey);
        downwardsRunning = Input.GetKey(downwardsRunKey);

        // Condição para iniciar ou manter wallrunning:
        // - Deve haver parede à esquerda ou à direita.
        // - O jogador deve estar se movendo para frente (verticalInput > 0).
        // - O jogador precisa estar acima do chão (usando a função AboveGround()).
        // - E não pode estar no estado de sair da parede.
        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround() && !exitingWall)
        {
            // Se ainda não está wallrunning, inicia o wallrunning.
            if (!pm.wallrunning)
                StartWallRun();

            // Decrementa o temporizador do wallrunning.
            if (wallRunTimer > 0)
                wallRunTimer  -= Time.deltaTime;

            // Se o tempo máximo se esgotou, inicia o estado de saída da parede.
            if (wallRunTimer <= 0 && pm.wallrunning)
            {
                exitingWall = true;
                exitWallTimer = exitWallTime;
            }

            // Se o jogador apertar a tecla de pulo, executa o wall jump.
            if (Input.GetKeyDown(jumpKey))
                WallJump();
        }
        // Se o jogador estiver no processo de sair da parede...
        else if (exitingWall)
        {
            // Se ainda está wallrunning, para o wallrunning.
            if (pm.wallrunning)
                StopWallRun();

            // Decrementa o temporizador de saída.
            if (exitWallTimer > 0)
                exitWallTimer -= Time.deltaTime; 

            // Quando o tempo de saída acaba, encerra o estado de saída.
            if (exitWallTimer <= 0)
                exitingWall = false;
        }
        // Se nenhuma das condições de wallrunning ou saída for satisfeita...
        else
        {
            // Se o jogador estava wallrunning, interrompe o wallrunning.
            if (pm.wallrunning)
                StopWallRun();
        }
    }

    // ── Função para iniciar o wallrunning ──
    private void StartWallRun()
    {
        pm.wallrunning = true; // Define o estado de wallrunning no script de movimento.

        wallRunTimer = maxWallRunTime; // Inicializa o temporizador de wallrunning.

        // Reseta a velocidade vertical para zero para um início de wallrunning sem impulso vertical extra.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
    
        // Efeito visual: aumenta o Field of View (FOV) da câmera para dar sensação de velocidade.
        cam.DoFov(wallRunFov);
        // Inclina a câmera de acordo com o lado da parede: se estiver à esquerda, inclina para o lado oposto e vice-versa.
        if (wallLeft) cam.DoTilt(-5f);
        else if (wallRight) cam.DoTilt(5f);
    }

    // ── Função que aplica o movimento enquanto wallrunning ──
    private void WallRunningMovement()
    {
        // Configura se a gravidade será aplicada conforme a configuração.
        rb.useGravity = useGravity;

        // Determina a normal da parede: se a parede estiver à direita, usa o hit da direita; caso contrário, a da esquerda.
        Vector3 wallNormal = wallRight ? rightWallhit.normal : leftWallhit.normal;

        // Calcula a direção "para frente" ao longo da parede usando o produto vetorial entre a normal da parede e o vetor up.
        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        // Compara a direção calculada com a orientação do jogador para garantir que o movimento siga na direção correta.
        if ((orientation.forward - wallForward).magnitude > (orientation.forward - -wallForward).magnitude)
            wallForward = -wallForward;

        // Aplica uma força ao Rigidbody na direção do wallForward para manter o movimento ao longo da parede.
        rb.AddForce(wallForward * wallRunForce, ForceMode.Force);

        // Se o jogador estiver pressionando a tecla para subir, força o movimento vertical para cima.
        if (upwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, wallClimbSpeed, rb.linearVelocity.z);
        // Se estiver pressionando a tecla para descer, força o movimento vertical para baixo.
        else if (downwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -wallClimbSpeed, rb.linearVelocity.z);

        // Impede que o jogador "grude" na parede ao adicionar uma força que empurra-o levemente para longe,
        // desde que o jogador não esteja tentando se mover na direção oposta à parede.
        if (!(wallLeft && horizontalInput > 0) && !(wallRight && horizontalInput < 0))
            rb.AddForce(-wallNormal * 100, ForceMode.Force);

        // Se a gravidade estiver ativa, aplica uma força contrária para "neutralizar" parte da gravidade,
        // ajudando a manter o jogador na parede.
        if (useGravity)
            rb.AddForce(transform.up * gravityCounterForce, ForceMode.Force);
    }

    // ── Função para encerrar o wallrunning ──
    private void StopWallRun()
    {
        pm.wallrunning = false; // Atualiza o estado no script de movimento, desativando o wallrunning.

        // Restaura os efeitos visuais da câmera para o estado normal.
        cam.DoFov(85f);
        cam.DoTilt(0f);
    }

    // ── Função para realizar o wall jump
    private void WallJump()
    {
        exitingWall = true; // Sinaliza que o jogador está saindo da parede.
        exitWallTimer = exitWallTime; // Reinicia o temporizador de saída.

        // Determina a normal da parede novamente para calcular a direção do pulo.
        Vector3 wallNormal = wallRight ? rightWallhit.normal : leftWallhit.normal;
    
        // Calcula a força a ser aplicada combinando uma força para cima e uma força na direção da parede,
        // para impulsionar o jogador para longe da parede.
        Vector3 forceToApply = transform.up * wallJumpUpForce + wallNormal * wallJumpSideForce;

        // Reseta a velocidade vertical para não acumular impulso indesejado.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        // Aplica a força calculada no modo impulso, resultando em um wall jump imediato.
        rb.AddForce(forceToApply, ForceMode.Impulse);
    }
}