using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    RollingMovement m_RollingMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //gather components
        m_RollingMovement = GetComponent<RollingMovement>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Get the movement vector and apply it to the rolling movement component
        Vector2 movement = context.ReadValue<Vector2>();
        m_RollingMovement.m_movementDirection = new Vector3(movement.x, 0f, movement.y);
    }
}


