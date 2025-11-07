using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esse script gerencia o movimento do jogador, abrangendo várias mecânicas (andar, correr, pular, deslizar, wallrunning, etc).
public class PlayerMovement : MonoBehaviour
{
    // ── Configurações de Movimento ──
    [Header("Movement")]
    private float moveSpeed;                // Velocidade atual do jogador.
    public float maxYSpeed;                 // Velocidade para cima apos dash.
    public float walkSpeed;                 // Velocidade ao andar.
    public float sprintSpeed;               // Velocidade ao correr.
    public float slideSpeed;                // Velocidade ao deslizar.
    public float wallrunSpeed;              // Velocidade durante wallrunning.
    public float climbSpeed;                // Velocidade ao escalar.
    public float speedIncreaseMultiplier;   // Multiplicador usado para aumentar a velocidade suavemente.
    public float slopeIncreaseMultiplier;   // Multiplicador extra quando em uma inclinação.

    public float dashSpeed;                 // Velocidade do dash
    public float dashSpeedChangeFactor;     // Suavizar o dash
    public float groundDrag;                // Força de desaceleração quando o jogador está no chão.

    // ── Configurações de Pulo ──
    [Header("Jumping")]
    public float jumpForce;                 // Força aplicada ao pular.
    public float jumpCooldown;              // Tempo de espera entre pulos.
    public float airMultiplier;             // Multiplicador de força quando no ar.
    bool readyToJump;                       // Flag para controlar se o jogador pode pular novamente.

    // ── Configurações de Agachamento ──
    [Header("Crouching")]
    public float crouchSpeed;               // Velocidade quando agachado.
    public float crouchYScale;              // Escala vertical do jogador enquanto agachado.
    private float startYScale;              // Escala vertical original para restaurar após o agachamento.

    // ── Teclas de Atalho ──
    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space; // Tecla para pular.
    public KeyCode sprintKey = KeyCode.LeftShift; // Tecla para correr.
    public KeyCode crouchKey = KeyCode.LeftControl; // Tecla para agachar.

    // ── Verificação de Chão ──
    [Header("Ground Check")]
    public float playerHeight;              // Altura do jogador, usada para cálculos de verificação.
    public LayerMask whatIsGround;          // Camadas que serão consideradas como chão.
    public bool grounded;                   // Indica se o jogador está no chão.

    // ── Configurações para Tratamento de Inclinação ──
    [Header("Slope Handling")]
    public float maxSlopeAngle;             // Ângulo máximo permitido para considerar que o jogador está em uma inclinação.
    private RaycastHit slopeHit;            // Armazena o resultado do raycast para detectar a inclinação.
    private bool exitingSlope;              // Flag para indicar que o jogador está saindo de uma inclinação (para resetar certas forças).

    // ── Outras Referências ──
    [Header("References")]
    public Climbing climbingScript;         // Referência para o script de escalada.
    public Transform orientation;           // Indica a direção "frontal" do jogador, importante para o cálculo do movimento.

    // Variáveis de input e movimento
    float horizontalInput;                  // Input horizontal (A/D ou setas).
    float verticalInput;                    // Input vertical (W/S ou setas).
    Vector3 moveDirection;                  // Direção calculada com base no input e na orientação do jogador.

    Rigidbody rb;                           // Componente Rigidbody do jogador para controle de física.

    // ── Estados de Movimento ──
    public MovementState state;           // Estado atual do movimento do jogador.
    public enum MovementState
    {
        walking,
        sprinting,
        wallrunning,
        dashing,
        climbing,
        crouching,
        sliding,
        air
    }


    // Flags para estados específicos
    public bool dashing;
    public bool sliding;
    public bool wallrunning;
    public bool crouching;
    public bool climbing;

    // ── Inicialização ──
    private void Start()
    {
        rb = GetComponent<Rigidbody>();         // Obtém o componente Rigidbody.
        rb.freezeRotation = true;                 // Congela a rotação para evitar rotações indesejadas causadas pela física.
        readyToJump = true;                       // Inicialmente, o jogador pode pular.
        startYScale = transform.localScale.y;     // Armazena a escala original para uso no agachamento.
    }

    // ── Atualização a cada frame ──
    private void Update()
    {   
        // Desenha uma linha de debug para visualizar a verificação do chão.
        Debug.DrawLine(transform.position, transform.position + Vector3.down * (playerHeight * 0.5f + 0.3f), Color.red);

        // Verifica se o jogador está no chão utilizando um raycast para baixo.
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);

        // Processa os inputs do jogador.
        MyInput();
        // Controla a velocidade com base no estado.
        SpeedControl();
        // Define o estado atual de movimento (caminhando, correndo, deslizando, etc).
        StateHandler();

        // Se estiver no chão e sem dash, aplica um arrasto (drag) para desacelerar o movimento.
        if (grounded && state != MovementState.dashing)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }

    // ── Atualização de Física ──
    private void FixedUpdate()
    {
        // Aplica o movimento do jogador no FixedUpdate, que é indicado para física.
        MovePlayer();
    }

    // ── Processamento dos Inputs ──
    private void MyInput()
    {
        // Coleta os inputs horizontal e vertical.
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Se o jogador pressionar a tecla de pulo e estiver preparado e no chão, executa o pulo.
        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();
            // Chama o ResetJump após o cooldown para permitir novos pulos.
            Invoke(nameof(ResetJump), jumpCooldown);
        }

        // Se o jogador apertar a tecla de agachar:
        if (Input.GetKeyDown(crouchKey))
        {
            crouching = true;
            // Reduz a escala vertical para simular agachar.
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            // Aplica uma força para baixo para "prender" o jogador ao chão.
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        // Quando a tecla de agachar é liberada, restaura a escala original.
        if (Input.GetKeyUp(crouchKey))
        {
            crouching = false;
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }
    }

    // Flag para determinar se deve manter ou não o momentum ao mudar de velocidade
    public bool keepMomentum = false;
    private MovementState lastState;
    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;

    // ── Gerenciamento dos Estados de Movimento ──
    private void StateHandler()
    {
        // Verifica se o jogador está em estados especiais (escalando, wallrunning, deslizando, agachando, dash) e define a velocidade desejada
        if (dashing)
        {
            state = MovementState.dashing;
            desiredMoveSpeed = dashSpeed;
            speedChangeFactor = dashSpeedChangeFactor;
        }
        else if (climbing)
        {
            state = MovementState.climbing;
            desiredMoveSpeed = climbSpeed;
        }
        else if (wallrunning)
        {
            state = MovementState.wallrunning;
            desiredMoveSpeed = wallrunSpeed;
        }
        else if (sliding)
        {
            state = MovementState.sliding;
            // Se estiver em uma inclinação e não estiver subindo (velocidade vertical pequena), usa a velocidade de deslize.
            if (OnSlope() && rb.linearVelocity.y < 0.1f)
            {
                desiredMoveSpeed = slideSpeed;
                keepMomentum = true;
            }
            else
            {
                desiredMoveSpeed = sprintSpeed;
            }
        }
        else if (Input.GetKey(crouchKey))
        {
            state = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
            keepMomentum = false;
        }
        else if (grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;
        }
        else if (grounded)
        {
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }
        else
        {
            state = MovementState.air;

            if (desiredMoveSpeed < sprintSpeed)
            {
                desiredMoveSpeed = walkSpeed;
            }
            else
            {
                desiredMoveSpeed = sprintSpeed;
            } 
        }

        // Verifica se a velocidade desejada mudou em relação à última verificação.
        bool desiredMoveSpeedHasChanged = desiredMoveSpeed != lastDesiredMoveSpeed;

        // Verifica se estamos em dash
        if (lastState == MovementState.dashing) keepMomentum = true;

        // Se a velocidade desejada mudou e o momentum deve ser mantido, inicia uma interpolação suave para a nova velocidade.
        if (desiredMoveSpeedHasChanged)
        {
            if (keepMomentum)
            {
                StopAllCoroutines();
                StartCoroutine(SmoothlyLerpMoveSpeed());
            }
            else
            {
                // Se não houve mudança, define a velocidade atual igual à desejada.
                StopAllCoroutines();
                moveSpeed = desiredMoveSpeed;
            }
        }

        // Atualiza a última velocidade e estado desejada para futuras comparações.
        lastDesiredMoveSpeed = desiredMoveSpeed;
        lastState = state;
    }

    // ── Interpolação suave para ajustar a velocidade de movimento ──
    private float speedChangeFactor;
    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;

        // Boost para o dash
        float boostFactor = speedChangeFactor;

        // Enquanto o tempo acumulado for menor que a diferença entre as velocidades...
        while (time < difference)
        {
            // Interpola a velocidade de forma suave entre a velocidade inicial e a desejada.
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);
            

            // Se o jogador estiver em uma inclinação, ajusta o tempo com base no ângulo da rampa.
            if (OnSlope())
            {
                float slopeAngle = Vector3.Angle(Vector3.up, slopeHit.normal);
                float slopeAngleIncrease = 1 + (slopeAngle / 90f);
                time += Time.deltaTime * speedIncreaseMultiplier * slopeIncreaseMultiplier * slopeAngleIncrease;
            }
            else
                time += Time.deltaTime * speedIncreaseMultiplier * boostFactor;

            yield return null;
        }

        // Ao final da interpolação, define a velocidade igual à desejada.
        moveSpeed = desiredMoveSpeed;
        speedChangeFactor = 1f;
        keepMomentum = false;
    }

    // ── Função que aplica o movimento do jogador ──
    private void MovePlayer()
    {
        // Caso esteja no dash, não se move.
        if (state == MovementState.dashing) return;

        // Se o script de escalada estiver sinalizando que o jogador está saindo da parede, não move.
        if (climbingScript.exitingWall) return;
            
        // Calcula a direção do movimento com base na orientação e nos inputs do jogador.
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // Se o jogador estiver em uma inclinação e não estiver saindo dela:
        if (OnSlope() && !exitingSlope)
        {
            // Aplica força na direção ajustada para a inclinação.
            rb.AddForce(GetSlopeMoveDirection(moveDirection) * moveSpeed * 20f, ForceMode.Force);

            // Se houver velocidade vertical positiva (subindo), aplica força para corrigir.
            if (rb.linearVelocity.y > 0)
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
        }
        // Se estiver no chão (não inclinado), aplica força normal na direção do movimento.
        else if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        // Se estiver no ar, aplica uma força com multiplicador para dar sensação de controle.
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);

        // Se não estiver wallrunning, controla a aplicação da gravidade em função da inclinação.
        if (!wallrunning)
            rb.useGravity = !OnSlope();
    }

    // ── Função para limitar a velocidade do jogador ──
    private void SpeedControl()
    {
        // Se o jogador estiver em uma inclinação e não estiver saindo dela:
        if (OnSlope() && !exitingSlope)
        {
            // Se a velocidade total for maior que a velocidade permitida, limita a velocidade.
            if (rb.linearVelocity.magnitude > moveSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
        }
        else
        {
            // Calcula a velocidade "plana" (desconsiderando o componente vertical).
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            
            // Se a velocidade plana for maior que a permitida, a limita.
            if (flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
            }
        }

        if (maxYSpeed != 0 && rb.linearVelocity.y > maxYSpeed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, maxYSpeed, rb.linearVelocity.z);
        }
    }

    // ── Função para realizar o pulo ──
    private void Jump()
    {
        // Sinaliza que o jogador está saindo de uma inclinação para que as correções sejam aplicadas.
        exitingSlope = true;

        // Zera a velocidade vertical para evitar acumular impulso indesejado.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Aplica uma força para cima com o modo Impulse, resultando em um pulo.
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    // ── Reseta o pulo para permitir novos pulos após o cooldown ──
    private void ResetJump()
    {
        readyToJump = true;
        // Ao resetar, permite que o jogador saia de uma inclinação.
        exitingSlope = false;
    }

    // ── Função que verifica se o jogador está em uma inclinação ──
    public bool OnSlope()
    {
        // Realiza um raycast para baixo para detectar a superfície abaixo.
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
        {
            // Calcula o ângulo entre a superfície e o vetor "up".
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            // Retorna true se o ângulo for menor que o máximo permitido e não for 0.
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;
    }

    // ── Função que ajusta a direção do movimento conforme a inclinação ──
    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        // Projeta o vetor de movimento no plano definido pela normal da superfície e o normaliza.
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }
}
