using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb; 
    private int count;

    private float movementX;
    private float movementY;
    public float speed = 0;
     
    public float jumpForce = 5.0f;     
    private bool isGrounded = true;    
    
    [Header("Game Over Settings")]
    public float fallThreshold = -5f; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        
        Time.timeScale = 1f; 

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(count);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (UIManager.Instance != null) UIManager.Instance.TogglePause();
        }
        
        if (transform.position.y < fallThreshold)
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowDefeat();
            
            Destroy(gameObject); 
        }
    }
     
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x; 
        movementY = movementVector.y; 
    }

    void OnJump()
    {
        bool isPaused = UIManager.Instance != null && UIManager.Instance.IsPaused();

        if (isGrounded && !isPaused)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }
    }

    void FixedUpdate() 
    {
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;


        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();


        Vector3 movement = (cameraForward * movementY) + (cameraRight * movementX);

        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            count++;
            
            if (UIManager.Instance != null) UIManager.Instance.UpdateScore(count);

            if (count >= 12)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowWin();
                
                GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
                if (enemy != null) Destroy(enemy);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowDefeat();
            Destroy(gameObject); 
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true; 
        }
    }
}