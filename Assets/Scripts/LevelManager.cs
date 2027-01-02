using System;
using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Phase settings")]
    [SerializeField] private PhaseConfig[] levelPhases;

    private int currentPhaseIndex = 0;

    public GamePhase CurrentPhase { get; private set; }
    public PhaseConfig CurrentPhaseConfig { get; private set; }

    public float CurrentPhaseTimeRemaining { get; private set; }

    public static event Action<PhaseConfig> OnPhaseChanged; 
    public static event Action<float> OnTimerUpdated; 

    private float _timePassed = 0f; 

    private float _timeAfterStartLevel = 0f; 

    public float TimeAfterStartLevel => _timeAfterStartLevel;

    private bool _isPhaseActive = false; 

    public float levelDuration; 
    private GameManager gm; 

    public void SumOfPhaseDurations()
    {
        foreach (PhaseConfig currentPhase in levelPhases)
        {
            levelDuration += currentPhase.PhaseDuration;
        }
    }

    private void OnEnable()
    {
        GameManager.onPlay += StartLevel;
        GameManager.onGameOver += StopLevel;
        GameManager.onVictory += StopLevel;
    } 

    private void OnDisable()
    {
        GameManager.onPlay -= StartLevel;
        GameManager.onGameOver -= StopLevel;
        GameManager.onVictory -= StopLevel;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        levelDuration = 0f;
        SumOfPhaseDurations();
    }

    private void Start()
    {
        gm = GameManager.Instance;
    }

    private void Update()
    {
        if (!_isPhaseActive)
            return;
        
        _timePassed += Time.deltaTime;
        _timeAfterStartLevel += Time.deltaTime;
        if (_timePassed >= levelPhases[currentPhaseIndex].PhaseDuration)
        {
            AdvanceToNextPhase();
        }
    }

    public void StartLevel()
    {
        _isPhaseActive = true;
        _timePassed = 0f;
        currentPhaseIndex = 0;

        if (levelPhases != null && levelPhases.Length > 0)
        {
            SetPhase(currentPhaseIndex);
        }
        else
        {
            Debug.LogError("[LevelManager] Массив levelPhases пуст!");
        }
    }
    

    public void StopLevel()
    {
        _isPhaseActive = false; 
        _timeAfterStartLevel = 0f; 
    }

    private void SetPhase(int index)
    {
        _timePassed = 0f;
        currentPhaseIndex = index;
        PhaseConfig currentConfig = levelPhases[currentPhaseIndex];
        CurrentPhaseConfig = currentConfig;

        OnPhaseChanged?.Invoke(currentConfig);

        CurrentPhaseTimeRemaining = currentConfig.PhaseDuration;

        OnTimerUpdated?.Invoke(CurrentPhaseTimeRemaining);

        Debug.Log($"[LevelManager] Запущена фаза {currentPhaseIndex + 1}/{levelPhases.Length}: {currentConfig.name}");
    }

    public void AdvanceToNextPhase()
    {
        int nextIndex = currentPhaseIndex + 1;
        if (nextIndex < levelPhases.Length)
        {
            _timePassed = 0f;
            SetPhase(nextIndex);
        }
        else
        {
            StopLevel(); 
            gm.Victory();
            Debug.Log("[LevelManager] Все фазы пройдены! Победа!");
        }
    }
}