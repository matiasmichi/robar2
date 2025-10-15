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

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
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

            cop.ChasePlayer(player.transform);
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
