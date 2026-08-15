using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Padrão Singleton para acessar o GameManager de qualquer script facilmente
    public static GameManager Instancia; 

    // Referência a outro script no mesmo GameObject
    public SaveSystem sistemaDeSave; 

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject); // Mantém o GameManager ao trocar de cena
        }
        else
        {
            Destroy(gameObject);
        }

        sistemaDeSave = GetComponent<SaveSystem>();
    }

    // Exemplo de função que pode ser chamada pelo UnityEvent do Interactable
    public void ColetarItem(string nomeDoItem)
    {
        Debug.Log($"Você coletou a {nomeDoItem}!");
        sistemaDeSave.SalvarEstado(nomeDoItem, 1);
        
        // Aqui você chamaria a lógica do seu inventário
    }
}