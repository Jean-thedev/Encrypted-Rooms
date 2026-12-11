using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class EnigmaBauDigitado : MonoBehaviour
{
    public enum TipoEnigma
    {
        BauSala3,
        EnigmaFinal
    }

    [Header("Qual enigma é este?")]
    public TipoEnigma tipoEnigma = TipoEnigma.BauSala3;

    [Header("Configuração da Resposta")]
    [Tooltip("Palavra ou código secreto")]
    public string respostaCorreta = "BOX";

    [Tooltip("Se marcado, valida automaticamente ao atingir o tamanho da respostaCorreta")]
    public bool validarAoCompletarTamanho = true;

    [Tooltip("Se marcado, também permite confirmar apertando Enter / Return")]
    public bool permitirConfirmarComEnter = true;

    [Tooltip("Ignora maiúsculas e minúsculas")]
    public bool ignorarMaiusculasMinusculas = true;

    [Header("Clique no Collider2D (Opcional)")]
    [Tooltip("Se marcado, exige clicar no Collider2D deste objeto para começar a digitar")]
    public bool exigirCliqueParaDigitar = true;

    [Tooltip("Se marcado, chama AtivarDigitacao() automaticamente ao clicar com o mouse no Collider2D")]
    public bool ativarAoClicarComMouse = true;

    [Header("Entrada e Exibição (Opcional)")]
    [Tooltip("Opcional: se preencher, lê/escreve neste TMP_InputField")]
    public TMP_InputField inputFieldTMP;

    [Tooltip("Opcional: se preencher, lê/escreve neste InputField legado")]
    public InputField inputFieldLegado;

    [Tooltip("Opcional: texto que mostra o que o jogador está digitando na tela")]
    public TMP_Text textoDigitadoTMP;

    [Tooltip("Opcional: texto legado que mostra o que o jogador está digitando na tela")]
    public Text textoDigitadoLegado;

    [Tooltip("Opcional: texto de feedback (ex: 'Código incorreto' ou 'Baú destrancado!')")]
    public TMP_Text textoFeedbackTMP;

    [Header("Troca de Vista ao Resolver (Opcional)")]
    [Tooltip("Sprite após resolver (ex: Sala-3-Baú-aberto ou vista final aberta)")]
    public Sprite spriteBauAberto;

    [Tooltip("Grupo/objeto que deve ativar ao resolver (ex: Sala-3-Baú-Aberto ou Grupo_Enigma_Final_Resolvido)")]
    public GameObject grupoBauAberto;

    [Tooltip("Grupo/objeto que deve desativar ao resolver (ex: Sala-3-Baú ou Grupo_Enigma_Final)")]
    public GameObject grupoBauFechado;

    [Tooltip("Som opcional para a transição ao resolver")]
    public AudioClip somAbrirBau;

    [Range(0f, 1f)]
    public float volumeAbrirBau = 1f;

    [Header("Feedback e Tempo")]
    public float delayLimparErro = 0.6f;
    public AudioSource audioSource;
    public AudioClip somTecla;

    [Range(0f, 1f)]
    public float volumeTecla = 1f;

    public AudioClip somAcerto;

    [Range(0f, 1f)]
    public float volumeAcerto = 1f;

    public AudioClip somErro;

    [Range(0f, 1f)]
    public float volumeErro = 1f;

    [Header("Eventos")]
    public UnityEvent aoAtivarDigitacao;
    public UnityEvent aoResolverBau;
    public UnityEvent aoErrarTentativa;

    private string entradaAtual = "";
    private bool resolvido = false;
    private bool bloqueadoTemporariamente = false;
    private bool digitacaoAtiva = false;

    void OnEnable()
    {
        resolvido = false;
        bloqueadoTemporariamente = false;
        digitacaoAtiva = !exigirCliqueParaDigitar;
        LimparEntrada(false);

        if (inputFieldTMP != null)
        {
            inputFieldTMP.characterLimit = Mathf.Max(1, respostaCorreta.Length);
            inputFieldTMP.onValueChanged.RemoveListener(OnInputTMPChanged);
            inputFieldTMP.onValueChanged.AddListener(OnInputTMPChanged);

            if (digitacaoAtiva)
                RefocarInputField();
        }

        if (inputFieldLegado != null)
        {
            inputFieldLegado.characterLimit = Mathf.Max(1, respostaCorreta.Length);
            inputFieldLegado.onValueChanged.RemoveListener(OnInputLegadoChanged);
            inputFieldLegado.onValueChanged.AddListener(OnInputLegadoChanged);

            if (digitacaoAtiva)
                RefocarInputField();
        }
    }

    void OnDisable()
    {
        digitacaoAtiva = false;
        bloqueadoTemporariamente = false;

        if (inputFieldTMP != null)
            inputFieldTMP.onValueChanged.RemoveListener(OnInputTMPChanged);

        if (inputFieldLegado != null)
            inputFieldLegado.onValueChanged.RemoveListener(OnInputLegadoChanged);
    }

    void OnMouseDown()
    {
        if (ativarAoClicarComMouse && !resolvido)
        {
            AtivarDigitacao();
        }
    }

    public void AtivarDigitacao()
    {
        if (resolvido) return;
        digitacaoAtiva = true;
        RefocarInputField();
        aoAtivarDigitacao?.Invoke();
    }

    public void DesativarDigitacao()
    {
        digitacaoAtiva = false;
    }

    void Update()
    {
        if (resolvido || bloqueadoTemporariamente || !digitacaoAtiva) return;

        if (inputFieldTMP != null || inputFieldLegado != null)
        {
            if (permitirConfirmarComEnter && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            {
                ValidarResposta();
            }
            return;
        }

        foreach (char c in Input.inputString)
        {
            if (c == '\b')
            {
                ApagarUltimoCaractere();
            }
            else if (c == '\n' || c == '\r')
            {
                if (permitirConfirmarComEnter)
                    ValidarResposta();
            }
            else if (char.IsLetterOrDigit(c))
            {
                AdicionarCaractere(c);
            }
        }
    }

    private void OnInputTMPChanged(string novoTexto)
    {
        if (resolvido || bloqueadoTemporariamente || !digitacaoAtiva) return;
        entradaAtual = novoTexto ?? "";
        AtualizarVisual();
        ChecarValidacaoAutomatica();
    }

    private void OnInputLegadoChanged(string novoTexto)
    {
        if (resolvido || bloqueadoTemporariamente || !digitacaoAtiva) return;
        entradaAtual = novoTexto ?? "";
        AtualizarVisual();
        ChecarValidacaoAutomatica();
    }

    public void AdicionarCaractere(char c)
    {
        if (resolvido || bloqueadoTemporariamente || !digitacaoAtiva) return;

        int limite = string.IsNullOrEmpty(respostaCorreta) ? 12 : respostaCorreta.Length;
        if (entradaAtual.Length >= limite) return;

        char caractereFinal = ignorarMaiusculasMinusculas ? char.ToUpperInvariant(c) : c;
        entradaAtual += caractereFinal;

        TocarSom(somTecla, volumeTecla);
        SincronizarInputFields();
        AtualizarVisual();
        ChecarValidacaoAutomatica();
    }

    public void ApagarUltimoCaractere()
    {
        if (resolvido || bloqueadoTemporariamente || !digitacaoAtiva || entradaAtual.Length == 0) return;

        entradaAtual = entradaAtual.Substring(0, entradaAtual.Length - 1);
        TocarSom(somTecla, volumeTecla);
        SincronizarInputFields();
        AtualizarVisual();
    }

    public void LimparEntrada(bool tocarSom = false)
    {
        entradaAtual = "";
        if (tocarSom) TocarSom(somTecla, volumeTecla);
        SincronizarInputFields();
        AtualizarVisual();
    }

    private void ChecarValidacaoAutomatica()
    {
        if (!validarAoCompletarTamanho) return;
        if (string.IsNullOrEmpty(respostaCorreta)) return;

        if (entradaAtual.Length >= respostaCorreta.Length)
        {
            ValidarResposta();
        }
    }

    public void ValidarResposta()
    {
        if (resolvido || bloqueadoTemporariamente) return;

        string tentativa = entradaAtual.Trim();
        string esperada = respostaCorreta.Trim();

        bool acertou = ignorarMaiusculasMinusculas
            ? string.Equals(tentativa, esperada, System.StringComparison.OrdinalIgnoreCase)
            : string.Equals(tentativa, esperada, System.StringComparison.Ordinal);

        if (acertou)
        {
            resolvido = true;
            digitacaoAtiva = false;
            TocarSom(somAcerto, volumeAcerto);
            SetFeedback("Correto!");

            if (ControladorSalaSprite.instancia != null)
            {
                if (tipoEnigma == TipoEnigma.EnigmaFinal)
                {
                    ControladorSalaSprite.instancia.MarcarEnigmaFinalResolvido();
                    ControladorSalaSprite.instancia.FinalizarJogoPortaFinal(
                        spriteBauAberto,
                        grupoBauAberto
                    );
                }
                else
                {
                    ControladorSalaSprite.instancia.MarcarBauResolvido();

                    if (spriteBauAberto != null || grupoBauAberto != null)
                    {
                        ControladorSalaSprite.instancia.MudarParaSala(
                            spriteBauAberto,
                            grupoBauAberto,
                            grupoBauFechado,
                            somAbrirBau
                        );
                    }
                }
            }

            aoResolverBau?.Invoke();
        }
        else
        {
            TocarSom(somErro, volumeErro);
            SetFeedback("Incorreto");
            aoErrarTentativa?.Invoke();

            if (gameObject.activeInHierarchy)
                StartCoroutine(RotinaErro());
        }
    }

    private IEnumerator RotinaErro()
    {
        bloqueadoTemporariamente = true;
        yield return new WaitForSeconds(delayLimparErro);
        entradaAtual = "";
        SincronizarInputFields();
        AtualizarVisual();
        SetFeedback("");
        bloqueadoTemporariamente = false;

        if (digitacaoAtiva)
            RefocarInputField();
    }

    private void SincronizarInputFields()
    {
        if (inputFieldTMP != null && inputFieldTMP.text != entradaAtual)
            inputFieldTMP.SetTextWithoutNotify(entradaAtual);

        if (inputFieldLegado != null && inputFieldLegado.text != entradaAtual)
            inputFieldLegado.SetTextWithoutNotify(entradaAtual);
    }

    private void RefocarInputField()
    {
        if (inputFieldTMP != null)
        {
            inputFieldTMP.Select();
            inputFieldTMP.ActivateInputField();
        }
        else if (inputFieldLegado != null)
        {
            inputFieldLegado.Select();
            inputFieldLegado.ActivateInputField();
        }
    }

    private void AtualizarVisual()
    {
        if (textoDigitadoTMP != null)
            textoDigitadoTMP.text = entradaAtual;

        if (textoDigitadoLegado != null)
            textoDigitadoLegado.text = entradaAtual;
    }

    private void SetFeedback(string msg)
    {
        if (textoFeedbackTMP != null)
            textoFeedbackTMP.text = msg;
    }

    private void TocarSom(AudioClip clip, float volume = 1f)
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