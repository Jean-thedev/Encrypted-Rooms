using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class EnigmaNumberPad : MonoBehaviour
{
    [Header("Configuração da Senha")]
    public string senhaCorreta = "4821";
    public int maximoDigitos = 6;

    [Header("Visor (Opcional)")]
    public TextMeshProUGUI textoVisor;
    public bool permitirTecladoFisico = true;

    [Header("Ao Resolver")]
    public bool resolverCadeadoSala1 = true;
    public bool irDiretoParaSala2 = true;
    public Sprite spriteSala2Inicial;
    public GameObject objetoSala2ParaAtivar;
    public GameObject objetoAnteriorParaDesativar;
    public GameObject telaDoEnigma;
    public GameObject objetoLiberado;
    public GameObject[] objetosParaAtivarAoResolver;
    public GameObject[] objetosParaDesativarAoResolver;
    public float delayFecharAoAcertar = 0.5f;

    [Header("Sons (Opcional)")]
    public AudioClip somTecla;
    public AudioClip somAcerto;
    public AudioClip somErro;

    public bool resolvido { get; private set; }
    private string entradaAtual = "";
    private bool verificando;

    void OnEnable()
    {
        if (!resolvido)
        {
            verificando = false;
            LimparEntrada();
        }
    }

    void Update()
    {
        if (resolvido || verificando || !permitirTecladoFisico)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit0Key.wasPressedThisFrame || Keyboard.current.numpad0Key.wasPressedThisFrame) AdicionarDigito("0");
        else if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame) AdicionarDigito("1");
        else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame) AdicionarDigito("2");
        else if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame) AdicionarDigito("3");
        else if (Keyboard.current.digit4Key.wasPressedThisFrame || Keyboard.current.numpad4Key.wasPressedThisFrame) AdicionarDigito("4");
        else if (Keyboard.current.digit5Key.wasPressedThisFrame || Keyboard.current.numpad5Key.wasPressedThisFrame) AdicionarDigito("5");
        else if (Keyboard.current.digit6Key.wasPressedThisFrame || Keyboard.current.numpad6Key.wasPressedThisFrame) AdicionarDigito("6");
        else if (Keyboard.current.digit7Key.wasPressedThisFrame || Keyboard.current.numpad7Key.wasPressedThisFrame) AdicionarDigito("7");
        else if (Keyboard.current.digit8Key.wasPressedThisFrame || Keyboard.current.numpad8Key.wasPressedThisFrame) AdicionarDigito("8");
        else if (Keyboard.current.digit9Key.wasPressedThisFrame || Keyboard.current.numpad9Key.wasPressedThisFrame) AdicionarDigito("9");
        else if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame) ConfirmarSenha();
    }

    public void AdicionarDigito(string digito)
    {
        if (resolvido || verificando || string.IsNullOrEmpty(digito))
            return;

        int limite = Mathf.Max(1, maximoDigitos);
        if (entradaAtual.Length >= limite)
            return;

        entradaAtual += digito;
        TocarSom(somTecla);
        AtualizarVisor();
    }

    public void LimparEntrada()
    {
        entradaAtual = "";
        AtualizarVisor();
    }

    public void ConfirmarSenha()
    {
        if (resolvido || verificando)
            return;

        if (entradaAtual == senhaCorreta)
        {
            StartCoroutine(RotinaAcerto());
        }
        else
        {
            TocarSom(somErro);
            LimparEntrada();
        }
    }

    private IEnumerator RotinaAcerto()
    {
        verificando = true;
        resolvido = true;

        TocarSom(somAcerto);

        if (objetoLiberado != null)
            objetoLiberado.SetActive(true);

        if (objetosParaAtivarAoResolver != null)
        {
            for (int i = 0; i < objetosParaAtivarAoResolver.Length; i++)
            {
                if (objetosParaAtivarAoResolver[i] != null)
                    objetosParaAtivarAoResolver[i].SetActive(true);
            }
        }

        if (objetosParaDesativarAoResolver != null)
        {
            for (int i = 0; i < objetosParaDesativarAoResolver.Length; i++)
            {
                if (objetosParaDesativarAoResolver[i] != null)
                    objetosParaDesativarAoResolver[i].SetActive(false);
            }
        }

        if (delayFecharAoAcertar > 0f)
            yield return new WaitForSeconds(delayFecharAoAcertar);

        if (ControladorSalaSprite.instancia != null)
        {
            if (irDiretoParaSala2)
            {
                ControladorSalaSprite.instancia.IrParaSala2AoResolverCadeado(
                    spriteSala2Inicial,
                    objetoSala2ParaAtivar,
                    objetoAnteriorParaDesativar,
                    telaDoEnigma,
                    resolverCadeadoSala1
                );
            }
            else if (resolverCadeadoSala1)
            {
                ControladorSalaSprite.instancia.ResolverCadeadoSala1(telaDoEnigma);
            }
            else if (telaDoEnigma != null)
            {
                telaDoEnigma.SetActive(false);
            }
        }
        else if (telaDoEnigma != null)
        {
            telaDoEnigma.SetActive(false);
        }

        verificando = false;
    }

    private void AtualizarVisor()
    {
        if (textoVisor != null)
            textoVisor.text = entradaAtual;
    }

    private void TocarSom(AudioClip clip)
    {
        if (clip == null) return;

        if (ControladorSalaSprite.instancia != null && ControladorSalaSprite.instancia.audioSource != null)
        {
            ControladorSalaSprite.instancia.audioSource.PlayOneShot(clip);
        }
    }
}