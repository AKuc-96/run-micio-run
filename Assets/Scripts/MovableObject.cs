using Codice.CM.Client.Differences;
using log4net.Core;
using UnityEngine;

public class MovableObject : MonoBehaviour
{
    [Header ("Base Movement Settings")]
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected float destroyXPosition = -15f; 
    [SerializeField] protected float lifetime = 10f;
    protected PhaseConfig _currentPhase;
    private float _obstacleSpeed;

    private void OnEnable()
    {
        LevelManager.OnPhaseChanged += HandlePhaseChanged; 

        if (LevelManager.Instance != null && LevelManager.Instance.CurrentPhaseConfig != null)
        {
            HandlePhaseChanged(LevelManager.Instance.CurrentPhaseConfig);
        }
    }

    private void OnDisable()
    {
        LevelManager.OnPhaseChanged -= HandlePhaseChanged;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        Move();
        CheckBounds();
    }

    internal void HandlePhaseChanged(PhaseConfig config)
    {
        _currentPhase = config;
        _obstacleSpeed = config.ObstacleSpeed;
        
    }

    protected virtual void Move()
    {
        if (gameObject.TryGetComponent<Rigidbody2D>(out var obstacleRB))
        {
            obstacleRB.linearVelocity = UnityEngine.Vector2.left * _obstacleSpeed; 

            if (gameObject.CompareTag("Extra Life"))
            {
                obstacleRB.linearVelocity = UnityEngine.Vector2.left * (_obstacleSpeed + 1); 
            }
        }
    }

    protected virtual void CheckBounds()
    {
        if (transform.position.x <= destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
}
