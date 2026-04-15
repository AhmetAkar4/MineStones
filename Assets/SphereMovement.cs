using UnityEngine;

public class SphereMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpHeight = 2f;
    public float jumpTimer = 0f;
    private Rigidbody rb;
    private void Start()
    {
         rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        jumpTimer = Time.deltaTime;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x,0,z) * speed * Time.deltaTime);
        if (Input.GetAxis("Jump") == 1)
        {
            rb.AddForce(Vector3.up * jumpHeight);
        }
    }

}
