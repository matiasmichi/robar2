using UnityEngine;

public class BlackMarketTrigger : MonoBehaviour
{
    public GameObject floatingTextPrefab; // assign your existing floating text prefab
    public GameObject blackMarketPanel;   // your BlackMarketCanvas / shop UI

    private GameObject currentFloatingText;
    private Transform player;
    private bool playerInside = false;

    void Start()
    {
        if (blackMarketPanel != null)
            blackMarketPanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        player = other.transform;

        // Spawn text above player like steal popup
        if (floatingTextPrefab != null)
        {
            currentFloatingText = Instantiate(floatingTextPrefab, player.position, Quaternion.identity);
            currentFloatingText.GetComponent<TMPro.TMP_Text>().text = "E to Interact";
        }

        Debug.Log("Entered Black Market trigger.");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        player = null;

        if (currentFloatingText != null)
            Destroy(currentFloatingText);

        if (blackMarketPanel != null)
            blackMarketPanel.SetActive(false);
    }

    void Update()
    {
        if (!playerInside || player == null) return;

        // keep floating text above player
        if (currentFloatingText != null)
            currentFloatingText.transform.position = player.position + new Vector3(0, 1.2f, 0);

        // open shop with E
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (blackMarketPanel != null)
                blackMarketPanel.SetActive(!blackMarketPanel.activeSelf);
        }
    }
}
