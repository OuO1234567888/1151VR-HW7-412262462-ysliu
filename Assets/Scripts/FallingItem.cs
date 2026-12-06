using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Controls a falling collectible item (e.g., Gold, Silver, or Copper coin).
/// Moves downward each frame, destroys itself when below the screen/arena,
/// and invokes pickup events when caught by the player.
/// </summary>
public class FallingItem : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private int value = 10;
    [SerializeField] private float fallSpeed = 3.5f;
    [SerializeField] private float rotateSpeed = 90f;
    [SerializeField] private float destroyY = -1.5f;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onCaught;

    private bool isCollected;

    public int Value => value;

    /// <summary>
    /// Invoked when this item is caught by the player, passing the item's monetary value.
    /// </summary>
    public event Action<int> OnCaught;

    /// <summary>
    /// Configures the fall speed at spawn time (typically called by CoinFactory).
    /// </summary>
    public void Initialize(float speed)
    {
        fallSpeed = Mathf.Max(0.1f, speed);
    }

    private void Update()
    {
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

        if (rotateSpeed != 0f)
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected)
        {
            return;
        }

        PlayerControl player = other.GetComponentInParent<PlayerControl>();
        if (player == null && other.CompareTag("Player"))
        {
            player = other.GetComponent<PlayerControl>();
        }

        if (player != null)
        {
            player.CollectItem(this);
        }
    }

    /// <summary>
    /// Marks the item as collected, triggers catch events, and destroys the object.
    /// Returns false if already collected.
    /// </summary>
    public bool TryCollect()
    {
        if (isCollected)
        {
            return false;
        }

        isCollected = true;
        OnCaught?.Invoke(value);
        onCaught?.Invoke(value);
        Destroy(gameObject);
        return true;
    }
}
