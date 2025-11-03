using UnityEngine;
using System.Collections;

public class PoliceBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float chaseSpeed = 4f;
    public float arrestDistance = 0.5f;
    public float loseSightDistance = 8f;
    public float loseTime = 3f;

    [Header("Awareness")]
    public float copAlertRadius = 4f;
    public float copAlertLineOfSightCheckHeight = 0.5f;
    public float activeChaseRange = 6f;

    [Header("Failed Steal Alert")]
    public float noticeFailedStealRadius = 10f;

    [Header("Return Settings")]
    public float returnSpeed = 2f;
    public float offscreenTeleportDelay = 3f;

    [Header("Sprite References")]
    public Transform spriteTransform;
    public Animator spriteAnimator;

    private Transform playerTarget;
    private bool isChasing = false;
    private float loseTimer = 0f;

    private Vector3 originalPosition;
    private float offscreenTimer = 0f;
    private Camera mainCam;

    private bool stunnedBySmoke = false;
    private Rigidbody2D rb;

    void Start()
    {
        originalPosition = transform.position;
        mainCam = Camera.main;
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    void Update()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        if (!isChasing)
        {
            DetectNearbyChasingCops();
            return;
        }

        if (playerTarget == null)
        {
            UpdateAnimation(false);
            if (rb != null) rb.velocity = Vector2.zero;
            return;
        }

        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= arrestDistance)
        {
            if (rb != null) rb.velocity = Vector2.zero;
            ArrestPlayer();
            return;
        }

        if (distance > loseSightDistance)
        {
            loseTimer += Time.deltaTime;
            if (loseTimer >= loseTime)
            {
                StopChasing();
                return;
            }
        }
        else
        {
            loseTimer = 0f;
        }

        UpdateAnimation(true);

        Vector3 dir = (playerTarget.position - transform.position).normalized;
        RotateSprite(dir);
    }

    void FixedUpdate()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        if (stunnedBySmoke)
        {
            return; // Smoke movement handled in coroutine
        }

        if (!isChasing)
        {
            HandleReturnToPosition();
            return;
        }

        if (playerTarget != null && isChasing)
        {
            Vector2 dir = (playerTarget.position - transform.position).normalized;
            if (rb != null)
            {
                rb.velocity = dir * chaseSpeed;
            }
        }
    }

    private void HandleReturnToPosition()
    {
        float distToOrigin = Vector3.Distance(transform.position, originalPosition);
        if (distToOrigin < 0.1f)
        {
            UpdateAnimation(false);
            if (rb != null) rb.velocity = Vector2.zero;
            offscreenTimer = 0f;
            return;
        }

        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null) return;
        }

        Vector3 viewportPos = mainCam.WorldToViewportPoint(transform.position);
        bool isOnScreen = viewportPos.x >= 0 && viewportPos.x <= 1 &&
                          viewportPos.y >= 0 && viewportPos.y <= 1 &&
                          viewportPos.z > 0;

        bool isFarFromOrigin = distToOrigin > loseSightDistance;

        Vector2 dir = (originalPosition - transform.position).normalized;

        if (isFarFromOrigin && !isOnScreen)
        {
            offscreenTimer += Time.deltaTime;
            if (offscreenTimer >= offscreenTeleportDelay)
            {
                transform.position = originalPosition;
                offscreenTimer = 0f;
                UpdateAnimation(false);
                if (rb != null) rb.velocity = Vector2.zero;
            }
            else
            {
                if (rb != null) rb.velocity = dir * returnSpeed;
                UpdateAnimation(true);
                RotateSprite(dir);
            }
        }
        else
        {
            offscreenTimer = 0f;
            if (rb != null)
            {
                rb.velocity = dir * returnSpeed;
            }
            UpdateAnimation(true);
            RotateSprite(dir);
        }
    }

    public void ChasePlayer(Transform player)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver() || stunnedBySmoke)
            return;

        playerTarget = player;
        if (isChasing) return;

        isChasing = true;
        loseTimer = 0f;
        UpdateAnimation(true);
        Debug.Log($"{name} started chasing!");
    }

    private void StopChasing()
    {
        Debug.Log($"{name} lost sight of the player.");
        isChasing = false;
        playerTarget = null;
        UpdateAnimation(false);
        if (rb != null) rb.velocity = Vector2.zero;
    }

    private void ArrestPlayer()
    {
        Debug.Log($"{name} arrested the player!");
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnPlayerArrested();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isChasing && other.CompareTag("Player"))
        {
            ArrestPlayer();
        }
    }

    private void DetectNearbyChasingCops()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.policeUnits == null)
            return;

        foreach (var otherCop in LevelManager.Instance.policeUnits)
        {
            if (otherCop == null || otherCop == this) continue;
            if (!otherCop.IsChasing()) continue;

            Transform player = otherCop.GetPlayerTarget();
            if (player == null) continue;

            float otherCopPlayerDist = Vector3.Distance(otherCop.transform.position, player.position);
            if (otherCopPlayerDist > activeChaseRange) continue;

            float dist = Vector3.Distance(transform.position, otherCop.transform.position);
            if (dist > copAlertRadius) continue;

            if (!HasLineOfSightTo(otherCop.transform)) continue;

            ChasePlayer(player);
            break;
        }
    }

    private bool HasLineOfSightTo(Transform target)
    {
        Vector2 origin = transform.position + Vector3.up * copAlertLineOfSightCheckHeight;
        Vector2 targetPos = target.position + Vector3.up * copAlertLineOfSightCheckHeight;
        Vector2 dir = targetPos - origin;
        float dist = dir.magnitude;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir.normalized, dist);
        if (hit.collider == null)
            return true;

        return hit.collider.transform == target || hit.collider.transform == transform;
    }

    public bool IsChasing() => isChasing;
    public Transform GetPlayerTarget() => playerTarget;

    public void StopChasingForDuration(float duration)
    {
        if (stunnedBySmoke) return;
        StartCoroutine(SmokeStun(duration));
    }

    private IEnumerator SmokeStun(float duration)
    {
        stunnedBySmoke = true;
        bool wasChasing = isChasing;
        isChasing = false;

        // Gentle push back effect for the entire smoke duration
        if (playerTarget != null)
        {
            Vector2 stunDirection = -(playerTarget.position - transform.position).normalized;
            float stunTimer = 0f;

            while (stunTimer < duration)
            {
                stunTimer += Time.deltaTime;
                if (rb != null)
                    rb.velocity = stunDirection * chaseSpeed * 0.1f; // Much slower backwards movement
                yield return null;
            }
        }
        else
        {
            // If no player target, just wait without movement
            yield return new WaitForSeconds(duration);
        }

        if (rb != null) rb.velocity = Vector2.zero;
        UpdateAnimation(false);

        // After stun, they should return to original position like when losing chase
        if (wasChasing)
        {
            isChasing = false; // Don't resume chase, make them return to position
            playerTarget = null;
        }
        stunnedBySmoke = false;
    }

    public void CheckFailedStealAlert(Vector3 failedStealPosition, PlayerController player)
    {
        float dist = Vector3.Distance(transform.position, failedStealPosition);
        if (dist <= noticeFailedStealRadius)
        {
            ChasePlayer(player.transform);
        }
    }

    private void UpdateAnimation(bool running)
    {
        if (spriteAnimator != null)
            spriteAnimator.SetBool("isRunning", running);
    }

    private void RotateSprite(Vector3 dir)
    {
        if (dir.magnitude < 0.05f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        if (spriteTransform != null)
            spriteTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        else
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
