using UnityEngine;

public class Collectable : MonoBehaviour
{
    float range = 0.4f;
    Vector3 m_startPosition;
    void Start()
    {
        m_startPosition = transform.position;
    }
    void OnTriggerStay(Collider other)
    {
        // If the other gameobject has a score component, increment it
        other.gameObject.GetComponent<Score>().IncreamentScore();

        //Move the position to a new random position within the board bounds
        transform.position = new Vector3(Random.Range(-range, range),
                                         transform.position.y,
                                         Random.Range(-range, range));
    }
    
    public void ResetPosition()
    {
        transform.position = m_startPosition;
    }
}
