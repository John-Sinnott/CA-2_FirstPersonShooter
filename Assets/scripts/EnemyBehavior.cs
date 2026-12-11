using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    // Defines the four possible enemy AI states.
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Dead
    }

    [Header("Enemy State")]
    public EnemyState CurrentState = EnemyState.Patrol;
    public bool AlwaysChasePlayer = true;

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

    [Header("Audio")]
    public AudioClip AttackSound;
    public AudioClip DeathSound;

    [Range(0f, 1f)]
    public float AttackVolume = 0.7f;

    [Range(0f, 1f)]
    public float DeathVolume = 0.7f;

    [Header("Knockback")]
    public float KnockbackDistance = 0.5f;
    public float KnockbackDuration = 0.15f;

    private Vector3 _knockbackDirection;
    private float _knockbackTimer;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;
    private GameBehavior _gameManager;

    private int _lives = 3;

    // Prevent enemy health from dropping below zero
    // and enter the Dead state when all lives are lost.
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

        // Allows enemies to either immediately chase the player
        // or follow a patrol route until the player is detected.
        if (AlwaysChasePlayer)
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            InitializePatrolRoute();
            ChangeState(EnemyState.Patrol);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f ||
            CurrentState == EnemyState.Dead)
            return;

        // Temporarily interrupt normal enemy behaviour during knockback.
        // Move the agent gradually over the knockback duration.
        if (_knockbackTimer > 0f)
        {
            _agent.Move(
                _knockbackDirection *
                (KnockbackDistance / KnockbackDuration) *
                Mathf.Min(Time.deltaTime, _knockbackTimer)
            );

            _knockbackTimer -= Time.deltaTime;

            // Resume movement after knockback unless the enemy is attacking.
            if (_knockbackTimer <= 0f)
            {
                _agent.isStopped =
                    CurrentState == EnemyState.Attack;
            }

            return;
        }

        // Run the appropriate behaviour based on the current AI state.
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

    // Handles transitions between states and configures
    // the NavMeshAgent for each behaviour.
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

                // Award points before removing the enemy from the scene.
                _gameManager.AddScore(_gameManager.EnemyKillPoints);

                if (DeathSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        DeathSound,
                        transform.position,
                        DeathVolume
                    );
                }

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

        // Wait until the current path has been calculated
        // and the enemy has reached its destination.
        if (!_agent.pathPending &&
            _agent.remainingDistance < 0.2f)
        {
            MoveToNextPatrolLocation();
        }
    }

    void Chase()
    {
        // Enemies with continuous chasing enabled will not
        // return to patrol when the player leaves their detection radius.
        if (!AlwaysChasePlayer && !_playerDetected)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            Player.position
        );

        // Switch to attacking once the player is within range.
        if (distance <= AttackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        // Update the NavMesh destination as the player moves.
        _agent.SetDestination(Player.position);
    }

    void Attack()
    {
        if (!AlwaysChasePlayer && !_playerDetected)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            Player.position
        );

        // Resume chasing if the player moves outside attack range.
        if (distance > AttackRange)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        // Ignore the vertical difference between the enemy and player
        // so the enemy remains upright while turning.
        Vector3 direction =
            Player.position - transform.position;

        direction.y = 0f;

        // Slerp smoothly rotates the enemy towards the player
        // rather than instantly changing its rotation.
        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * 5f
            );
        }

        // Use a cooldown to prevent the enemy from dealing
        // damage every frame while the player is within range.
        if (Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + AttackCooldown;

            _gameManager.HP -= AttackDamage;

            if (AttackSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    AttackSound,
                    transform.position,
                    AttackVolume
                );
            }

            Debug.Log("Enemy attacked player!");
        }
    }

    // Collect the child transforms of the patrol route
    // and store them as patrol waypoints.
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

        // The modulo operator returns the index to zero
        // after the final waypoint, creating a continuous patrol loop.
        _locationIndex =
            (_locationIndex + 1) % Locations.Count;
    }

    // Detect when the player enters the enemy's detection radius.
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            _playerDetected = true;

            Debug.Log("Player detected!");
        }
    }

    // Detect when the player leaves the enemy's detection radius.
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

    // Apply horizontal knockback and temporarily stop
    // normal NavMesh movement when the enemy is hit.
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