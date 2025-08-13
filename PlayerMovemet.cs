using UnityEngine;

public class PlayerMovemet : MonoBehaviour
{
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    [SerializeField] private float speedcap;



    [SerializeField] private Vector2 boxSize;
    [SerializeField] private float castLen;

    [SerializeField] private Vector2 ClimbBoxSize;
    [SerializeField] private float ClimbCastLen;
    [SerializeField] private float ClimbCastheight;

    public LayerMask groundLayer;
    public LayerMask climbLayer;

    private bool facingRight = true;
    private bool climbing = false;

    // Update is called once per frame
    private void Update()
    {

        // jumping
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("'Space' pressed");
            if (OnGround() || climbing)
            {
                playerRigidbody.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
                if (climbing)
                {
                    StopClimbing();
                    if (facingRight)
                    {
                        playerRigidbody.AddForce(new Vector2(-jumpForce/1.5f, 0), ForceMode2D.Impulse);
                    }
                    else
                    {
                        playerRigidbody.AddForce(new Vector2(jumpForce / 1.5f, 0), ForceMode2D.Impulse);
                    }
                }

                //animation

                playerAnimator.SetBool("Jump", true);
                Invoke("RemoveJump", 1f);
            }
        }

        //animation

        playerAnimator.SetFloat("Speed", Mathf.Abs(playerRigidbody.linearVelocityX));

        if (playerRigidbody.linearVelocityY < -1f && !climbing)
        { playerAnimator.SetBool("Falling", true); }

        else { playerAnimator.SetBool("Falling", false); }


    }

    void FixedUpdate()
    {
        if (climbing)
        {
            playerRigidbody.linearVelocityY = 0f;
            playerRigidbody.linearVelocityX = 0f;
        }

        // adding inputs

        if (Input.GetKey(KeyCode.A))
        {
            Debug.Log("'A' pressed");
            playerRigidbody.AddForce(new Vector2(-moveSpeed, 0));
            playerSpriteRenderer.flipX = true;
            if (climbing) { StopClimbing(); }
            facingRight = false;

            /*if (CanClimb() && OffGround())
            {
                StartClimbing();
            }*/
        }
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("'D' pressed");
            playerRigidbody.AddForce(new Vector2(moveSpeed, 0));
            playerSpriteRenderer.flipX = false;
            if (climbing) { StopClimbing(); }
            facingRight = true;

            /*'if (CanClimb() && OffGround())
            {
                StartClimbing();
            }*/
        }

        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("'W' pressed");
            if (climbing)
            {
                playerRigidbody.linearVelocityY = moveSpeed / 5;
            }
            else if (CanClimb())
            {
                StartClimbing();
            }
        }
        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("'S' pressed");
            if (climbing)
            {
                playerRigidbody.linearVelocityY = -moveSpeed / 5;
            }
            else if (CanClimb())
            {
                StartClimbing();
            }
        }

        //check climbing
        if (!CanClimb())
        {
            StopClimbing();
        }

        //capping x speed
        if (playerRigidbody.linearVelocityX > speedcap)
        {
            playerRigidbody.linearVelocityX = speedcap;
        }

        else if (playerRigidbody.linearVelocityX < -speedcap)
        {
            playerRigidbody.linearVelocityX = -speedcap;
        }

        playerAnimator.SetFloat("VerticalSpeed", playerRigidbody.linearVelocityY);
    }

    private bool OnGround()
    {
        if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castLen, groundLayer))
        {return true;}
        else
        {return false;}
    }

    /*private bool OffGround()
    {
        if (Physics2D.BoxCast(transform.position, new Vector2(boxSize.x*3, boxSize.y), 0, -transform.up, castLen*3, groundLayer))
        {return false;}
        else
        {return true;}
    }*/

    private bool CanClimb()
    {
        if (facingRight)
        {
            if (Physics2D.BoxCast(new Vector3(transform.position.x, transform.position.y - ClimbCastheight, transform.position.z), ClimbBoxSize, 0, transform.right, ClimbCastLen, climbLayer))
            {return true;}
            else
            { return false;}
        }
        else
        {
            if (Physics2D.BoxCast(new Vector3(transform.position.x, transform.position.y - ClimbCastheight, transform.position.z), ClimbBoxSize, 0, -transform.right, ClimbCastLen, climbLayer))
            { return true; }
            else
            { return false; }
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castLen, boxSize);
        if (facingRight)
        {
            Gizmos.DrawWireCube(new Vector3(transform.position.x, transform.position.y - ClimbCastheight, transform.position.z) + transform.right * ClimbCastLen, ClimbBoxSize);
        }
        else
        {
            Gizmos.DrawWireCube(new Vector3(transform.position.x, transform.position.y - ClimbCastheight, transform.position.z) - transform.right * ClimbCastLen, ClimbBoxSize);
        }
    }

    private void RemoveJump()
    {
        playerAnimator.SetBool("Jump", false);
    }

    private void StartClimbing()
    {
        climbing = true;
        playerRigidbody.gravityScale = 0;
        playerAnimator.SetBool("Climbing", true);
    }

    private void StopClimbing()
    {
        climbing = false;
        playerRigidbody.gravityScale = 2;
        playerAnimator.SetBool("Climbing", false);
    }
}
