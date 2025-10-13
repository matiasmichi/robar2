using UnityEngine;
using System.Collections;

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

    private int currentWaypoint = 0;
    private bool isWaiting = false;
    private bool isStolenFrom = false;

    private Mesh visionConeMesh;
    private MeshRenderer visionRenderer;
    private MeshFilter visionFilter;

    private void Start()
    {
        if (eyes == null) eyes = transform;
        SetupVisionCone();
    }

    private void Update()
    {
        UpdateVisionCone();
        Patrol();
    }

    // ============================
    // === PATROL MOVEMENT ========
    // ============================
    void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0 || isWaiting) return;

        Transform target = waypoints[currentWaypoint];
        Vector2 dir = (target.position - transform.position).normalized;

        // Rotate to face direction
        if (dir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        transform.position += (Vector3)(dir * moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitBeforeNextWaypoint());
        }
    }

    IEnumerator WaitBeforeNextWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        isWaiting = false;
    }

    // ============================
    // === STEALING / ALERTING ====
    // ============================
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
            Debug.Log($" Stolen successfully from {name}");
            isStolenFrom = true;
            canBeStolen = false;
            LevelManager.Instance.OnNPCStolen(this);
            Invoke(nameof(ResetStealable), stealCooldown);
        }
        else
        {
            Debug.Log($" Failed stealing {name} — NPC spotted you!");
            OnSpotted(player);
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

    // ============================
    // === VISION CONE ============
    // ============================
    private void SetupVisionCone()
    {
        GameObject coneObj = new GameObject("VisionCone");
        coneObj.transform.SetParent(transform);
        coneObj.transform.localPosition = Vector3.zero;
        coneObj.transform.localRotation = Quaternion.identity;

        visionFilter = coneObj.AddComponent<MeshFilter>();
        visionRenderer = coneObj.AddComponent<MeshRenderer>();

        // Material (solid gray)
        visionRenderer.material = new Material(Shader.Find("Sprites/Default"))
        {
            color = new Color(0.45f, 0.45f, 0.45f, 0.9f)
        };

        // Ensure it's drawn above ground
        visionRenderer.material.renderQueue = 3001;

        visionConeMesh = new Mesh();
        visionFilter.mesh = visionConeMesh;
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

        // Rotate cone to face same direction as NPC
        visionFilter.transform.localPosition = Vector3.zero;
        visionFilter.transform.localRotation = Quaternion.identity;
    }

    private void LateUpdate()
    {
        // Make sure the cone always faces NPC's current rotation
        visionFilter.transform.rotation = transform.rotation;
    }

    private void OnDrawGizmosSelected()
    {
        if (eyes == null) eyes = transform;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(eyes.position, viewDistance);

        // Draw facing direction
        Gizmos.color = Color.yellow;
        Vector3 rightDir = transform.right * viewDistance;
        Gizmos.DrawLine(transform.position, transform.position + rightDir);
    }
}
