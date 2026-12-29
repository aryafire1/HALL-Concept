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
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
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
        rb.AddForce(Vector2.up * jumpForce, ForceMode.Impulse);
    }

    void OnDash(InputValue value)
    {
        // teleports player rn fix later
        rb.AddForce(dashForce * dashDirection * Vector2.right, ForceMode.Impulse);
    }

    void OnInteract(InputValue value)
    {
        PhaseManager.main.Event_Interact?.Invoke();
    }
}
