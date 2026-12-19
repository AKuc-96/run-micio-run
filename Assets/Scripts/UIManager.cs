using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Main UI Elements")]
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private GameObject startMenuUI;
    [SerializeField] private GameObject gameOverUI; 
    [SerializeField] private GameObject progressBarUI;
    [SerializeField] private GameObject victoryUI;

    [Header("Game Over UI")]
    [SerializeField] private TextMeshProUGUI gameOverScoreUI;
    [SerializeField] private TextMeshProUGUI gameOverHighscoreUI; 

    [Header("Gameplay Stats UI")]
    [SerializeField] private TextMeshProUGUI livesUI;
    [SerializeField] private TextMeshProUGUI bonusesUI;

    [SerializeField] private Slider slider; 
    [SerializeField] private LevelManager levelManager; 
    

    private GameManager gm; 
    private HealthSystem hs;

    private void OnEnable()
    {
        GameManager.onGameOver += ActivateGameOverUI; 
        GameManager.onVictory += ActivateVictoryUI;
        HealthSystem.onHealthChanged += UpdateLivesUI; 
        HealthSystem.onAddBonuses += UpdateBonusesUI;
    }

    private void OnDisable()
    {
        GameManager.onGameOver -= ActivateGameOverUI; 
        GameManager.onVictory -= ActivateVictoryUI;
        HealthSystem.onHealthChanged -= UpdateLivesUI;
        HealthSystem.onAddBonuses -= UpdateBonusesUI;
    }
    private void Start()
    {
        gm = GameManager.Instance;

        hs = HealthSystem.Instance;

        if (hs != null)
        {
            UpdateLivesUI(hs.CurrentLives);
            UpdateBonusesUI(hs.BonusCoins);
        }
        hs = HealthSystem.Instance;
        if (hs != null)
        {
            UpdateLivesUI(hs.CurrentLives);
            UpdateBonusesUI(hs.BonusCoins);
        }

        progressBarUI.SetActive(false);
    }

    private void Update()
    {
        if (gm != null && gm.isPlaying)
        {
            UpdateScoreUI(gm.PrettyScore());
        }

        slider.value = levelManager.TimeAfterStartLevel / levelManager.levelDuration;
    }
    
    public void PlayButtonHandler()
    {
        gm.StartGame();
    }

    public void ActivateGameOverUI()
    {
        gameOverUI.SetActive(true);
        progressBarUI.SetActive(false);
        
        gameOverScoreUI.text = "Score: " + gm.PrettyScore();
        gameOverHighscoreUI.text = "Highscore: " + gm.PrettyHighscore();
    }

    public void ActivateVictoryUI()
    {
        victoryUI.SetActive(true);
        progressBarUI.SetActive(false);
    }

    public void UpdateScoreUI (string scoreText)
    {
        if (scoreUI != null)
        {
            scoreUI.text = scoreText;
        }
    }

    public void UpdateLivesUI (int currentLives)
    {
        if (livesUI != null)
        {
            livesUI.text = "x" + currentLives;
        }
    } 

    public void UpdateBonusesUI (int bonusCoins)
    {
        if (bonusesUI != null)
        {
            bonusesUI.text = "x" + bonusCoins;
        }
    }
}