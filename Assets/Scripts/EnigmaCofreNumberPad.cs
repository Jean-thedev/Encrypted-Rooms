using UnityEngine;
using UnityEngine.Events;

public class EnigmaCofreNumberPad : MonoBehaviour
{
    [Header("Senha do Cofre (6 dígitos)")]
    public string senhaCorreta = "152417";
    public int quantidadeDigitos = 6;
    public bool limparAoErrarPrefixo = false;

    [Header("Painel e Áudio")]
    public GameObject objetoPainelCofre;
    public AudioSource audioSource;
    public AudioClip somClique;
    [Range(0f, 1f)]
    public float volumeClique = 1f;
    public AudioClip somSucesso;
    [Range(0f, 1f)]
    public float volumeSucesso = 1f;
    public AudioClip somErro;
    [Range(0f, 1f)]
    public float volumeErro = 1f;

    [Header("Ao Acertar")]
    public UnityEvent aoResolverCofre;

    public bool resolvido { get; private set; }
    private string digitado = "";

    void OnEnable()
    {
        if (!resolvido)
            Limpar();
    }

    public void ReceberDigito(string novoDigito)
    {
        if (resolvido || string.IsNullOrEmpty(novoDigito))
            return;

        TocarSomCofre(somClique, volumeClique);

        digitado += novoDigito;

        if (limparAoErrarPrefixo && !senhaCorreta.StartsWith(digitado))
        {
            FalharELimpar();
            return;
        }

        if (digitado.Length >= quantidadeDigitos)
        {
            if (digitado == senhaCorreta)
                Resolver();
            else
                FalharELimpar();
        }
    }

    public void Limpar()
    {
        digitado = "";
    }

    private void FalharELimpar()
    {
        TocarSomCofre(somErro, volumeErro);
        Limpar();
    }

    private void Resolver()
    {
        resolvido = true;

        TocarSomCofre(somSucesso, volumeSucesso);

        aoResolverCofre?.Invoke();

        if (objetoPainelCofre != null)
            objetoPainelCofre.SetActive(false);
    }

    private void TocarSomCofre(AudioClip clip, float volume)
    {
        if (clip == null) return;

        float volFinal = Mathf.Clamp01(volume);

        if (audioSource != null && audioSource.enabled && audioSource.gameObject.activeInHierarchy)
        {
            audioSource.PlayOneShot(clip, volFinal);
        }
        else
        {
            Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(clip, pos, volFinal);
        }
    }
}