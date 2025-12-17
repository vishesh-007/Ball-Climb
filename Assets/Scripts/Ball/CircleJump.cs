
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CircleJump : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 13f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private MovementManager currentPlatform;  

    private bool hasLeftGround = false;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }

    private void Update()
    {

        float camBottom = Camera.main.transform.position.y - Camera.main.orthographicSize - 1f;


        if ((Mouse.current.leftButton.wasPressedThisFrame ||
             Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true)
             && isGrounded)
        {
            Jump();
        }


        if (transform.position.y < camBottom)
        {
            Debug.Log("GAME OVER"); 
            GameManager.Instance.GameOver();
        }
    }

    private void Jump()
    {
        isGrounded = false;
        currentPlatform = null;
        hasLeftGround = true;   

        //rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wood"))
        {
            ContactPoint2D contact = collision.contacts[0];

            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                currentPlatform = collision.collider.GetComponent<MovementManager>();

                
                WoodState woodState = collision.collider.GetComponent<WoodState>();
                if (woodState != null && !woodState.hasScored)
                {
                    woodState.hasScored = true;
                    ScoreManager.Instance.AddScore(1);
                }
            }
        }

        
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            currentPlatform = null;

           
            if (hasLeftGround)
            {
                GameManager.Instance.GameOver();
            }
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wood"))
        {
            isGrounded = false;
            currentPlatform = null;
        }
    }

    private void FixedUpdate()
    {
        
        if (isGrounded && currentPlatform != null)
        {
            rb.position += (Vector2)(currentPlatform.transform.right *
                                     currentPlatform.speed *
                                     currentPlatform.Direction *
                                     Time.fixedDeltaTime);
        }
    }
}