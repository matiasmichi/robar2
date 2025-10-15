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
    public float copAlertRadius = 4f; // alert from other cops chasing player
    public float copAlertLineOfSightCheckHeight = 0.5f;
    public float activeChaseRange = 6f;

    [Header("Failed Steal Alert")]
    public float noticeFailedStealRadius = 10f; // radius to notice failed steals

    [Header("Return Settings")]
    public float returnSpeed = 2f;
    public float offscreenTeleportDelay = 3f;

    private Transform playerTarget;
    private bool isChasing = false;
    private float loseTimer = 0f;

    private Vector3 originalPosition;
    private float offscreenTimer = 0f;
    private Camera mainCam;

    private bool stunnedBySmoke = false; // for smoke grenade

    void Start()
    {
        originalPosition = transform.position;
        mainCam = Camera.main;
    }

    void Update()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        if (!isChasing)
        {
            DetectNearbyChasingCops();
            HandleReturnToPosition();
            return;
        }

        if (playerTarget == null) return;

        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= arrestDistance)
        {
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

        Vector3 dir = (playerTarget.position - transform.position).normalized;
        transform.position += dir * chaseSpeed * Time.deltaTime;
    }

    private void HandleReturnToPosition()
    {
        float distToOrigin = Vector3.Distance(transform.position, originalPosition);
        if (distToOrigin < 0.1f) return;

        if (mainCam == null) mainCam = Camera.main;
        Vector3 viewportPos = mainCam.WorldToViewportPoint(transform.position);
        bool isOnScreen = viewportPos.x >= 0 && viewportPos.x <= 1 &&
                          viewportPos.y >= 0 && viewportPos.y <= 1 &&
                          viewportPos.z > 0;

        if (!isOnScreen)
        {
            offscreenTimer += Time.deltaTime;
            if (offscreenTimer >= offscreenTeleportDelay)
            {
                transform.position = originalPosition;
                offscreenTimer = 0f;
            }
        }
        else
        {
            offscreenTimer = 0f;
            Vector3 dir = (originalPosition - transform.position).normalized;
            transform.position += dir * returnSpeed * Time.deltaTime;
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
        Debug.Log($"{name} started chasing!");
    }

    private void StopChasing()
    {
        Debug.Log($"{name} lost sight of the player.");
        isChasing = false;
        playerTarget = null;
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

    // NEW: stop chasing temporarily for smoke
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
        playerTarget = null;

        yield return new WaitForSeconds(duration);

        if (wasChasing) isChasing = true;
        stunnedBySmoke = false;
    }

    // NEW: check if this cop should be alerted by a failed steal
    public void CheckFailedStealAlert(Vector3 failedStealPosition, PlayerController player)
    {
        float dist = Vector3.Distance(transform.position, failedStealPosition);
        if (dist <= noticeFailedStealRadius)
        {
            ChasePlayer(player.transform);
        }
    }
}
