using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Stealing")]
    public float interactRadius = 1.5f;
    public KeyCode interactKey = KeyCode.E;
    public float stealCooldown = 0.8f;
    private bool canSteal = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        if (canSteal && Input.GetKeyDown(interactKey))
        {
            TrySteal();
        }
    }

    void FixedUpdate()
    {
        rb.velocity = moveInput.normalized * moveSpeed;
    }

    void TrySteal()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius);
        foreach (var hit in hits)
        {
            var npc = hit.GetComponent<NPCBehavior>();
            if (npc != null)
            {
                canSteal = false;
                npc.OnAttemptSteal(this);
                Invoke(nameof(ResetSteal), stealCooldown);
                return;
            }
        }
    }

    void ResetSteal()
    {
        canSteal = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
