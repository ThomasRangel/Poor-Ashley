using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteca necessária para trabalhar com cenas!
// Guarda a informação de qual porta devemos procurar quando a cena carregar

public class PlayerController : MonoBehaviour
{
    // Singleton do Player: garante que só exista UM jogador no jogo inteiro
    public static PlayerController Instancia;
    public static string proximoSpawnId = "";
    public float velocidade = 5f;
    private Coroutine rotinaDeMovimento;

    void Awake()
    {
        // Se já existe um Player e não for este, destrua-o (evita clones ao voltar de cena)
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        // Marca este Player como o original e o torna imortal entre as cenas
        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    // OnEnable e OnDisable fazem o script "escutar" a mudança de cenas
    void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    // Esta função roda AUTOMATICAMENTE toda vez que uma nova cena é aberta
   private void AoCarregarCena(Scene cena, LoadSceneMode modo)
{
    if (rotinaDeMovimento != null) StopCoroutine(rotinaDeMovimento);

    // Encontra todos os pontos de spawn da cena atual
    PontoDeSpawn[] pontosDeSpawn = FindObjectsOfType<PontoDeSpawn>();
    PontoDeSpawn pontoCorreto = null;

    // Procura na lista o ponto que tenha o mesmo ID que o jogador está procurando
    foreach (PontoDeSpawn ponto in pontosDeSpawn)
    {
        if (ponto.idDoSpawn == proximoSpawnId)
        {
            pontoCorreto = ponto;
            break; // Achou! Pode parar de procurar.
        }
    }

    // Se encontrou o ponto correto, teleporta o jogador
    if (pontoCorreto != null)
    {
        transform.position = pontoCorreto.transform.position;
    }
    // Se não encontrou, mas existem spawns na cena (útil para testes quando você dá Play direto na sala)
    else if (pontosDeSpawn.Length > 0)
    {
        transform.position = pontosDeSpawn[0].transform.position;
        Debug.LogWarning("Nasceu no primeiro spawn encontrado, pois o ID não bateu ou estava vazio.");
    }
}

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 posicaoMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(posicaoMouse, Vector2.zero);

            if (hit.collider != null)
            {
                Interactable objetoInterativo = hit.collider.GetComponent<Interactable>();
                
                if (objetoInterativo != null)
                    MoverEInteragir(objetoInterativo);
                else
                    MoverPara(posicaoMouse);
            }
            else
            {
                MoverPara(posicaoMouse);
            }
        }
    }

    private void MoverPara(Vector2 destino)
    {
        if (rotinaDeMovimento != null) StopCoroutine(rotinaDeMovimento);
        rotinaDeMovimento = StartCoroutine(RotinaMover(destino, null));
    }

    private void MoverEInteragir(Interactable alvo)
    {
        if (rotinaDeMovimento != null) StopCoroutine(rotinaDeMovimento);
        Vector2 destino = alvo.pontoDeInteracao != null ? (Vector2)alvo.pontoDeInteracao.position : (Vector2)alvo.transform.position;
        rotinaDeMovimento = StartCoroutine(RotinaMover(destino, alvo));
    }

    private IEnumerator RotinaMover(Vector2 destino, Interactable alvoParaInteragir)
    {
        while (Vector2.Distance(transform.position, destino) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
            yield return null; 
        }

        if (alvoParaInteragir != null)
        {
            alvoParaInteragir.ExecutarInteracao();
        }
    }
}