using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicaoDeCena : MonoBehaviour
{
    [Tooltip("Nome exato da cena que vai ser carregada. Ex: 'Sala'")]
    public string nomeDaCenaDestino;

    [Tooltip("O ID do PontoDeSpawn onde o jogador deve nascer lá na outra cena. Ex: 'VindoDoQuarto'")]
    public string idDoAlvoSpawn;

    // Função que será chamada no UnityEvent do objeto interagível
    public void Viajar()
    {
        // Avisa ao PlayerController qual porta ele deve procurar na próxima cena
        PlayerController.proximoSpawnId = idDoAlvoSpawn;
        
        // Carrega a nova tela
        SceneManager.LoadScene(nomeDaCenaDestino);
    }
}