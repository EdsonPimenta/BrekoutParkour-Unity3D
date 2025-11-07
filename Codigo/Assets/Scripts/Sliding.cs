using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Essa classe gerencia a mecânica de deslize (slide) do personagem.
public class Sliding : MonoBehaviour
{
    // ── Referências ──
    [Header("References")]
    public Transform orientation; // Define a direção que o personagem está olhando (para aplicar movimento de deslize).
    public Transform playerObj; // Objeto que representa o jogador (usado para ajustar sua escala).
    private Rigidbody rb; // Componente de física responsável pelo movimento.
    private PlayerMovement pm; // Referência ao script de movimento do jogador, que contém estados e funções relacionadas.

    // ── Configurações do Deslize ──
    [Header("Sliding")]
    public float maxSlideTime; // Tempo máximo que o deslize pode durar.
    public float slideForce; // Força aplicada para impulsionar o personagem enquanto desliza.
    private float slideTimer; // Contador para controlar a duração do deslize.

    public float slideYScale; // Escala vertical do jogador durante o deslize (para simular abaixar).
    public float slideCooldown; // Tempo de espera entre slides
    private float cooldownTimer; // Contador para o cooldown

    private float startYScale; // Armazena a escala original do jogador para restaurar após o deslize.

    // ── Configurações de Input ──
    [Header("Input")]
    public KeyCode slideKey = KeyCode.LeftControl; // Tecla usada para iniciar o deslize.
    private float horizontalInput; // Armazena o input horizontal (A/D ou seta esquerda/direita).
    private float verticalInput; // Armazena o input vertical (W/S ou seta cima/baixo).

    // ── Inicialização ──
    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Pega o componente Rigidbody presente no objeto.
        pm = GetComponent<PlayerMovement>(); // Pega o script PlayerMovement presente no objeto.
        startYScale = playerObj.localScale.y; // Guarda a escala vertical original do jogador.

        cooldownTimer = slideCooldown; // Disponibilizar o Sliding
    }

    // ── Atualizações a cada frame ──
    private void Update()
    {
        // Atualiza os inputs do jogador para saber em qual direção ele está se movendo.
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (cooldownTimer >= slideCooldown)
        {
            // Verifica se o jogador pressionou a tecla de deslize, está se movendo e não está wallrunning, e está no chão.
            if (Input.GetKeyDown(slideKey) && (horizontalInput != 0 || verticalInput != 0) && pm.state != PlayerMovement.MovementState.wallrunning && pm.grounded)
                StartSlide();

            // Se o jogador soltar a tecla de deslize e estiver deslizando, encerra o deslize.
            if (Input.GetKeyUp(slideKey) && pm.sliding)
                StopSlide();
        }
        else
        {
            cooldownTimer += Time.deltaTime;
        }
    }

    // ── Atualização de física ──
    private void FixedUpdate()
    {
        // Se o estado do jogador for deslizando, aplica o movimento de deslize.
        if (pm.sliding)
            SlidingMovement();
    }

    // ── Função para iniciar o deslize ──
    private void StartSlide()
    {
        pm.sliding = true; // Define o estado do jogador como deslizando.

        // Altera a escala vertical do objeto do jogador para simular que ele se abaixou.
        playerObj.localScale = new Vector3(playerObj.localScale.x, slideYScale, playerObj.localScale.z);
        // Adiciona uma força para baixo para garantir que o jogador fique mais "colado" ao chão ao deslizar.
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);

        // Inicializa o temporizador do deslize.
        slideTimer = maxSlideTime;

        // Cooldown para nao spamar slide
        cooldownTimer = 0f;
    }

    // ── Função que aplica o movimento enquanto deslizando ──
    private void SlidingMovement()
    {
        // Calcula a direção do movimento baseado na orientação e nos inputs do jogador.
        Vector3 inputDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // Se o jogador não estiver em uma inclinação ou se a velocidade vertical não for muito negativa (ou seja, não está caindo muito rápido)...
        if(!pm.OnSlope() || rb.linearVelocity.y > -0.1f)
        {
            // Aplica uma força no Rigidbody na direção do input para impulsionar o deslize.
            rb.AddForce(inputDirection.normalized * slideForce, ForceMode.Force);

            // Decrementa o tempo do deslize conforme o tempo passa.
            slideTimer -= Time.deltaTime;
        }
        else
        {
            // Se estiver em uma inclinação, utiliza uma direção ajustada pela inclinação da rampa.
            rb.AddForce(pm.GetSlopeMoveDirection(inputDirection) * slideForce, ForceMode.Force);
        }

        // Se o temporizador de deslize acabar, encerra o deslize.
        if (slideTimer <= 0)
            StopSlide();
    }

    // ── Função para parar o deslize ──
    private void StopSlide()
    {
        pm.sliding = false; // Atualiza o estado do jogador, indicando que ele não está mais deslizando.

        // Restaura a escala vertical original do jogador.
        playerObj.localScale = new Vector3(playerObj.localScale.x, startYScale, playerObj.localScale.z);
    }
}
