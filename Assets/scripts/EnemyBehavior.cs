using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    // Available enemy states.
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Dead
    }

    [Header("Enemy State")]
    public EnemyState CurrentState = EnemyState.Patrol;

    [Header("Patrol")]
    public Transform PatrolRoute;
    public List<Transform> Locations = new List<Transform>();
    public Transform Player;

    [Header("Combat")]
    public float AttackRange = 1.5f;
    public float AttackCooldown = 1f;
    public int AttackDamage = 1;

    private float _nextAttackTime;
    private bool _playerDetected;

    [Header("Knockback")]
    public float KnockbackDistance = 0.5f;
    public float KnockbackDuration = 0.15f;

    private Vector3 _knockbackDirection;
    private float _knockbackTimer;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;
    private GameBehavior _gameManager;

    private int _lives = 3;

    public int EnemyLives
    {
        get { return _lives; }
        private set
        {
            _lives = Mathf.Max(0, value);

            if (_lives <= 0)
            {
                ChangeState(EnemyState.Dead);
            }
        }
    }

    void Start()
    {
        Player = GameObject.Find("Player").transform;

        _agent = GetComponent<NavMeshAgent>();

        _gameManager = GameObject.Find("Game_Manager")
            .GetComponent<GameBehavior>();

        InitializePatrolRoute();

        ChangeState(EnemyState.Patrol);
    }

    void Update()
    {
        if (Time.timeScale == 0f ||
            CurrentState == EnemyState.Dead)
            return;

        // Knockback temporarily interrupts enemy behaviour.
        if (_knockbackTimer > 0f)
        {
            _agent.Move(
                _knockbackDirection *
                (KnockbackDistance / KnockbackDuration) *
                Mathf.Min(Time.deltaTime, _knockbackTimer)
            );

            _knockbackTimer -= Time.deltaTime;

            if (_knockbackTimer <= 0f)
            {
                _agent.isStopped =
                    CurrentState == EnemyState.Attack;
            }

            return;
        }

        // Execute behaviour based on the current state.
        switch (CurrentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.Dead:
                break;
        }
    }

    // Controls transitions between enemy states.
    void ChangeState(EnemyState newState)
    {
        CurrentState = newState;

        Debug.Log("Enemy state: " + CurrentState);

        switch (newState)
        {
            case EnemyState.Patrol:
                _agent.isStopped = false;
                MoveToNextPatrolLocation();
                break;

            case EnemyState.Chase:
                _agent.isStopped = false;
                _agent.SetDestination(Player.position);
                break;

            case EnemyState.Attack:
                _agent.isStopped = true;
                break;

            case EnemyState.Dead:
                _agent.isStopped = true;
                Debug.Log("Enemy down.");
                Destroy(gameObject);
                break;
        }
    }

    void Patrol()
    {
        if (_playerDetected)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        if (!_agent.pathPending &&
            _agent.remainingDistance < 0.2f)
        {
            MoveToNextPatrolLocation();
        }
    }

    void Chase()
    {
        if (!_playerDetected)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            Player.position
        );

        if (distance <= AttackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        // Continuously follow the player's position.
        _agent.SetDestination(Player.position);
    }

    void Attack()
    {
        if (!_playerDetected)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            Player.position
        );

        if (distance > AttackRange)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        // Face the player while attacking.
        Vector3 direction =
            Player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * 5f
            );
        }

        // Damage the player at controlled intervals.
        if (Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + AttackCooldown;

            _gameManager.HP -= AttackDamage;

            Debug.Log("Enemy attacked player!");
        }
    }

    void InitializePatrolRoute()
    {
        Locations.Clear();

        if (PatrolRoute == null)
            return;

        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }

    void MoveToNextPatrolLocation()
    {
        if (Locations.Count == 0)
            return;

        _agent.SetDestination(
            Locations[_locationIndex].position
        );

        _locationIndex =
            (_locationIndex + 1) % Locations.Count;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            _playerDetected = true;

            Debug.Log("Player detected!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            _playerDetected = false;

            Debug.Log("Player out of range!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (CurrentState == EnemyState.Dead)
            return;

        EnemyLives -= damage;

        Debug.Log("Bullet hit! Enemy lives: " + EnemyLives);
    }

    public void ApplyKnockback(Vector3 direction)
    {
        if (CurrentState == EnemyState.Dead ||
            KnockbackDuration <= 0f)
            return;

        direction.y = 0f;

        _knockbackDirection = direction.normalized;
        _knockbackTimer = KnockbackDuration;

        _agent.isStopped = true;
    }
}