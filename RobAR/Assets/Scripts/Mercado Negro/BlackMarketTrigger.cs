using UnityEngine;
using UnityEngine.UI;

public class BlackMarketTrigger : MonoBehaviour
{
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
    private InventoryUI inventory;

    private bool popupShown = false; // Tracks whether floating text is already spawned

    void Start()
    {
        inventory = FindObjectOfType<InventoryUI>();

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

        if (lm != null && lm.ui != null)
        {
            int currentMoney = lm.ui.GetCurrentMoney();

            if (currentMoney >= smokePrice)
            {
                currentMoney -= smokePrice;
                lm.ui.SetCurrentMoney(currentMoney);
                lm.ui.UpdateMoneyObjective(lm.moneyGoal, currentMoney);

                inventory.AddSmokeGrenade();
                Debug.Log("Bought Smoke Grenade.");
            }
            else
            {
                Debug.Log("Not enough money to buy smoke grenade.");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        player = other.transform;

        // Ensure only one popup is created
        if (!popupShown)
        {
            Vector3 pos = player.position + new Vector3(0, 1.2f, -0.1f);
            interactTextInstance = Instantiate(floatingTextPrefab, pos, Quaternion.identity);

            FloatingText ft = interactTextInstance.GetComponent<FloatingText>();
            if (ft != null)
                ft.SetText("Press E to Interact", Color.yellow);

            popupShown = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        // Destroy popup and allow it to spawn again next enter
        if (interactTextInstance != null)
            Destroy(interactTextInstance);

        popupShown = false;
        blackMarketPanel.SetActive(false);
    }
}
