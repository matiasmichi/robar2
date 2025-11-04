using UnityEngine;
using UnityEngine.UI;

public class BlackMarketTrigger : MonoBehaviour
{
    public InventoryUI inventory; // assign manually


    [Header("Floating Text Prefab")]
    public GameObject floatingTextPrefab;

    [Header("Black Market UI Panel")]
    public GameObject blackMarketPanel;
    public Button buySmokeButton;
    public Button closeButton;
    public int smokePrice = 300;

    private GameObject interactTextInstance;
    private bool playerInside = false;
    private Transform player;
    public Sprite smokeIcon;

    void Start()
    {
        if (interactTextInstance != null)
            Destroy(interactTextInstance);

        buySmokeButton.onClick.AddListener(BuySmokeGrenade);
        closeButton.onClick.AddListener(CloseMarket);

        if (blackMarketPanel != null)
            blackMarketPanel.SetActive(false);
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            OpenMarket();
        }

        if (interactTextInstance != null && player != null)
        {
            interactTextInstance.transform.position = player.position + new Vector3(0, 1.2f, -0.1f);
        }
    }

    private void OpenMarket()
    {
        blackMarketPanel.SetActive(true);
    }

    private void CloseMarket()
    {
        blackMarketPanel.SetActive(false);
    }

    private void BuySmokeGrenade()
    {
        var lm = LevelManager.Instance;
        if (lm == null)
        {
            Debug.LogError("LevelManager not found.");
            return;
        }

        // Scene load safety check
        if (inventory == null)
        {
            inventory = FindObjectOfType<InventoryUI>();
            if (inventory == null)
            {
                Debug.LogError("InventoryUI not found in scene.");
                return;
            }
        }

        // Try to spend money first
        if (lm.TrySpendMoney(smokePrice))
        {
            // Same behavior you use when pressing H
            inventory.AddItem(smokeIcon, "Granada de humo");

            Debug.Log("Smoke grenade purchased.");
        }
        else
        {
            Debug.Log("Not enough money.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // If already inside and popup exists, do nothing
        if (playerInside && interactTextInstance != null)
            return;

        playerInside = true;
        player = other.transform;

        Vector3 pos = player.position + new Vector3(0, 1.2f, -0.1f);
        interactTextInstance = Instantiate(floatingTextPrefab, pos, Quaternion.identity);

        FloatingText ft = interactTextInstance.GetComponent<FloatingText>();
        if (ft != null)
            ft.SetText("Press E to Interact", Color.yellow);
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        if (interactTextInstance != null)
            Destroy(interactTextInstance);

        blackMarketPanel.SetActive(false);
    }
}
