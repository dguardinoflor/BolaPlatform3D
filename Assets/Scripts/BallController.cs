using UnityEngine;
using System.Collections;

public class BallController : MonoBehaviour
{
    
    public float moveSpeed = 10f;
    public float jumpForce = 8f;
    private Rigidbody rb;
    private bool isGrounded = true;

    public float fallBoundary = -10f;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        startPosition = transform.position;
    }

    void Update()
    {
      
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
           
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            isGrounded = false;
        }

        if (transform.position.y < fallBoundary)
        {
            Respawn();
        }
    }

    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

      
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

      
        rb.AddForce(movement * moveSpeed, ForceMode.Acceleration);
    }

    private void OnCollisionEnter(Collision collision)
    {
       
        if (collision.gameObject.CompareTag("Platform") || collision.gameObject.CompareTag("StartPlatform"))
        {
            isGrounded = true;

            if (collision.gameObject.TryGetComponent<PlatformDisappear>(out PlatformDisappear platformScript))
            {
                platformScript.StartDisappearing();
            }
        }
        else if (collision.gameObject.CompareTag("Goal"))
        {
            Debug.Log("¡¡VICTORIA!!");
        }
    }

    void Respawn()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        isGrounded = true;

        Debug.Log("Respawn activado.");
    }
}