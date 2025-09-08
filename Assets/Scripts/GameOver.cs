using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void Menu()
    {
        SceneManager.LoadScene(0);
    }
    public void ReTry()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}