using UnityEngine;

public class Fading : MonoBehaviour
{
    SpriteRenderer spr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    public void FadeIntoBlack()
    {
        Color color;
        float a = 0f;
        color = GetComponent<SpriteRenderer>().color;
        color.a = 0;
        Debug.Log("Fading starts");
        while (a <= 1)
        {
            color.a = a;
            a += 0.01f;
        }
    }
}
