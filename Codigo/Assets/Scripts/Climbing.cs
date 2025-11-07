using UnityEngine;

// Essa classe controla a mecânica de escalada do personagem.
public class Climbing : MonoBehaviour
{
    // ── Referências a outros objetos e componentes ──
    [Header("References")]
    public Transform orientation; // Indica a direção que o personagem está olhando.
    public Rigidbody rb; // Componente de física que controla o movimento do personagem.
    public PlayerMovement pm; // Referência ao script que controla outros movimentos do personagem.
    public LayerMask whatIsWall; // Define quais camadas serão consideradas "paredes" para escalada.

    // ── Variáveis para escalada ──
    [Header("Climbing")]
    public float climbSpeed; // Velocidade com que o personagem sobe na parede.
    public float maxClimbTime; // Tempo máximo permitido para escalada.
    private float climbTimer; // Conta o tempo restante de escalada.

    private bool climbing; // Indica se o personagem está no estado de escalada.

    // ── Variáveis para o pulo durante a escalada ──
    [Header("ClimbJumping")]
    public float climbJumpUpForce; // Força aplicada para o pulo para cima ao sair da parede.
    public float climbJumpBackForce; // Força aplicada para empurrar o personagem para trás ao pular.
    public KeyCode jumpKey = KeyCode.Space; // Tecla usada para acionar o pulo.
    public int climbJumps; // Quantidade de pulos disponíveis durante a escalada.
    private int climbJumpsLeft; // Quantidade de pulos restantes.

    // ── Variáveis para detecção da parede ──
    [Header("Detection")]
    public float detectionLength; // Distância máxima para detectar uma parede.
    public float sphereCastRadius; // Raio do SphereCast para detecção de paredes.
    public float maxWallLookAngle; // Ângulo máximo entre a direção do personagem e a normal da parede para permitir escalada.
    private float wallLookAngle; // Ângulo atual calculado entre a direção e a parede.

    private RaycastHit frontWallHit; // Armazena os dados do impacto quando uma parede é detectada.
    private bool wallFront; // Indica se há uma parede à frente do personagem.

    private Transform lastWall; // Guarda a última parede detectada.
    private Vector3 lastWallNormal; // Guarda a normal (direção) da última parede detectada.
    public float minWallNormalAngleChange; // Mínima diferença de ângulo entre paredes para resetar a escalada.

    // ── Variáveis para o estado de saída da parede ──
    [Header("Exiting")]
    public bool exitingWall; // Indica se o personagem está saindo da parede.
    public float exitWallTime; // Tempo para completar a saída da parede.
    private float exitWallTimer; // Temporizador para controlar a saída.

    // ── Função Update: chamada a cada frame ──
    private void Update()
    {
        // Checa se há parede à frente e atualiza as variáveis de estado.
        WallCheck();
        // Gerencia os estados: escalando, saindo da parede, etc.
        StateMachine();

        // Se o personagem está escalando e não está saindo da parede, aplica o movimento de escalada.
        if (climbing && !exitingWall)
            ClimbingMovement();
    }

    // ── Função que gerencia os estados da escalada ──
    private void StateMachine()
    {
        // Se há parede à frente, o jogador pressiona "W", o ângulo está adequado e não está saindo da parede...
        if (wallFront && Input.GetKey(KeyCode.W) && wallLookAngle < maxWallLookAngle && !exitingWall)
        {
            // Se não estiver escalando e ainda houver tempo, inicia a escalada.
            if (!climbing && climbTimer > 0)
                StartClimbing();

            // Enquanto houver tempo de escalada, o temporizador é decrementado.
            if (climbTimer > 0)
                climbTimer -= Time.deltaTime;

            // Se o tempo acabar, a escalada é interrompida.
            if (climbTimer < 0)
                StopClimbing();
        }
        // Se o personagem está no estado de sair da parede...
        else if (exitingWall)
        {
            // Se estiver escalando, para a escalada.
            if (climbing)
                StopClimbing();

            // Decrementa o temporizador de saída.
            if (exitWallTimer > 0)
                exitWallTimer -= Time.deltaTime;

            // Quando o tempo acabar, finaliza o estado de saída.
            if (exitWallTimer < 0)
                exitingWall = false;
        }
        else
        {
            // Se não cumprir as condições para escalada ou saída, e estiver escalando, para a escalada.
            if (climbing)
                StopClimbing();
        }

        // Verifica se o jogador pressionou a tecla de pulo e ainda tem pulos disponíveis para realizar um pulo de escalada.
        if (wallFront && Input.GetKeyDown(jumpKey) && climbJumpsLeft > 0)
            ClimbJump();
    }

    // ── Função para detectar se há uma parede à frente ──
    private void WallCheck()
    {
        // Utiliza um SphereCast para detectar paredes:
        // - A partir da posição do personagem.
        // - Com um raio definido.
        // - Na direção que o personagem está olhando.
        // - Até uma distância máxima definida.
        // - Apenas colide com objetos que estão na camada "whatIsWall".
        wallFront = Physics.SphereCast(transform.position, sphereCastRadius, orientation.forward, out frontWallHit, detectionLength, whatIsWall);

        // Calcula o ângulo entre a direção do personagem e a normal da parede detectada (a "face" da parede).
        wallLookAngle = Vector3.Angle(orientation.forward, -frontWallHit.normal);

        // Verifica se a parede detectada é nova ou se a mudança de ângulo é significativa em relação à última parede.
        bool newWall = frontWallHit.transform != lastWall || Mathf.Abs(Vector3.Angle(lastWallNormal, frontWallHit.normal)) > minWallNormalAngleChange;

        // Se há uma parede à frente e ela é nova ou o personagem está no chão, reseta o tempo de escalada e os pulos disponíveis.
        if ((wallFront && newWall) || pm.grounded)
        {
            climbTimer = maxClimbTime;
            climbJumpsLeft = climbJumps;
        }
    }

    // ── Função para iniciar a escalada ──
    private void StartClimbing()
    {
        climbing = true;        // Ativa o estado de escalada.
        pm.climbing = true;     // Informa ao script de movimento do jogador que ele está escalando.

        // Registra a parede atual e sua normal para controle e futuras comparações.
        lastWall = frontWallHit.transform;
        lastWallNormal = frontWallHit.normal;
    }

    // ── Função que aplica o movimento de escalada ──
    private void ClimbingMovement()
    {
        // Altera a velocidade vertical do rigidbody para a velocidade de escalada definida.
        // As velocidades horizontal e de profundidade são mantidas.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, climbSpeed, rb.linearVelocity.z);
    }

    // ── Função para parar a escalada ──
    private void StopClimbing()
    {
        climbing = false;       // Desativa o estado de escalada.
        pm.climbing = false;    // Informa ao script de movimento que a escalada terminou.
    }

    // ── Função que realiza o pulo durante a escalada ──
    private void ClimbJump()
    {
        exitingWall = true;          // Sinaliza que o personagem está saindo da parede.
        exitWallTimer = exitWallTime;  // Reseta o temporizador de saída.

        // Calcula a força do pulo combinando uma força para cima e uma força para trás (na direção oposta à parede).
        Vector3 forceToApply = transform.up * climbJumpUpForce + frontWallHit.normal * climbJumpBackForce;

        // Reseta a velocidade vertical para 0 para não acumular velocidade indesejada.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        // Aplica a força calculada usando o modo impulso (muda instantaneamente a velocidade).
        rb.AddForce(forceToApply, ForceMode.Impulse);

        // Diminui a quantidade de pulos disponíveis.
        climbJumpsLeft--;
    }
}
