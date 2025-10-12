using UnityEngine;

public class NPCBehavior : MonoBehaviour
{
    [Header("Detection Settings")]
    public float viewDistance = 2f;
    public float viewAngle = 50f;
    public float alertness = 0.5f;
    public float callPoliceChance = 1f;

    [Header("Stealing Settings")]
    public bool canBeStolen = true;
    public float stealCooldown = 2f;

    private bool isStolenFrom = false;

    // Mesh for vision cone
    private GameObject coneObject;
    private MeshFilter coneMeshFilter;
    private MeshRenderer coneMeshRenderer;

    private void Awake()
    {
        // Create vision cone as child
        coneObject = new GameObject("VisionCone");
        coneObject.transform.SetParent(transform);
        coneObject.transform.localPosition = new Vector3(0, 0, 0.1f); // move slightly in front of NPC
        coneObject.transform.localRotation = Quaternion.identity;

        // Mesh components
        coneMeshFilter = coneObject.AddComponent<MeshFilter>();
        coneMeshRenderer = coneObject.AddComponent<MeshRenderer>();

        // Material that works in 2D
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(0.7f, 0.7f, 0.7f, 0.35f);
        coneMeshRenderer.material = mat;

        coneMeshRenderer.sortingOrder = 1; // render on top of background

        // Generate cone mesh
        coneMeshFilter.mesh = CreateConeMesh();
    }

    private void Update()
    {
        if (coneObject != null)
        {
            coneObject.transform.localRotation = Quaternion.identity;
        }
    }

    private Mesh CreateConeMesh()
    {
        Mesh mesh = new Mesh();
        int segments = 20;
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;

        float angleStep = viewAngle / segments;
        for (int i = 0; i <= segments; i++)
        {
            float angle = -viewAngle / 2f + angleStep * i;
            float rad = Mathf.Deg2Rad * angle;
            vertices[i + 1] = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * viewDistance;
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}
