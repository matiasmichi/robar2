using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Objective")]
    public int stealGoal = 10;
    private int currentSteals = 0;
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
        ui.UpdateObjective(stealGoal, currentSteals);
    }

    public void OnNPCStolen(NPCBehavior npc)
    {
        if (isGameOver) return;
        currentSteals++;
        ui.UpdateObjective(stealGoal, currentSteals);

        if (currentSteals >= stealGoal)
        {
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

            // Always chase for testing
            cop.ChasePlayer(player.transform);
        }
    }


    public void OnPlayerArrested()
    {
        Debug.Log("Player Arrested!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
