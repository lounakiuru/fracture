using UnityEngine;
using UnityEngine.SceneManagement;

public class BubbleText : MonoBehaviour
{
    [SerializeField] private SpriteRenderer nextScreen;
    [SerializeField] private SpriteRenderer blackground;
    public Color color;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        nextScreen.enabled = false;
        blackground.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            nextScreen.enabled = true;
            blackground.enabled = true;
            Invoke("FadeOut", 5);
            Invoke("NextScene", 7);
        }
    }

    private void FadeOut()
    {
        nextScreen.color = color;
    }

    private void NextScene()
    {
        SceneManager.LoadScene("Level 1");
    }
}
