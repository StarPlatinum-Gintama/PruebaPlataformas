using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveScript : MonoBehaviour
{
    SpriteRenderer sr;
    PlayerInput input;
    Rigidbody2D rb;

    [Header("Properties")]
    [SerializeField] private float moveForce = 200f;
    [SerializeField] private float jumpForce = 4f;

    [SerializeField] GameObject respawnPoint;
    float respawnX;
    float respawnY;
    [SerializeField]bool hasKey;

    private InputAction move;
    private InputAction jump;

    [SerializeField]private bool isGrounded;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        //respawnX = respawnPoint.GetComponent<Transform.position.x>();

        isGrounded = true;

        move = input.actions["Move"];
        jump = input.actions["Jump"];
        hasKey = false;
    }

    private void PlayerMovement()
    {
        UnityEngine.Vector2 movement = move.ReadValue< UnityEngine.Vector2>();

        rb.AddForce(UnityEngine.Vector2.right * moveForce * movement.x, ForceMode2D.Force);

        if (movement.x != 0f)
        {
            
            if (movement.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }
    }

    private void FixedUpdate()
    {
        PlayerMovement();
    }
    void Update()
    {
       
        if (isGrounded && jump.WasPressedThisFrame())
        {
            rb.AddForce(UnityEngine.Vector2.up * jumpForce,ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            isGrounded = true;
        }
    }
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.gameObject.tag == "Key")
        {
            hasKey = true;
        }

        if (collision.gameObject.tag == "Door" && hasKey)
        {
            this.gameObject.SetActive(false);
            Debug.Log("Has Ganado");
        }

        if (collision.gameObject.tag == "Slime")
        {
            this.gameObject.SetActive(false);
            Debug.Log("Te has muerto");
        }
    }
}
