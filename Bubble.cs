using UnityEngine;

public class Bubble : MonoBehaviour
{
    [SerializeField] private GameObject text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.SetActive(false);
    }

   private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "player")
        {
            Debug.Log("Pelaaja lahella kuplaa...");
            text.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name == "player")
        {
            Debug.Log("Pelaaja ei lahella kuplaa...");
            text.SetActive(false);
        }
    }

}
