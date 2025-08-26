using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayGame : MonoBehaviour
{
    public void PlayGameMethod()
    {
        SceneManager.LoadScene("GameScene");
    }
}
