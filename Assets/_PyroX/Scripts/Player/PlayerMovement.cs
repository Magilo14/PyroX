using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;

    private CharacterController characterController;

    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.2f;

    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 input = Keyboard.current == null
            ? Vector2.zero
            : new Vector2(
                (Keyboard.current.dKey.isPressed ? 1f : 0f) -
                (Keyboard.current.aKey.isPressed ? 1f : 0f),

                (Keyboard.current.wKey.isPressed ? 1f : 0f) -
                (Keyboard.current.sKey.isPressed ? 1f : 0f)
            );

        Vector3 moveDirection =
            transform.right * input.x +
            transform.forward * input.y;

        bool isRunning = Keyboard.current != null &&
                         Keyboard.current.leftShiftKey.isPressed;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Se estiver no chão, mantém uma pequena força para baixo
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Salto
        if (characterController.isGrounded &&
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        // Gravidade
        verticalVelocity += gravity * Time.deltaTime;

        // Junta movimento horizontal + vertical
        Vector3 finalMovement =
            moveDirection.normalized * currentSpeed +
            Vector3.up * verticalVelocity;

        // Apenas UM Move por frame
        characterController.Move(
            finalMovement * Time.deltaTime
        );
    }
}