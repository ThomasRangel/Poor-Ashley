using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Jogar()
    {
        SceneManager.LoadScene("Tela1");
    }

    public void SairDoJogo()
    {
        Application.Quit();
        Debug.Log("O jogo foi fechado.");
    }
}

