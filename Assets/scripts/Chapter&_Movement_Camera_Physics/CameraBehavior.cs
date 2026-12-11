using UnityEngine;
using UnityEngine.InputSystem;

public class CameraBehavior : MonoBehaviour
{
    public Vector3 CamOffset = new Vector3(0f, 1.2f, 0f);
    public float MouseSensitivity = 0.15f;

    private Transform _target;
    private float _xRotation = 0f;

    private GameBehavior _gameManager;

    void Start()
    {
        _target = GameObject.Find("Player").transform;

        _gameManager = GameObject.Find("Game_Manager")
            .GetComponent<GameBehavior>();
    }

    // LateUpdate runs after Update, allowing the camera
    // to follow the player's updated position and rotation.
    void LateUpdate()
    {
        // Only allow mouse look during active gameplay.
        if (_gameManager.CurrentState ==
            GameBehavior.GameState.Playing &&
            Mouse.current != null)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();

            float mouseX = mouse.x * MouseSensitivity;
            float mouseY = mouse.y * MouseSensitivity;

            _xRotation -= mouseY;

            // Limit vertical rotation to prevent the camera
            // from rotating upside down.
            _xRotation = Mathf.Clamp(
                _xRotation, -90f, 90f
            );

            // Horizontal mouse movement rotates the player's body.
            _target.Rotate(Vector3.up * mouseX);
        }

        // Convert the local camera offset into a world position
        // so the camera follows the player at eye level.
        transform.position =
            _target.TransformPoint(CamOffset);

        // Combine the player's horizontal rotation with the
        // camera's vertical rotation to create first-person mouse look.
        transform.rotation =
            _target.rotation *
            Quaternion.Euler(_xRotation, 0f, 0f);
    }
}