using UnityEngine;
using System.Collections;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class NPCBehavior : MonoBehaviour
{
    [Header("Vision Settings")]
    public float viewDistance = 3f;
    public float viewAngle = 50f;
    public Transform eyes;

    [Header("Stealing Settings")]
    public bool canBeStolen = true;
    public float stealCooldown = 2f;
    [Range(0f, 1f)] public float callPoliceChance = 0.5f;
    [Range(0f, 1f)] public float alertness = 0.5f;

    [Header("Patrol Settings")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTime = 1f;

    [Header("Money Settings")]
    public int lootAmount;

    private int currentWaypoint = 0;
    private bool isWaiting = false;
    private bool isStolenFrom = false;

    private Mesh visionConeMesh;
    private MeshRenderer visionRenderer;
    private MeshFilter visionFilter;

    private Vector2 lastMoveDirection = Vector2.right;

    [Header("Floating Text")]
    public GameObject floatingTextPrefab;

    private void Start()
    {
        if (eyes == null) eyes = transform;
        SetupVisionCone();

        // Assign random loot (1000, 1500, 2000)
        int[] possibleLoots = { 1000, 1500, 2000 };
        lootAmount = possibleLoots[Random.Range(0, possibleLoots.Length)];
    }

    private void Update()
    {
        Patrol();
        UpdateVisionCone();
    }

    void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0 || isWaiting) return;

        Transform target = waypoints[currentWaypoint];
        Vector2 toTarget = target.position - transform.position;
        float dist = toTarget.magnitude;
        if (dist < 0.001f) return;

        Vector2 dir = toTarget.normalized;

        transform.position += (Vector3)(dir * moveSpeed * Time.deltaTime);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = dir.x < 0f;
        }

        if (dir.sqrMagnitude > 0.001f)
            lastMoveDirection = dir;

        if (dist < 0.1f)
            StartCoroutine(WaitBeforeNextWaypoint());
    }

    IEnumerator WaitBeforeNextWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        isWaiting = false;
    }

    public void OnAttemptSteal(PlayerController player)
    {
        if (!canBeStolen) return;

        Vector2 toPlayer = (player.transform.position - transform.position).normalized;
        float dot = Vector2.Dot(transform.right, toPlayer);
        bool isBehind = dot < -0.2f;

        float baseSuccess = isBehind ? 0.9f : 0.45f;
        float finalSuccess = Mathf.Clamp(baseSuccess - alertness * 0.35f, 0.05f, 0.95f);

        bool success = Random.value < finalSuccess;

        if (success)
        {
            Debug.Log($"Stolen ${lootAmount} from {name}");
            isStolenFrom = true;
            canBeStolen = false;

            LevelManager.Instance.OnNPCStolen(this, lootAmount);
            Invoke(nameof(ResetStealable), stealCooldown);

            // Spawn floating text above NPC
            if (floatingTextPrefab != null)
            {
                Vector3 spawnPos = transform.position + new Vector3(0f, 1.0f, -0.1f);
                GameObject popup = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);
                FloatingText ft = popup.GetComponent<FloatingText>();
                if (ft != null)
                    ft.SetText($"+${lootAmount}", Color.green);
            }
        }
        else
        {
            Debug.Log($"Failed stealing {name} — NPC spotted you!");
            OnSpotted(player);

            if (floatingTextPrefab != null)
            {
                Vector3 spawnPos = transform.position + new Vector3(0f, 1.0f, -0.1f);
                GameObject popup = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);
                FloatingText ft = popup.GetComponent<FloatingText>();
                if (ft != null)
                    ft.SetText("¡Te vieron!", Color.red);
            }
        }
    }

    void ResetStealable()
    {
        canBeStolen = true;
        isStolenFrom = false;
    }

    void OnSpotted(PlayerController player)
    {
        if (Random.value < callPoliceChance)
            LevelManager.Instance.AlertPolice(transform.position, player);
    }

    private void SetupVisionCone()
    {
        GameObject coneObj = new GameObject("VisionCone");
        coneObj.transform.SetParent(transform);
        coneObj.transform.localPosition = Vector3.zero;
        coneObj.transform.localRotation = Quaternion.identity;

        visionFilter = coneObj.AddComponent<MeshFilter>();
        visionRenderer = coneObj.AddComponent<MeshRenderer>();
        visionConeMesh = new Mesh();
        visionFilter.mesh = visionConeMesh;

        // Invisible but logic still works
        visionRenderer.enabled = false;
    }

    private void UpdateVisionCone()
    {
        int segments = 25;
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;
        float angleStep = viewAngle / segments;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -viewAngle / 2 + angleStep * i;
            Vector3 dir = Quaternion.Euler(0, 0, angle) * Vector3.right;
            vertices[i + 1] = dir * viewDistance;
        }

        for (int i = 0; i < segments; i++)
        {
            int idx = i * 3;
            triangles[idx] = 0;
            triangles[idx + 1] = i + 1;
            triangles[idx + 2] = i + 2;
        }

        visionConeMesh.Clear();
        visionConeMesh.vertices = vertices;
        visionConeMesh.triangles = triangles;
        visionConeMesh.RecalculateNormals();

        float angleDeg = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        visionFilter.transform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
        visionFilter.transform.localPosition = Vector3.zero;
    }

    private void OnDrawGizmosSelected()
    {
        if (eyes == null) eyes = transform;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(eyes.position, viewDistance);
    }
}
