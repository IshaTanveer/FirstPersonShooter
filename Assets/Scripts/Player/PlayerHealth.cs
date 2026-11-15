using System.Collections;
using StarterAssets;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image[] playerHealthBars;
    [SerializeField] int TotalPlayerHealth;
    [SerializeField] GameObject gameOverPanel;
    int currentPlayerHealth;
    [SerializeField] float DelayBeforeShowingGameOverpanel = 2.0f;
    StarterAssetsInputs starterAssetsInputs;
    FirstPersonController fpsController;
    void Awake()
    {
        TotalPlayerHealth = playerHealthBars.Length;
        currentPlayerHealth = TotalPlayerHealth;
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        fpsController = GetComponentInParent<FirstPersonController>();
    }
    public void TakeDamage(int damage)
    {
        if(currentPlayerHealth <= 0) return;
        int oldHealth = currentPlayerHealth;
        currentPlayerHealth = Mathf.Max(0, currentPlayerHealth - damage);
        //Debug.Log("Player been damaged: -1");
        for (int i = oldHealth-1; i >= currentPlayerHealth; i--)
        {
            playerHealthBars[i].enabled = false;
        }
        //Debug.Log($"Damage: {damage}, Health before: {currentPlayerHealth}, Bars: {playerHealthBars.Length}");
        if(currentPlayerHealth == 0) StartCoroutine(PlayerDeath());
    }
    IEnumerator PlayerDeath()
    {
        //Push Player
        //add some visual effects and after a small wait pause and show apnel
        yield return new WaitForSeconds(DelayBeforeShowingGameOverpanel);
        fpsController.enabled = false;
        Time.timeScale = 0f;

        starterAssetsInputs.SetCursorState(false);
        gameOverPanel.SetActive(true);
    }
    
}
