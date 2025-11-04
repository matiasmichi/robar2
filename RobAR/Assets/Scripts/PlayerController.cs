using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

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

    [Header("Smoke Grenade")]
    public KeyCode smokeKey = KeyCode.G;
    public float smokeRadius = 5f;
    public float smokeDuration = 3f;
    public GameObject smokePrefab;
    public Image smokeCooldownUI;

    [Header("Animation & Sprite")]
    public Animator animator;
    public Transform spriteTransform; // assign the child sprite here

    [Header("Inventory")]
    public GameObject inventoryPanel;
    private bool isInventoryOpen = false;
    public InventoryUI inventoryUI;
    public Sprite smokeIcon;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Set up interpolation for smooth movement
        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        if (spriteTransform == null)
            spriteTransform = transform; // fallback in case no child assigned

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false); // make sure it starts hidden
    }

    void Start()
    {
        // Give one smoke grenade automatically when entering Scene 2
        if (SceneManager.GetActiveScene().name == "Scene 2")
        {
            if (inventoryUI != null)
            {
                inventoryUI.AddSmokeGrenade(); // adds 1 grenade
            }
        }
    }

    void Update()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        // --- Inventory toggle ---
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }

        if (isInventoryOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleInventory();
        }

        // Don't move or do actions while inventory is open
        if (isInventoryOpen)
            return;

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Animate
        if (animator != null)
            animator.SetBool("isRunning", moveInput.sqrMagnitude > 0.01f);

        // Rotate only the sprite, not the whole player
        RotateSprite(moveInput);

        // Stealing
        if (canSteal && Input.GetKeyDown(interactKey))
            TrySteal();

        // Smoke grenade usage (only if you have one)
        if ((SceneManager.GetActiveScene().name == "Scene 2" || SceneManager.GetActiveScene().name == "Scene 3") && Input.GetKeyDown(smokeKey))
        {
            if (inventoryUI != null && inventoryUI.UseSmokeGrenade())
            {
                StartCoroutine(UseSmokeGrenade());
            }
            else
            {
                Debug.Log(" No smoke grenades left!");
            }
        }

        // --- Test key for adding grenades ---
        
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (inventoryUI != null && smokeIcon != null)
                inventoryUI.AddItem(smokeIcon, "Granada de humo");
        }
        
    }

    void FixedUpdate()
    {
        if (!isInventoryOpen)
            rb.velocity = moveInput.normalized * moveSpeed;
        else
            rb.velocity = Vector2.zero;
    }

    private void RotateSprite(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.01f) return; // not moving
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f; // default sprite looks up
        spriteTransform.rotation = Quaternion.Euler(0f, 0f, angle);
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

    void ResetSteal() => canSteal = true;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }

    private IEnumerator UseSmokeGrenade()
    {
        if (smokePrefab != null)
        {
            GameObject smoke = Instantiate(smokePrefab, transform.position, Quaternion.identity);
            smoke.transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
            Destroy(smoke, smokeDuration);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, smokeRadius);
        foreach (var hit in hits)
        {
            PoliceBehavior police = hit.GetComponent<PoliceBehavior>();
            if (police != null && police.IsChasing())
                police.StopChasingForDuration(smokeDuration);
        }

        yield return null;
    }

    // --- Inventory toggle function ---
    private void ToggleInventory()
    {
        if (inventoryPanel == null) return;

        isInventoryOpen = !isInventoryOpen;
        inventoryPanel.SetActive(isInventoryOpen);
        Time.timeScale = isInventoryOpen ? 0f : 1f;
    }
}
