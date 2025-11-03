using UnityEngine;
using TMPro;

public class BlackMarketTrigger : MonoBehaviour
{
    public GameObject floatingTextPrefab; // drag your prefab here
    public GameObject shopUI; // your panel (disable by default)

    private GameObject currentText;
    private bool playerInside = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            // Spawn floating text
            currentText = Instantiate(floatingTextPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
            currentText.GetComponent<TextMeshPro>().text = "Press E to Interact";
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            // Remove text
            if (currentText != null)
                Destroy(currentText);

            // Close shop if open
            if (shopUI != null)
                shopUI.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (shopUI != null)
                shopUI.SetActive(!shopUI.activeSelf); // toggle shop
        }
    }
}
