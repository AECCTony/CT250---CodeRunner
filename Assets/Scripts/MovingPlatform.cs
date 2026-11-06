using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Vector3 posA;
    private Vector3 posB;
    private bool movingToB = true;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Please assign Point A and Point B in the inspector!");
            enabled = false;
            return;
        }

        // Lock in the world positions so they don't move with the platform
        posA = pointA.position;
        posB = pointB.position;
    }

    void Update()
    {
        Vector3 targetPosition = movingToB ? posB : posA;

        // Move towards target
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Check distance
        float distance = Vector3.Distance(transform.position, targetPosition);
        if (distance < 0.1f)
        {
            Debug.Log("Reached " + (movingToB ? "Point B" : "Point A") + "! Switching direction.");
            movingToB = !movingToB; // Switch direction
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.collider.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.collider.transform.SetParent(null);
        }
    }
}