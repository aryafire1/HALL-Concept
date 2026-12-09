using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputScript : MonoBehaviour
{
    public float speed, jumpForce;
    float direction;
    Rigidbody rb;

    void Awake()
    {
        rb = this.gameObject.GetComponent<Rigidbody>();
    }

    void Update()
    {
        rb.velocity = new Vector3(direction * speed, rb.velocity.y, rb.velocity.z);
    }

    void OnMove(InputValue value)
    {
        direction = value.Get<float>();
    }

    void OnJump(InputValue value)
    {
        rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
    }
}
