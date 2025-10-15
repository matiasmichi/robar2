using UnityEngine;

public class PoliceBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float chaseSpeed = 4f;
    public float arrestDistance = 0.5f;
    public float loseSightDistance = 8f;   // distance after which police start losing you
    public float loseTime = 3f;            // seconds police must not see you to give up

    private Transform playerTarget;
    private bool isChasing = false;
    private float loseTimer = 0f;

    private void Update()
    {
        // Stop all police movement if the game is over
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        if (!isChasing || playerTarget == null) return;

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

        // Move toward player
        Vector3 direction = (playerTarget.position - transform.position).normalized;
        transform.position += direction * chaseSpeed * Time.deltaTime;
    }

    public void ChasePlayer(Transform player)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        playerTarget = player;
        isChasing = true;
        loseTimer = 0f;
        Debug.Log($"{name} is now chasing the player!");
    }

    public void AlertToPosition(Vector2 pos)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        // Could add investigate movement here later
        isChasing = false;
        playerTarget = null;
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

        // Trigger LevelManager's Game Over instead of reloading scene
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
}
