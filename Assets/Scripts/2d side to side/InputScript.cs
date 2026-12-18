using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputScript : MonoBehaviour
{
    public float speed, jumpForce, dashForce;
    float direction, dashDirection;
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
        if (direction != 0)
        {
            dashDirection = direction;
        }
    }

    void OnJump(InputValue value)
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnDash(InputValue value)
    {
        // teleports player rn fix later
        rb.AddForce(dashForce * dashDirection * Vector3.right, ForceMode.Impulse);
    }
}
