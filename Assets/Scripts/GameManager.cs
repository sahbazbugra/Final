using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Health playerHealth;
    public Health bossHealth;
    public Image playerFill;
    public Image bossFill;
    public Text playerLabel;
    public Text bossLabel;
    public GameObject endPanel;
    public Text endText;

    void Start()
    {
        endPanel.SetActive(false);
        Bind(playerHealth, playerFill, playerLabel, "PLAYER");
        Bind(bossHealth, bossFill, bossLabel, "BOSS");
        playerHealth.OnDied += () => StartCoroutine(ShowEnd(false));
        bossHealth.OnDied += () => StartCoroutine(ShowEnd(true));
    }

    void Bind(Health h, Image fill, Text label, string title)
    {
        System.Action<int, int> refresh = (cur, max) =>
        {
            fill.fillAmount = (float)cur / max;
            label.text = title + "  " + cur + " / " + max;
        };
        refresh(h.current, h.maxHealth);
        h.OnChanged += refresh;
    }

    IEnumerator ShowEnd(bool win)
    {
        yield return new WaitForSeconds(1.8f);
        endText.text = win ? "YOU WIN" : "YOU LOSE";
        endText.color = win ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.35f, 0.3f);
        endPanel.SetActive(true);
    }

    // Restart butonu bunu cagirir.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
