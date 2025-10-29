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

    [Header("Alert Settings")]
    public float alertRadius = 5f; // Radius to alert nearby NPCs

    [Header("Patrol Settings")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTime = 1f;

    [Header("Failed Steal Settings")]
    public float failedStealSpeedMultiplier = 5f;
    public float failedStealWaitTimeMultiplier = 0.5f; // reduces wait time when alerted
    public float failedStealDuration = 5f;

    [Header("Floating Text")]
    public GameObject floatingTextPrefab;

    [Header("Visual References")]
    public Transform spriteTransform; // Assign NPCVisual child here
    public Animator spriteAnimator;   // Assign Animator on NPCVisual

    private int currentWaypoint = 0;
    private bool isWaiting = false;
    private bool isStolenFrom = false;

    private Mesh visionConeMesh;
    private MeshRenderer visionRenderer;
    private MeshFilter visionFilter;

    private Vector2 lastMoveDirection = Vector2.right;
    private float normalMoveSpeed;
    private float normalWaitTime;

    private void Start()
    {
        if (eyes == null) eyes = transform;
        SetupVisionCone();

        normalMoveSpeed = moveSpeed;
        normalWaitTime = waitTime;

        if (spriteTransform != null && spriteAnimator == null)
            spriteAnimator = spriteTransform.GetComponent<Animator>();
    }

    private void Update()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsGameOver())
            return;

        Patrol();
        UpdateVisionCone();
        UpdateAnimation();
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

        if (dir.sqrMagnitude > 0.001f)
        {
            lastMoveDirection = dir;
            RotateSprite(dir);
        }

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

    private void UpdateAnimation()
    {
        if (spriteAnimator != null)
        {
            bool isMoving = !isWaiting && waypoints != null && waypoints.Length > 0;
            spriteAnimator.SetBool("isRunning", isMoving);
        }
    }

    private void RotateSprite(Vector2 dir)
    {
        if (spriteTransform != null)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            spriteTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public void OnAttemptSteal(PlayerController player)
    {
        if (!canBeStolen) return;

        int[] possibleLoots = { 1000, 1500, 2000 };
        int lootAmount = possibleLoots[Random.Range(0, possibleLoots.Length)];

        Vector2 toPlayer = (player.transform.position - transform.position);
        Vector2 toPlayerDir = toPlayer.normalized;

        Vector2 facing = lastMoveDirection.normalized;
        if (facing.sqrMagnitude < 0.0001f) facing = Vector2.right;

        float angle = Vector2.Angle(facing, toPlayerDir);
        bool isBehind = angle >= 90f;

        float baseSuccess = isBehind ? 0.85f : 0.4f;
        float alertnessPenalty = isBehind ? alertness * 0.1f : alertness * 0.35f;
        float finalSuccess = Mathf.Clamp(baseSuccess - alertnessPenalty, 0.05f, 0.99f);

        bool success = Random.value < finalSuccess;

        Debug.Log($"{name} | Angle: {angle:F1}° | IsBehind: {isBehind} | Chance: {(finalSuccess * 100f):F1}% | Result: {(success ? "SUCCESS" : "FAIL")}");

        if (success)
        {
            Debug.Log($"Stolen ${lootAmount} from {name}");
            isStolenFrom = true;
            canBeStolen = false;

            LevelManager.Instance.OnNPCStolen(this, lootAmount);
            StartCoroutine(StealCooldownRoutine());

            if (floatingTextPrefab != null)
            {
                Vector3 spawnPos = transform.position + new Vector3(0f, 1.0f, -0.1f);
                GameObject popup = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);
                FloatingText ft = popup.GetComponent<FloatingText>();
                if (ft != null) ft.SetText($"+${lootAmount}", Color.green);
            }
        }
        else
        {
            Debug.Log($"Failed stealing {name} — NPC spotted you!");
            OnSpotted(player);
            StartCoroutine(FailedStealBoost());

            AlertNearbyNPCs(); // NEW: alert other NPCs

            if (floatingTextPrefab != null)
            {
                Vector3 spawnPos = transform.position + new Vector3(0f, 1.0f, -0.1f);
                GameObject popup = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);
                FloatingText ft = popup.GetComponent<FloatingText>();
                if (ft != null) ft.SetText("¡Te vieron!", Color.red);
            }
        }
    }

    private IEnumerator FailedStealBoost()
    {
        moveSpeed = normalMoveSpeed * failedStealSpeedMultiplier;
        waitTime = normalWaitTime * failedStealWaitTimeMultiplier;
        yield return new WaitForSeconds(failedStealDuration);
        moveSpeed = normalMoveSpeed;
        waitTime = normalWaitTime;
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

    private void AlertNearbyNPCs()
    {
        NPCBehavior[] allNPCs = FindObjectsOfType<NPCBehavior>();
        foreach (var npc in allNPCs)
        {
            if (npc == this) continue;

            float dist = Vector2.Distance(npc.transform.position, transform.position);
            if (dist <= alertRadius)
            {
                npc.StartCoroutine(npc.FailedStealBoost());

                if (npc.floatingTextPrefab != null)
                {
                    Vector3 spawnPos = npc.transform.position + new Vector3(0f, 1.0f, -0.1f);
                    GameObject popup = Instantiate(npc.floatingTextPrefab, spawnPos, Quaternion.identity);
                    FloatingText ft = popup.GetComponent<FloatingText>();
                    if (ft != null) ft.SetText("¡Alerta!", Color.yellow);
                }
            }
        }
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

        visionRenderer.enabled = true;

        if (visionRenderer.material == null)
        {
            Material coneMaterial = new Material(Shader.Find("Sprites/Default"));
            coneMaterial.color = new Color(1f, 0f, 0f, 0.3f);
            visionRenderer.material = coneMaterial;
        }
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

    private IEnumerator StealCooldownRoutine()
    {
        Debug.Log($"{name} is now on cooldown and cannot be robbed.");

        float cooldown = 3f;
        yield return new WaitForSeconds(cooldown);

        canBeStolen = true;
        isStolenFrom = false;

        Debug.Log($"{name} is stealable again.");
    }
}
