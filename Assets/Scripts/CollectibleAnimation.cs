using UnityEngine;

public class CollectibleAnimation : MonoBehaviour
{
    public float rotationSpeed = 90f; 
    public float floatSpeed = 2f;     
    public float floatHeight = 0.2f;  

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
