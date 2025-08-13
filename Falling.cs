using UnityEngine;

public class Falling : MonoBehaviour
{
    public float xPos;
    public float yPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.transform.position = new Vector3(xPos, yPos, -5f);
    }
}
