using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneVaihto : MonoBehaviour
{
    float time = 1.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("ChangeScene", time);
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene("Tutorial");
    }

}
