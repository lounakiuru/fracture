using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void OnPlayButton()
    {
        SceneManager.LoadScene("Alkuanimaatio");
    }
}
