using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;  // needed for UI Image

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private float _runSpeed = 8f;
    [SerializeField] private float _jumpForce = 12f;

    [Header("Stamina")]
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _staminaDrain = 20f; 
    [SerializeField] private float _staminaRegen = 10f;
    private float _currentStamina;

    [Header("Others")]
    [SerializeField] private Image staminaBarImage;
    [SerializeField] private BoxCollider2D playerFeetCollider;
    [SerializeField] private CapsuleCollider2D playerCollider;

    private Rigidbody2D _playerRb;
    private SpriteRenderer playerSprite;
    private bool spaceJumpPressed;
    private float origWalkSpeed = 0;
    private float origRunSpeed = 0;
    private float origJumpForce = 0;

    private bool playerIsNotPaused = true;
    private bool isExhausted = false;



    void Start()
    {
        _playerRb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        _currentStamina = _maxStamina; // start full stamina

        origWalkSpeed = _walkSpeed;
        origRunSpeed = _runSpeed;
        origJumpForce = _jumpForce;
    }

    void Update()
    {
        if(playerIsNotPaused)
        {
            PlayerStamina();

            spaceJumpPressed = Input.GetButtonDown("Jump") ? true : spaceJumpPressed;
        }
        else
        {
            StaminaRegen();
        }

        
    }

    private void FixedUpdate()
    {
        if(playerIsNotPaused)
        {
            PlayerMove();
            PlayerJump();
        }
    }

    //================================================================================================================================================================

    private void PlayerMove()
    {
        float horizontalAxis = Input.GetAxis("Horizontal");
        float speed = (Input.GetKey(KeyCode.LeftShift) && _currentStamina > 0 && !isExhausted) ? _runSpeed : _walkSpeed; //first value in ? is true, second is false

        Vector2 horizontalMovement = new Vector2(horizontalAxis * speed, _playerRb.linearVelocity.y);

        _playerRb.linearVelocity = horizontalMovement;

        Flip(horizontalAxis);
    }

    //================================================================================================================================================================

    private void PlayerJump()
    {
        if (spaceJumpPressed && playerFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            Vector2 jumpVelocity = new Vector2(_playerRb.linearVelocity.x, _jumpForce);
            _playerRb.linearVelocity = jumpVelocity;
        }
        spaceJumpPressed = false;
    }

    //================================================================================================================================================================

    private void PlayerStamina()
    {
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetAxis("Horizontal") != 0 && _currentStamina > 0 && !isExhausted)
        {
            StaminaDrain();
        }
        else
        {
            StaminaRegen();
        }

        // Update stamina bar UI
        if (staminaBarImage != null)
        {
            staminaBarImage.fillAmount = _currentStamina / _maxStamina;
        }
    }
    

    private void StaminaDrain()
    {
        _currentStamina -= _staminaDrain * Time.deltaTime;
        if (_currentStamina < 0)
        {
            isExhausted = true;
            _currentStamina = 0;
            _runSpeed = _walkSpeed;
        }
    }

    private void StaminaRegen()
    {
        _currentStamina += _staminaRegen * Time.deltaTime;

        if (_currentStamina > _maxStamina)
            _currentStamina = _maxStamina;


        if (isExhausted)
        {
            Debug.Log("Player is tired");
            if (_currentStamina >= _maxStamina)
            {
                isExhausted = false;
                _runSpeed = origRunSpeed;
                Debug.Log("Player is ready to run again");
            }
        }

        // Update stamina bar UI
        if (staminaBarImage != null)
        {
            staminaBarImage.fillAmount = _currentStamina / _maxStamina;
        }
    }

    //================================================================================================================================================================

    public void StopAllPlayerMovement()
    {
        _playerRb.linearVelocity = Vector2.zero;
        _walkSpeed = 0;
        _runSpeed = 0;
        _jumpForce = 0;
        playerIsNotPaused = false;
    }

    public void ReturnAllPlayerMovements()
    {
        _walkSpeed = origWalkSpeed;
        _runSpeed = origRunSpeed;
        _jumpForce = origJumpForce;
        playerIsNotPaused = true;
    }

    public void ChangePlayerTagToHide()
    {
        playerSprite.enabled = false;
        playerCollider.enabled = false;
        tag = ("PlayerStop");
    }

    public void ReturnPlayerTagToUnHide()
    {
        tag = ("Player");
        playerSprite.enabled = true;
        playerCollider.enabled = true;
    }


    private void Flip(float horizontal)
    {
        if (horizontal > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (horizontal < 0)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
    }



    public void AddJumpForce()
    {
        _jumpForce = 15;
    }

    public void ReturnJumpForce()
    {
        _jumpForce = 12;
    }
}
