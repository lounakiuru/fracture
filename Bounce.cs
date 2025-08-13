using UnityEngine;

public class Bounce : MonoBehaviour
{
    public float up;

    private void OnTriggerEnter2D(Collider2D collision)
    {
       if (collision.gameObject.name == "player")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * up, ForceMode2D.Impulse);
        }
    }
}
