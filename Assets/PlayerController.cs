using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpHeight;
    [SerializeField] private Transform _groundCheckPoint;
    private float _g = 9.81f;
    private bool _isGrounded;
    private Vector3 _velocity;
    private Vector2 _moveDirection;
    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ApplyMove();
        ApplyGravity();
    }

    private void OnMove(InputValue value)
    {
        _moveDirection = value.Get<Vector2>();
    }

    private void ApplyMove()
    {
        // Преобразуем направление движения в мировые координаты

        Vector3 move = new Vector3(_moveDirection.x, 0, _moveDirection.y);
        // Преобразование мировых координат с учетом поворота объекта
        move = transform.TransformDirection(move);
        _characterController.Move(move * _speed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        _isGrounded = Physics.Raycast(_groundCheckPoint.position, Vector3.down, 0.1f);

        if (_isGrounded && _velocity.y <= 0)
        {
            _velocity.y = -2;
        }

        _velocity.y -= _g * Time.deltaTime;
        _characterController.Move(_velocity * Time.deltaTime);
    }

    private void OnJump()
    {
        if (_isGrounded)
        {
            _velocity.y = Mathf.Sqrt(2 * _g * _jumpHeight);
        }
    }
}
