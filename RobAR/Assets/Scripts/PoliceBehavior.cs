using UnityEngine;
using UnityEngine.SceneManagement;

public class PoliceBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float chaseSpeed = 4f;
    public float arrestDistance = 0.5f;
    public float loseSightDistance = 8f;     // distance after which police start losing you
    public float loseTime = 3f;              // seconds police must not see you to give up

    private Transform playerTarget;
    private bool isChasing = false;
    private float loseTimer = 0f;

    private void Update()
    {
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
        playerTarget = player;
        isChasing = true;
        loseTimer = 0f;
        Debug.Log("Police now chasing player!");
    }

    public void AlertToPosition(Vector2 pos)
    {
        // You could add investigate behavior later
        isChasing = false;
        playerTarget = null;
    }

    private void StopChasing()
    {
        Debug.Log("Police lost sight of player.");
        isChasing = false;
        playerTarget = null;
    }

    private void ArrestPlayer()
    {
        Debug.Log("Player arrested!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //  Only arrest the player if police is actually chasing
        if (isChasing && other.CompareTag("Player"))
        {
            ArrestPlayer();
        }
    }
}
