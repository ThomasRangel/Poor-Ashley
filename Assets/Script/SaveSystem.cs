using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    // Salva o progresso de um puzzle ou item (Ex: "ChaveColetada", 1)
    public void SalvarEstado(string chave, int valor)
    {
        PlayerPrefs.SetInt(chave, valor);
        PlayerPrefs.Save();
        Debug.Log($"Progresso salvo: {chave} = {valor}");
    }

    // Carrega o estado para saber se algo já foi feito
    public int CarregarEstado(string chave, int valorPadrao = 0)
    {
        return PlayerPrefs.GetInt(chave, valorPadrao);
    }
}