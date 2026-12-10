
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

    // Ammunition settings
    [Header("Ammunition")]
    public int MagazineSize = 12;
    public int ReserveAmmo =72;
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

        // Start with a full magazine.
        _currentAmmo = MagazineSize;

        _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);
    }

    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();

        _vInput = move.y * MoveSpeed;
        _hInput = move.x * MoveSpeed;
    }

    void Update()
    {
        // Prevent player input when the game is paused or over.
        if (Time.timeScale == 0f)
        {
            _isShooting = false;
            _isJumping = false;
            return;
        }

        // Reload when R is pressed.
        if (Keyboard.current.rKey.wasPressedThisFrame &&
            !_isReloading &&
            _currentAmmo < MagazineSize)
        {
            StartCoroutine(Reload());
        }

        // Shooting is only allowed when ammunition is available.
        if (!_isReloading && _currentAmmo > 0)
        {
            _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        }

        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;

        transform.Rotate(
            Vector3.up * _hInput * Time.deltaTime
        );
    }

    void FixedUpdate()
    {
        if (_isShooting && !_isReloading && _currentAmmo > 0)
        {
            GameObject newBullet = Instantiate(
                Bullet,
                Muzzle.position,
                Camera.main.transform.rotation
            );

            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();

            foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(
                    newBullet.GetComponent<Collider>(),
                    playerCollider
                );
            }

            BulletRB.linearVelocity =
                Camera.main.transform.forward * BulletSpeed;

            AudioSource.PlayClipAtPoint(
                GunShot,
                transform.position,
                volume
            );

            // Play the muzzle flash when shooting.
            if (MuzzleFlash != null)
            {
                MuzzleFlash.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );

                MuzzleFlash.Play();
            }

            // Remove one bullet from the magazine.
            _currentAmmo--;

            // Update the ammunition HUD.
            _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);
        }

        _isShooting = false;

        // Only allow the player to jump when grounded.
        if (_isJumping && _isGrounded)
        {
            _rb.AddForce(
                Vector3.up * JumpVelocity,
                ForceMode.Impulse
            );
        }

        // Reset jumping and grounded states.
        _isJumping = false;
        _isGrounded = false;

        Vector3 movement =
            transform.forward * _vInput +
            transform.right * _hInput;

        _rb.MovePosition(
            _rb.position + movement * Time.fixedDeltaTime
        );

    }

    // Checks whether the player is touching the ground.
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

    // Reloads the weapon after a short delay.
    // Reloads the weapon after a short delay.
    IEnumerator Reload()
    {
        _isReloading = true;
        _isShooting = false;

        // Play the reloading sound.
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

        // Refill the magazine completely.
        _currentAmmo = MagazineSize;

        // Update the ammunition HUD.
        _gameManager.UpdateAmmo(_currentAmmo, ReserveAmmo);

        _isReloading = false;

        Debug.Log("Reload complete!");
    }
}
