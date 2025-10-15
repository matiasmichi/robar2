using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Objective")]
    public int moneyGoal = 10000;   // target amount to win
    private int currentMoney = 0;
    private bool isGameOver = false;

    [Header("References")]
    public PoliceBehavior[] policeUnits;
    public UIManager ui;

    public float policeAlertRadius = 10f; // radius within which police can hear alerts

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Set different goals per scene
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        switch (sceneName)
        {
            case "Scene 1":
                moneyGoal = 10000;
                break;
            case "Scene 2":
                moneyGoal = 15000;
                break;
            default:
                moneyGoal = 10000; // fallback
                break;
        }

        currentMoney = 0;
        ui.UpdateMoneyObjective(moneyGoal, currentMoney);
    }

    public void OnNPCStolen(NPCBehavior npc, int amount)
    {
        if (isGameOver) return;

        currentMoney += amount;
        ui.UpdateMoneyObjective(moneyGoal, currentMoney);

        Debug.Log($"Stolen ${amount}. Total: ${currentMoney}");

        if (currentMoney >= moneyGoal)
        {
            isGameOver = true;
            ui.ShowLevelComplete();
        }
    }

    public void AlertPolice(Vector2 pos, PlayerController player)
    {
        if (isGameOver) return;
        Debug.Log("Police alerted!");

        foreach (var cop in policeUnits)
        {
            if (cop == null)
            {
                Debug.LogWarning("A police unit is missing in LevelManager!");
                continue;
            }

            float distanceToPlayer = Vector2.Distance(cop.transform.position, player.transform.position);
            if (distanceToPlayer <= policeAlertRadius)
            {
                cop.ChasePlayer(player.transform);
            }
        }
    }

    public void OnPlayerArrested()
    {
        if (isGameOver) return;

        isGameOver = true; // stop gameplay
        Debug.Log("Player Arrested!");

        // Show the Game Over UI instead of reloading scene
        if (ui != null)
            ui.ShowGameOver();
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }

}
