using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public void PlayGame()
    {
        SceneManager.LoadScene("nivel1");
        ScoreCounter.coinAmount = 0;
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Estamos Fora da aplicação :D");
    }

}
