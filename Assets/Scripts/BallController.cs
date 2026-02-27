using UnityEngine;
using UnityEngine.Rendering;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 1f;
    public float acceleration = 1f;

    private Vector2 direcion  = Vector2.right;
    private Rigidbody2D rb;
    private Vector2 startPosition;


    
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }

    private void FixedUpdate() // precicion silumulacion
    {
        rb.linearVelocity = speed * direcion.normalized;

    }

    void HandleInput()
    {

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(x, y);

        if (input != Vector2.zero) direcion = input;


        if (Input.GetKey(KeyCode.E))
        {
            speed += acceleration * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.Q))
        {
            speed -= acceleration * Time.deltaTime;

            speed = Mathf.Max(0, speed);

        }

        if (Input.GetKey(KeyCode.R))
        {

            Resetball();

        }
    }

    void Resetball()
    {
        transform.position = startPosition;
        transform.position = direcion;
        speed = 5f;
        rb.linearVelocity = Vector2.zero;
    }
}
