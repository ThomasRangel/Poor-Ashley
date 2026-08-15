using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    [Tooltip("O ponto exato para onde o jogador deve andar antes de interagir.")]
    public Transform pontoDeInteracao;

    [Tooltip("Arraste o arquivo de áudio (mp3, wav) que vai tocar nesta interação.")]
    public AudioClip somDaInteracao; // Novo campo para o seu som!

    [Tooltip("Coloque aqui o que acontece quando o jogador interagir com este objeto.")]
    public UnityEvent aoInteragir; 

    public void ExecutarInteracao()
    {
        // 1. Primeiro, tocamos o som (se você tiver colocado um no Inspector)
        if (somDaInteracao != null)
        {
            TocarSom();
        }

        // 2. Depois, executamos os eventos (sumir objeto, abrir porta, etc)
        Debug.Log("Interagindo com: " + gameObject.name);
        aoInteragir.Invoke(); 
    }

    private void TocarSom()
    {
        // Cria um objeto invisível e temporário apenas para tocar o som
        GameObject audioTemp = new GameObject("SomTemporario_" + gameObject.name);
        AudioSource audioSource = audioTemp.AddComponent<AudioSource>();
        
        audioSource.clip = somDaInteracao;
        audioSource.Play();

        // Destrói o objeto invisível automaticamente assim que o som terminar de tocar
        Destroy(audioTemp, somDaInteracao.length);
    }
}