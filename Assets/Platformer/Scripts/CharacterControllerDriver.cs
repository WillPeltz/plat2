using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CharacterControllerDriver : MonoBehaviour
{
    [Header("Ground Config")] 
    public float walkSpeed;
    public float runSpeed;
    public float groundAcceleration = 1f;

    [Header("Air Config")]
    public float airAcceleration = 0.5f;
    public float apexHeight;
    public float apexTime;
    public float yMaxSpeed;
    
    CharacterController _controller;
    Animator _animator;
    float _xVelocity;
    float _yVelocity;

    Quaternion _facingRight;
    Quaternion _facingLeft;

    float refresh;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _facingRight = Quaternion.Euler(0f, 90f, 0f);
        _facingLeft = Quaternion.Euler(0f, -90f, 0f);
    }

    void Update()
    {
        // Poll Input 
        float direction = 0f;
        if (Keyboard.current.aKey.isPressed) direction -= 1f;
        if (Keyboard.current.dKey.isPressed) direction += 1f;

        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;
        bool runHeld = Keyboard.current.leftShiftKey.isPressed;
        
        if (_controller.isGrounded) // Ground-based movement
        {
            if (direction != 0f)
            {
                _xVelocity += direction * groundAcceleration * Time.deltaTime;
                transform.rotation = (direction > 0f) ? _facingRight: _facingLeft;
            }
            else
                _xVelocity = Mathf.MoveTowards(_xVelocity, 0f, groundAcceleration * Time.deltaTime);

            if (jumpPressedThisFrame)
            {
                float jumpImpulse = 2f * apexHeight / apexTime;
                _yVelocity = jumpImpulse;
            }
            else if (_yVelocity < 0f)
                _yVelocity = -1f; // Keep it sticky (i.e. stay grounded)
        }
        else // Air-based movement
        {
            float gravity = -2f * apexHeight / (apexTime * apexTime);

            if (!jumpHeld)
                gravity *= 2f;
            
            _yVelocity += gravity * Time.deltaTime;
            _xVelocity += direction * airAcceleration * Time.deltaTime;
            // if (direction != 0)
            //     _xVelocity = direction * Mathf.Abs(_xVelocity);
        }

        // Speed Clamping
        float xMaxSpeed = runHeld ? runSpeed: walkSpeed;
        _xVelocity = Mathf.Clamp(_xVelocity, -xMaxSpeed, xMaxSpeed);
        _yVelocity = Mathf.Clamp(_yVelocity, -yMaxSpeed, yMaxSpeed);

        // Apply velocity to change position
        Vector3 deltaPosition = new Vector3(_xVelocity, _yVelocity, 0f) * Time.deltaTime;
        CollisionFlags collisionFlags = _controller.Move(deltaPosition);
        
        // Reset velocities based on collisions
        if ((collisionFlags & CollisionFlags.Above) != 0 && _yVelocity > 0f)
            _yVelocity = 0f;

        if ((collisionFlags & CollisionFlags.Sides) != 0)
            _xVelocity = 0f;

        _animator.SetFloat("Speed", Mathf.Abs(_xVelocity));
        _animator.SetBool("Grounded", _controller.isGrounded);
    }

    // For hitting blocks with thy noggin
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Make sure you're below
        if (hit.normal.y < -0.5f && Time.time > refresh)
        {
            // Grab a block and call its OnClick function
            Block block = hit.collider.GetComponentInParent<Block>();
            if (block != null)
            {
                block.OnClicked();
                // Don't farm coins by sliding along block
                refresh = Time.time + 0.5f;
            }
        }
    }
}
