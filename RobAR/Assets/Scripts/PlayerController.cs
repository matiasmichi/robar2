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
    public GameObject smokePrefab; // optional visual effect
    public Image smokeCooldownUI;  // optional UI fill image

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Stealing
        if (canSteal && Input.GetKeyDown(interactKey))
        {
            TrySteal();
        }

        // Smoke grenade (only in Level 2)
        if (SceneManager.GetActiveScene().name == "Scene 2" && canUseSmoke && Input.GetKeyDown(smokeKey))
        {
            StartCoroutine(UseSmokeGrenade());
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

    private IEnumerator UseSmokeGrenade()
    {
        canUseSmoke = false;

        // Spawn visual smoke effect
        if (smokePrefab != null)
        {
            GameObject smoke = Instantiate(smokePrefab, transform.position, Quaternion.identity);
            Destroy(smoke, smokeDuration);
        }

        // Affect nearby police
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, smokeRadius);
        foreach (var hit in hits)
        {
            PoliceBehavior police = hit.GetComponent<PoliceBehavior>();
            if (police != null && police.IsChasing())
            {
                police.StopChasingForDuration(smokeDuration);
            }
        }

        // Update cooldown UI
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
