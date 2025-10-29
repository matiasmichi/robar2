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
    public float smokeCooldown = 60f;
    private bool canUseSmoke = true;
    public float smokeRadius = 5f;
    public float smokeDuration = 3f;
    public GameObject smokePrefab;
    public Image smokeCooldownUI;

    [Header("Animation & Sprite")]
    public Animator animator;
    public Transform spriteTransform; // assign the child sprite here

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
    }

    void Update()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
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

        // Smoke grenade
        if (SceneManager.GetActiveScene().name == "Scene 2" && canUseSmoke && Input.GetKeyDown(smokeKey))
            StartCoroutine(UseSmokeGrenade());
    }

    void FixedUpdate()
    {
        rb.velocity = moveInput.normalized * moveSpeed;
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
        canUseSmoke = false;

        if (smokePrefab != null)
        {
            GameObject smoke = Instantiate(smokePrefab, transform.position, Quaternion.identity);
            Debug.Log("Granada de humo instanciada: " + smoke.name);
            Destroy(smoke, smokeDuration);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, smokeRadius);
        foreach (var hit in hits)
        {
            PoliceBehavior police = hit.GetComponent<PoliceBehavior>();
            if (police != null && police.IsChasing())
                police.StopChasingForDuration(smokeDuration);
        }

        float timer = 0f;
        while (timer < smokeCooldown)
        {
            timer += Time.deltaTime;
            if (smokeCooldownUI != null)
                smokeCooldownUI.fillAmount = timer / smokeCooldown;
            yield return null;
        }

        canUseSmoke = true;
        if (smokeCooldownUI != null)
            smokeCooldownUI.fillAmount = 1f;
    }
}