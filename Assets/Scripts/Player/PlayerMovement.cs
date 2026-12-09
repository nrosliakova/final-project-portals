using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    private CharacterController characterController;
    private float verticalSpeed;
    private Vector3 launchVelocity;
    private float launchGrace;

    [SerializeField] private float launchGroundDeceleration = 30f;
    [SerializeField] private float launchAirDeceleration = 1f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    public void Teleport(Vector3 capsuleCenter, Quaternion turn)
    {
        Quaternion rotation = turn * transform.rotation;
        launchVelocity = turn * launchVelocity;
        Vector3 centerOffset = Vector3.Scale(characterController.center, transform.lossyScale);

        characterController.enabled = false;
        transform.SetPositionAndRotation(capsuleCenter - rotation * centerOffset, rotation);
        verticalSpeed = 0f;
        characterController.enabled = true;
    }

    /// <summary>Launches the player: horizontal part keeps carrying in the air, vertical part replaces vertical speed.</summary>
    public void Launch(Vector3 velocity)
    {
        launchVelocity = new Vector3(velocity.x, 0f, velocity.z);
        verticalSpeed = velocity.y;
        launchGrace = 0.15f;
    }

    public void ResetVerticalSpeed()
    {
        verticalSpeed = 0f;
    }

    private void Update()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector3 movement = Vector3.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                movement += transform.forward;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                movement -= transform.forward;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                movement += transform.right;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                movement -= transform.right;
            }
        }

        movement = movement.normalized * moveSpeed;

        UpdateLaunchVelocity();
        movement += launchVelocity;

        if (characterController.isGrounded && verticalSpeed < 0)
        {
            verticalSpeed = -2f;
        }

        if (characterController.isGrounded && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalSpeed = jumpSpeed;
        }

        verticalSpeed += gravity * Time.deltaTime;
        movement.y = verticalSpeed;

        characterController.Move(movement * Time.deltaTime);
    }

    private void UpdateLaunchVelocity()
    {
        if (launchVelocity == Vector3.zero) return;

        launchGrace -= Time.deltaTime;

        // Ignore the grounded flag right after launch (the controller is still touching the pad)
        bool onGround = launchGrace <= 0f && characterController.isGrounded;
        float deceleration = onGround ? launchGroundDeceleration : launchAirDeceleration;

        launchVelocity = Vector3.MoveTowards(launchVelocity, Vector3.zero, deceleration * Time.deltaTime);
    }
}
