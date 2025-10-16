using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;  // needed for UI Image

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private float _runSpeed = 8f;
    [SerializeField] private float _jumpForce = 5f;

    [Header("Stamina")]
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _staminaDrain = 20f;  // stamina per second while running
    [SerializeField] private float _staminaRegen = 10f;  // stamina per second when not running
    private float _currentStamina;

    [Header("Others")]
    [SerializeField] private Image staminaBar; // drag your UI Image here in Inspector
    [SerializeField] private TMP_Text playerHpTxt;
    [SerializeField] private BoxCollider2D _playerFeetCollider;

    [SerializeField] private SpriteRenderer spriteRenderer; // assign your player sprite in Inspector
    private bool facingRight = true;



    Rigidbody2D _playerRb;
    bool spaceJumpPressed;

    public static int playerHP = 3;
    public static bool isPaused = false;


    private float origWalkSpeed = 0;
    private float origRunSpeed = 0;
    private float origJumpForce = 0;


    void Start()
    {
        _playerRb = GetComponent<Rigidbody2D>();
        _currentStamina = _maxStamina; // start full stamina
        playerHpTxt.text = "HP : " + playerHP.ToString();

        origWalkSpeed = _walkSpeed;
        origRunSpeed = _runSpeed;
        origJumpForce = _jumpForce;

    }

    void Update()
    {
        PlayerStamina();

        spaceJumpPressed = Input.GetButtonDown("Jump") ? true : spaceJumpPressed;
    }

    private void FixedUpdate()
    {
        PlayerMove();
        PlayerJump();
    }

    private void PlayerMove()
    {
        float horizontalAxis = Input.GetAxis("Horizontal");
        float speed = (Input.GetKey(KeyCode.LeftShift) && _currentStamina > 0) ? _runSpeed : _walkSpeed; //first value in ? is true, second is false

        Vector2 horizontalMovement = new Vector2(horizontalAxis * speed, _playerRb.linearVelocity.y);

        _playerRb.linearVelocity = horizontalMovement;

        Flip(horizontalAxis);

    }


    private void PlayerJump()
    {
        if (spaceJumpPressed && _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")) && !isPaused)
        {
            Vector2 jumpVelocity = new Vector2(_playerRb.linearVelocity.x, _jumpForce);
            _playerRb.linearVelocity = jumpVelocity;
        }
        spaceJumpPressed = false;
    }


    private void PlayerStamina()
    {
        // Handle stamina
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetAxis("Horizontal") != 0 && _currentStamina > 0)
        {
            _currentStamina -= _staminaDrain * Time.deltaTime;
            if (_currentStamina < 0) _currentStamina = 0;
        }
        else
        {
            _currentStamina += _staminaRegen * Time.deltaTime;
            if (_currentStamina > _maxStamina) _currentStamina = _maxStamina;
        }

        // Update stamina bar UI
        if (staminaBar != null)
        {
            staminaBar.fillAmount = _currentStamina / _maxStamina;
        }
    }



    public void StopAllPlayerMovement()
    {
        _walkSpeed = 0;
        _runSpeed = 0;
        _jumpForce = 0;
        Debug.Log("StopAllPlayer");
    }

    public void ReturnAllPlayerMovements()
    {
        _walkSpeed = origWalkSpeed;
        _runSpeed = origRunSpeed;
        _jumpForce = origJumpForce;
        Debug.Log("ReturnAllPlayer");
    }




    private void OnEnable()
    {
        enemy.OnPlayerHit += TakeDamage;
    }

    private void OnDisable()
    {
        enemy.OnPlayerHit -= TakeDamage;
    }

    private void TakeDamage(int amount)
    {
        playerHP -= amount;
        Debug.Log($"Player took {amount} damage! Health now: {playerHP}");

        playerHpTxt.text = "HP : " + playerHP.ToString();
    }


    private void Flip(float horizontal)
    {
        if ((horizontal > 0 && !facingRight) || (horizontal < 0 && facingRight))
        {
            facingRight = !facingRight;

            // Flip the sprite
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

}
