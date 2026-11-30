using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float velocidade = 5f;
    public float velocidadeRotacao = 720f;

    [Header("Escolher Jogador")]
    public bool ehJogador1 = true; // Marca esta caixa no Robô 1, desmarca no Robô 2

    private CharacterController controller;
    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        Vector2 inputMovimento = Vector2.zero;

        // Se for o Jogador 1, usa WASD. Se for o Jogador 2, usa as Setas.
        if (ehJogador1)
        {
            if (Keyboard.current.wKey.isPressed) inputMovimento.y += 1;
            if (Keyboard.current.sKey.isPressed) inputMovimento.y -= 1;
            if (Keyboard.current.aKey.isPressed) inputMovimento.x -= 1;
            if (Keyboard.current.dKey.isPressed) inputMovimento.x += 1;
        }
        else
        {
            if (Keyboard.current.upArrowKey.isPressed) inputMovimento.y += 1;
            if (Keyboard.current.downArrowKey.isPressed) inputMovimento.y -= 1;
            if (Keyboard.current.leftArrowKey.isPressed) inputMovimento.x -= 1;
            if (Keyboard.current.rightArrowKey.isPressed) inputMovimento.x += 1;
        }

        bool estaAndando = inputMovimento.sqrMagnitude > 0.01f;

        // Movimentação
        if (estaAndando)
        {
            Vector3 direcao = new Vector3(inputMovimento.x, 0f, inputMovimento.y);

            if (controller != null)
            {
                controller.Move(direcao * velocidade * Time.deltaTime);
            }
            else
            {
                transform.Translate(direcao * velocidade * Time.deltaTime, Space.World);
            }

            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacaoAlvo, velocidadeRotacao * Time.deltaTime);
        }

        // Animação segura (só ativa se o parâmetro existir)
        if (animator != null)
        { foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "IsWalking")
                {
                    animator.SetBool("IsWalking", estaAndando);
                }
            }
        }
    }
}
