using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Camera mainCamera;

    public Rigidbody rb;
    public float speed;
    public float runSpeed;
    public float jumpForce;
    public float jumpGravityMultiplier;
    public int jumpCount;
    public float maxYVelocity;
    public LayerMask lookAtLayerMask;

    private Vector3 _direction;
    private bool _isTouchingGround;
    private int _currentJumpCount;

    public int startHealth;
    private int _currentHealth;

    public Healthbar healthBar;

    private PlayerAnimationState _curAnimationState;

    [SerializeField] private Animator animator;

    public GameObject shadowSprite;

    public LayerMask jumpLayerMask;

    public void RestartPlayer()
    {
        gameObject.SetActive(true);
        transform.position = Vector3.zero;
        _currentHealth = startHealth;
        healthBar.SetHealth(1);
        shadowSprite.SetActive(true);
        ChangeAnimationState(PlayerAnimationState.Idle);
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }    

    private void Update()
    {
        if (GameDirector.instance.gameState != GameState.GamePlay)
        {
            if (GameDirector.instance.gameState == GameState.Win)
            {
                rb.linearVelocity = Vector3.zero;
                ChangeAnimationState(PlayerAnimationState.Idle);
            }
            return;
        }
        MovePlayer();
        CheckIfTouchingGround();
        CheckForJump();
        ApplyJumpGravity();
        ClampVelocity();
        LookAtMouse();
        CheckIfFellDown();
    }

    private void CheckIfFellDown()
    {
        if (transform.position.y < -10)
        {
            GameDirector.instance.LevelFailed();
        }
    }

    private void LookAtMouse()
    {
        var ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray.origin, ray.direction, out var hitInfo, 50, lookAtLayerMask))
        {
            var lookPos = hitInfo.point;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);
        }
    }

    private void ClampVelocity()
    {
        if (rb.linearVelocity.y < -maxYVelocity)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x , -maxYVelocity, rb.linearVelocity.z);
        }
    }

    private void CheckIfTouchingGround()
    {
        _isTouchingGround = Physics.Raycast(transform.position + Vector3.up * .5f, Vector3.down, 1, jumpLayerMask);
        if (_isTouchingGround && rb.linearVelocity.y < 0)
        {
            _currentJumpCount = 0;
        }
    }

    private void ApplyJumpGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y * jumpGravityMultiplier, rb.linearVelocity.z);
        }
    }

    private void CheckForJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame 
            && _isTouchingGround)
        {
            Jump();
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame
            && _currentJumpCount < jumpCount)
        {
            Jump();
        }     
        
    }

    private void Jump()
    {
        //rb.AddForce(Vector3.up * jumpForce);
        rb.linearVelocity = new Vector3 (rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        _currentJumpCount++;
    }

    private void MovePlayer()
    {
        _direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            _direction += Vector3.forward;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            _direction += Vector3.left;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            _direction += Vector3.back;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            _direction += Vector3.right;
        }

        var yVelocity = rb.linearVelocity;
        yVelocity.x = 0;
        yVelocity.z = 0;

        var currentSpeed = speed;

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            currentSpeed = runSpeed;
        }

        rb.linearVelocity = _direction.normalized * currentSpeed + yVelocity;

        var vel = rb.linearVelocity;
        vel.y = 0;

        if (vel.magnitude > 0)
        {
            ChangeAnimationState(PlayerAnimationState.Run);
        }
        else
        {
            ChangeAnimationState(PlayerAnimationState.Idle);
        }

        var angle = Vector3.SignedAngle(transform.forward, _direction, Vector3.up);
        animator.SetFloat("Direction", angle);
    }

    

    public void GetHit()
    {
        if (GameDirector.instance.gameState != GameState.GamePlay)
        {
            return;
        }
        _currentHealth--;
        GameDirector.instance.audioManager.PlayPlayerHitAS();
        healthBar.SetHealth((float)_currentHealth / startHealth);
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GameDirector.instance.audioManager.PlayPlayerDieAS();
        ChangeAnimationState(PlayerAnimationState.Die);
        GameDirector.instance.LevelFailed();
        shadowSprite.SetActive(false);
    }
    void ChangeAnimationState(PlayerAnimationState desiredState)
    {
        if (desiredState != _curAnimationState)
        {
            if (desiredState == PlayerAnimationState.Run)
            {
                animator.SetTrigger("Run");
            }
            else if (desiredState == PlayerAnimationState.Idle)
            {
                animator.SetTrigger("Idle");
            }
            else if (desiredState == PlayerAnimationState.Die)
            {
                animator.SetTrigger("Die");
            }
            _curAnimationState = desiredState;
        }
    }

}

public enum PlayerAnimationState
{
    Idle,
    Run,
    Die,
}