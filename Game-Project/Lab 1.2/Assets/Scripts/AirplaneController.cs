using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AirplaneController : MonoBehaviour
{
    public float speed = 10f;
    public float rotationSpeed = 70f;
    public float acceleration = 5f;

    private float currentSpeed = 0f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = 0f;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
            currentSpeed += acceleration * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            currentSpeed -= acceleration * Time.deltaTime;

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, speed);

        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up, horizontal * rotationSpeed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position - transform.forward * currentSpeed * Time.fixedDeltaTime);
    }

     public void StopPlane()
    {
        currentSpeed = 0f;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.linearVelocity = Vector3.zero;
        }
        // tắt nhận input để đứng im
        this.enabled = false;
    }
}
