using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public GameObject upgradePanel;
    public static bool isUpgrading = false;
    private PlayerMovement playerXP;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        // 2. Assign it WITHOUT writing "PlayerMovement" in front
        if (player != null)
        {
            playerXP = player.GetComponent<PlayerMovement>();
        }
    }
    public void ShowUpgradeScreen()
    {
        upgradePanel.SetActive(true); // Show the 3 cards
        Time.timeScale = 0f;          // Pause the game
        isUpgrading = true;
    }

    // Attach these three methods to your 3 card buttons' OnClick() events
    public void SelectUpgrade1()
    {
        playerXP.Damage = playerXP.Damage + 1;
        Debug.Log("Upgrade 1 Selected!");
        CloseUpgradeScreen();
    }

    public void SelectUpgrade2()
    {
        playerXP.Health = playerXP.Health + 2;
        Debug.Log("Upgrade 2 Selected!");
        CloseUpgradeScreen();
    }

    public void SelectUpgrade3()
    {
        playerXP.Speed = (float)(playerXP.Speed + 0.3);
        Debug.Log("Upgrade 3 Selected!");
        CloseUpgradeScreen();
    }

    private void CloseUpgradeScreen()
    {
        upgradePanel.SetActive(false); // Hide the 3 cards
        Time.timeScale = 1f;           // Unpause the game
        isUpgrading = false;
    }
}