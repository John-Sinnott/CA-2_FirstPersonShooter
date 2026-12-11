using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] AudioClip GunShot;
    [SerializeField] AudioClip ReloadSound;
    [SerializeField] float volume = 1f;
    [SerializeField] float ReloadVolume = 2f;

    public GameObject Bullet;
    public Transform Muzzle;
    public ParticleSystem MuzzleFlash;

    public float BulletSpeed = 100f;
    private bool _isShooting;

    [Header("Ammunition")]
    public int MagazineSize = 12;
    public int ReserveAmmo = 72;
    public float ReloadTime = 1.5f;

    private int _currentAmmo;
    private bool _isReloading;

    [Header("Movement")]
    public float MoveSpeed = 10f;
    public float RotateSpeed = 75f;
    public float JumpVelocity = 5f;
    private bool _isJumping;
    private bool _isGrounded;

    private float _vInput;
    private float _hInput;

    private Rigidbody _rb;
    private GameBehavior _gameManager;


    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _gameManager = GameObject.Find("Game_Manager")
            .GetComponent<GameBehavior>();

        // Start with a full magazine and update the HUD.
        _currentAmmo = MagazineSize;

        _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);
    }

    // Receives movement input through Unity's new Input System.
    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();

        _vInput = move.y * MoveSpeed;
        _hInput = move.x * MoveSpeed;
    }

    void Update()
    {
        // Prevent gameplay actions while the game is paused or over.
        if (Time.timeScale == 0f)
        {
            _isShooting = false;
            _isJumping = false;
            return;
        }

        // Only reload if the magazine is not full and
        // the player is not already reloading.
        if (Keyboard.current.rKey.wasPressedThisFrame &&
            !_isReloading &&
            _currentAmmo < MagazineSize)
        {
            StartCoroutine(Reload());
        }

        // Store shooting and jumping inputs until FixedUpdate
        // processes them during the next physics update.
        if (!_isReloading && _currentAmmo > 0)
        {
            _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        }

        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;

        transform.Rotate(
            Vector3.up * _hInput * Time.deltaTime
        );
    }

    // Handles physics-based movement, jumping and shooting.
    void FixedUpdate()
    {
        if (_isShooting && !_isReloading && _currentAmmo > 0)
        {
            // Spawn the bullet at the muzzle using the camera's rotation.
            GameObject newBullet = Instantiate(
                Bullet,
                Muzzle.position,
                Camera.main.transform.rotation
            );

            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();

            // Prevent the bullet from colliding with the player.
            foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(
                    newBullet.GetComponent<Collider>(),
                    playerCollider
                );
            }

            // Launch the bullet in the direction the camera is facing.
            BulletRB.linearVelocity =
                Camera.main.transform.forward * BulletSpeed;

            AudioSource.PlayClipAtPoint(
                GunShot,
                transform.position,
                volume
            );

            // Reset the muzzle flash so it plays correctly with each shot.
            if (MuzzleFlash != null)
            {
                MuzzleFlash.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );

                MuzzleFlash.Play();
            }

            _currentAmmo--;

            _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);
        }

        _isShooting = false;

        // Prevent the player from jumping repeatedly in mid-air.
        if (_isJumping && _isGrounded)
        {
            _rb.AddForce(
                Vector3.up * JumpVelocity,
                ForceMode.Impulse
            );
        }

        _isJumping = false;
        _isGrounded = false;

        // Calculate movement relative to the direction the player is facing.
        Vector3 movement =
            transform.forward * _vInput +
            transform.right * _hInput;

        _rb.MovePosition(
            _rb.position + movement * Time.fixedDeltaTime
        );
    }

    // Check the direction of collision contact normals to determine
    // if the player is standing on the ground rather than touching a wall.
    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                _isGrounded = true;
            }
        }
    }

    // A coroutine allows the weapon to reload after a delay
    // without interrupting the rest of the game.
    IEnumerator Reload()
    {
        _isReloading = true;
        _isShooting = false;

        if (ReloadSound != null)
        {
            AudioSource.PlayClipAtPoint(
                ReloadSound,
                Camera.main.transform.position,
                ReloadVolume
            );
        }

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(ReloadTime);

        // Refill the magazine without reducing reserve ammunition,
        // giving the player an unlimited supply of ammunition.
        _currentAmmo = MagazineSize;

        _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);

        _isReloading = false;

        Debug.Log("Reload complete!");
    }
}