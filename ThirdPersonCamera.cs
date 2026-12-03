using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class ThirdPersonCamera : MonoBehaviour
{
    [System.Serializable]
    public class Settings
    {
        [Tooltip("Camera Follow Smoothness (0 = instant, 1 = smooth)")]
        [Range(0f, 1f)]
        public float FollowSmoothness = .1f;

        [Tooltip("Camera Rotation Sensitivity")]
        public float LookSensitivity = 20f;

        [Header("Position")]

        [Tooltip("Camera Distance from Player")]
        public float Distance = 15;

        [Tooltip("Vertical offset from Player")]
        public float VerticalOffset = 2;

        [Header("Pitch")]

        [Tooltip("Default pitch angle")]
        public float DefaultPitch = 20;

        [Tooltip("Min pitch angle")]
        public float MinPitch = -30;

        [Tooltip("Max pitch angle")]
        public float MaxPitch = 60;

    }

    [System.Serializable]
    public class References
    {
        public InputActionAsset InputActions;
        //public NetworkTransform NetworkTransform;
    }

    [SerializeField]
    private References _references;

    [SerializeField]
    private Settings _settings;

    private float _yaw;
    private float _pitch;

    private Vector3 _playerPosition;
    private InputAction _lookAction;
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(GetPlayerPosition(), Vector3.one * .2f);
    }

    private void OnValidate()
    {
        _settings.DefaultPitch = Mathf.Clamp(_settings.DefaultPitch,_settings.MinPitch, _settings.MaxPitch);

        _pitch = _settings.DefaultPitch;

        _playerPosition = GetPlayerPosition();

        SetPosition();
    }

    private void OnEnable()
    {
        _lookAction = _references.InputActions.FindActionMap("Player").FindAction("Look");

        _lookAction?.Enable();
    }

    private void OnDisable()
    {
        _lookAction?.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float deltaTime = Time.deltaTime;

        _playerPosition = Vector3.Lerp(_playerPosition, GetPlayerPosition(), (1.1f - _settings.FollowSmoothness) * 5 * deltaTime);

        SetCursor();
        SetYawAndPitch(deltaTime);
        SetPosition();
    }

    private void SetCursor()
    {
        bool lockCursor = Player.Owner && !Player.Owner.State.IsPaused;

        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
    }

    private void SetYawAndPitch( float deltaTime)
    {
        if (!Player.Owner || Player.Owner.State.IsPaused) return;

       Vector2 lookInput = _lookAction?.ReadValue<Vector2>() ?? Vector2.zero;

        _pitch -= lookInput.y * _settings.LookSensitivity * deltaTime;
        _pitch = Mathf.Clamp(_pitch, _settings.MinPitch ,_settings.MaxPitch);

        _yaw += lookInput.x * _settings.LookSensitivity * deltaTime;
    }
    private void SetPosition()
    {
        

        // Relative position between player and camera
        Vector3 cameraPosition = Vector3.forward * -_settings.Distance;
        // Rotate relative position with pitch and yaw
        cameraPosition = Quaternion.Euler(_pitch, _yaw, 0) * cameraPosition;
        // Convert relative player position to world position
        cameraPosition += _playerPosition;

        transform.position = cameraPosition;
        transform.rotation = Quaternion.LookRotation(_playerPosition - cameraPosition, Vector3.up);
    }

    private Vector3 GetPlayerPosition()
    {
        Vector3 offset = Vector3.up * _settings.VerticalOffset;

        if (!Player.Owner)
            return Vector3.zero + offset;

        return Player.Owner.transform.position + offset;
    }
}
