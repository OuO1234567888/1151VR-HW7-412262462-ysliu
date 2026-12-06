using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls player movement on the arena plane, drives walk animations,
/// detects collected falling items, and notifies listeners (such as GameDirector).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerControl : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float turnSpeed = 720f;

    private Rigidbody rb;
    private Animator animator;
    private bool canControl = true;
    private Vector3 moveInput;

    private static readonly int IsWalkHash = Animator.StringToHash("isWalk");
    public AudioClip coinAudio;

    /// <summary>
    /// Fired whenever the player catches a falling item, passing its monetary value.
    /// </summary>
    public event Action<int> OnMoneyCollected;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        // Keep the character upright when colliding with arena walls.
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        if (!canControl)
        {
            moveInput = Vector3.zero;
            UpdateWalkAnimation(false);
            return;
        }

        Vector2 rawInput = ReadMovementInput();
        moveInput = new Vector3(rawInput.x, 0f, rawInput.y);
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        bool isMoving = moveInput.sqrMagnitude > 0.001f;
        UpdateWalkAnimation(isMoving);

        if (isMoving)
        {
            Quaternion targetRot = Quaternion.LookRotation(-moveInput, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        if (!canControl)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 targetVel = moveInput * moveSpeed;
        rb.linearVelocity = new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canControl)
        {
            return;
        }

        if (other.TryGetComponent<FallingItem>(out FallingItem item))
        {
            CollectItem(item);
        }
    }

    /// <summary>
    /// Collects the given falling item (if not already collected) and notifies subscribers.
    /// </summary>
    public void CollectItem(FallingItem item)
    {
        if (!canControl || item == null)
        {
            return;
        }

        if (item.TryCollect())
        {
            OnMoneyCollected?.Invoke(item.Value);
            GetComponent<AudioSource>().PlayOneShot(coinAudio);
        }
    }

    /// <summary>
    /// Enables or disables player movement and item collection.
    /// </summary>
    public void SetControlEnabled(bool enabled)
    {
        canControl = enabled;
        if (!enabled)
        {
            moveInput = Vector3.zero;
            UpdateWalkAnimation(false);
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
            }
        }
    }

    private void UpdateWalkAnimation(bool isWalking)
    {
        if (animator != null)
        {
            animator.SetBool(IsWalkHash, isWalking);
        }
    }

    private static Vector2 ReadMovementInput()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
        }

        if (input == Vector2.zero && Gamepad.current != null)
        {
            input = Gamepad.current.leftStick.ReadValue();
        }

        return input;
    }
}
