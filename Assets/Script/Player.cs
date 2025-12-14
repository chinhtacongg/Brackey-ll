using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    private Rigidbody2D rb;
    private Animator animator;
    bool isGround;
    private GameManager gameManager;
    private AudioManager audioManager;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMoveMent();
        PlayerJump();
        UpdateAnimation();
    }


    private void PlayerMoveMent()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * speed , rb.velocity.y);
        if(moveInput < 0f) transform.localScale = new Vector3(-1,1,1);
        else if(moveInput > 0f) transform.localScale = new Vector3(1,1,1);

    }
    private void PlayerJump()
    {
        isGround = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        if (Input.GetButtonDown("Jump") && isGround)
        {
            audioManager.JumpSound();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.velocity.x) > 0.1f;
        bool isJumping = !isGround;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("Trap"))
        {
            gameManager.GameOver();
        }
        else if (collision.CompareTag("Coin"))
        {
            audioManager.CoinSound();
            Destroy(collision.gameObject);
            gameManager.AddScore(1);
        }else if (collision.CompareTag("Key"))
        {
            gameManager.GameWin();
        }
    }





}
