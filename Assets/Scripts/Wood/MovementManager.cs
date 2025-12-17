using UnityEngine;

public class MovementManager : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2f; 
    public float leftLimit = -3f; 
    public float rightLimit = 3f; 

    public int direction = 1; 


    public int Direction => direction;

    void Update()
    {
        MovePlatform();
    }

    void MovePlatform()
    {

        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);


        if (transform.position.x >= rightLimit)
        {
            direction = -1; 
        }
        else if (transform.position.x <= leftLimit)
        {
            direction = 1; 
        }
    }
}
