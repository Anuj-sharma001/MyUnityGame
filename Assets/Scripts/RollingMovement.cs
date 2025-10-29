using UnityEngine;

public class RollingMovement : MonoBehaviour
{   
    [SerializeField] float m_speed = 1f;
    Rigidbody m_rigidbody;
    [HideInInspector] public Vector3 m_movementDirection;
    Vector3 m_startPosition;

    void Start()
    {
        // gather components and variables that will be needed later 
        m_rigidbody = GetComponent<Rigidbody>();
        m_startPosition = transform.position;
    }

    void FixedUpdate()
    {
        // every physics tick,add a force equal to the movement vector multiplied by speed
        m_rigidbody.AddForce(m_movementDirection * m_speed);

        //If the y position of the sphere is below the respwnawn height, reset its position
        if (transform.position.y <= GameManager.RespawnHeight)
            ResetPosition();
  
    }

    public void ResetPosition()
    {
        // reset the velocity to zero and set the position back to the start
        m_rigidbody.linearVelocity = Vector3.zero;
        m_rigidbody.angularVelocity = Vector3.zero;
        transform.position = m_startPosition;

    }
        
}
