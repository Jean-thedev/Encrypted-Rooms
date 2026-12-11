using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ControladorSalaSprite : MonoBehaviour
{
    public static ControladorSalaSprite instancia;

    [System.Serializable]
    public struct ConfigLugarLanterna
    {
        public string nomeDoLugar;
        public Sprite spriteSemLanterna;
        public Sprite spriteComLanterna;
        public GameObject grupoSemLanterna;
        public GameObject grupoComLanterna;
    }

    [Header("Sala 1 - Referência Principal")]
    public GameObject grupoSala1Raiz;
    public GameObject sala1;
    public GameObject grupoQuadroDicasSala1;
    public GameObject[] objetosParaReativarNaSala1;
    public GameObject[] objetosParaDesativarForaDaVistaAtual;

    [Header("Cenário Principal")]
    public SpriteRenderer fundoSala;

    [Header("Transição (Tela Preta e Som)")]
    public Image telaPreta;
    public AudioSource audioSource;
    public float duracaoFade = 0.25f;
    public float tempoNaTelaPreta = 0.2f;
    public AudioClip somTrocaPadrao;
    public AudioClip somPassos;

    [Header("Sons de Senha / Digitação")]
    public AudioClip somDigitarSenha;
    [Range(0f, 1f)]
    public float volumeSomDigitarSenha = 1f;

    [Header("Sons de Fundo (Ambiente em Loop)")]
    [Tooltip("AudioSource dedicado ao som de fundo/ambiente (recomendado deixar Loop marcado)")]
    public AudioSource audioSourceAmbiente;
    [Tooltip("Som de fundo exclusivo da Sala 1")]
    public AudioClip somFundoSala1;
    [Tooltip("Som de fundo compartilhado pela Sala 2, Sala 3 e demais salas")]
    public AudioClip somFundoOutrasSalas;
    [Range(0f, 1f)]
    public float volumeAmbiente = 0.4f;
    public bool pararAmbienteAoFinalizar = true;

    [Header("Sala 1 - Variação da Caixa")]
    public Sprite spriteSala1Normal;
    public Sprite spriteSala1CaixaMovida;
    public GameObject grupoSala1Normal;
    public GameObject grupoSala1CaixaMovida;
    public AudioClip somMoverCaixa;
    public bool caixaMovida { get; private set; }

    [Header("Sala 1 - Variação da Porta Aberta (Cadeado Resolvido)")]
    public Sprite spriteSala1PortaAberta;
    public Sprite spriteSala1CaixaMovidaPortaAberta;
    public GameObject grupoSala1PortaAberta;
    public GameObject[] objetosDesativadosAposAbrirPortaSala1;
    public bool cadeadoSala1Resolvido { get; private set; }

    [Header("Sala 1 -> Escada / Sala 2")]
    public Sprite spriteVistaPortaCadeado;
    public GameObject grupoVistaPortaCadeado;
    public Sprite spriteSala2Inicial;
    public GameObject grupoSala2Inicial;
    public GameObject[] objetosExtrasSala2ParaDesativarAoSair;

    [Header("Sala 3 - Variação do Tapete")]
    public GameObject sala3;
    public GameObject gatilhoTapeteArrastado;
    public Sprite spriteSala3Normal;
    public Sprite spriteSala3TapeteArrastado;
    public GameObject grupoSala3Normal;
    public GameObject grupoSala3TapeteArrastado;
    public GameObject[] objetosExtrasSala3ParaDesativarAoSair;
    public AudioClip somArrastarTapete;
    [Range(0f, 1f)]
    public float volumeSomTapete = 1f;
    public bool tapeteArrastado { get; private set; }

    [Header("Cofre, Baú e Lanterna (Sala 3)")]
    public GameObject grupoSala3Cofre;
    public GameObject grupoSala3Bau;
    public GameObject grupoSala3BauAberto;
    public Sprite spriteCofreAbertoComLanterna;
    public GameObject grupoCofreAbertoComLanterna;
    public Sprite spriteCofreAbertoSemLanterna;
    public GameObject grupoCofreAbertoSemLanterna;
    public GameObject gatilhoCofreFechadoParaDesativar;
    public GameObject gatilhoAbrirEnigmaCofre;
    public ConfigLugarLanterna[] lugaresComLanterna = new ConfigLugarLanterna[2];
    public bool cofreAberto { get; private set; }
    public bool temLanterna { get; private set; }
    public bool bauResolvido { get; private set; }

    [Header("Enigma Final")]
    public GameObject grupoEnigmaFinal;
    public GameObject grupoEnigmaFinalResolvido;
    public Sprite spriteFimDeJogo;
    public GameObject grupoFimDeJogo;
    public AudioClip somFundoFimDeJogo;
    [Range(0f, 1f)]
    public float volumeSomFimDeJogo = 0.7f;
    public bool loopMusicaFimDeJogo = true;
    public float tempoAntesDeFecharJogo = 3f;
    public bool enigmaFinalResolvido { get; private set; }

    private bool estaTransicionando;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        caixaMovida = false;
        cadeadoSala1Resolvido = false;
        tapeteArrastado = false;
        cofreAberto = false;
        temLanterna = false;
        bauResolvido = false;
        enigmaFinalResolvido = false;

        if (telaPreta != null)
        {
            SetAlphaTelaPreta(0f);
            telaPreta.gameObject.SetActive(false);
        }

        if (grupoCofreAbertoComLanterna != null)
            grupoCofreAbertoComLanterna.SetActive(false);

        if (grupoCofreAbertoSemLanterna != null)
            grupoCofreAbertoSemLanterna.SetActive(false);

        if (grupoEnigmaFinal != null)
            grupoEnigmaFinal.SetActive(false);

        if (grupoEnigmaFinalResolvido != null)
            grupoEnigmaFinalResolvido.SetActive(false);

        if (grupoFimDeJogo != null)
            grupoFimDeJogo.SetActive(false);

        ConfigurarAudioAmbiente();
        AplicarEstadoSala1();
        AtualizarSomDeFundoParaSala(true);
    }

    private void ConfigurarAudioAmbiente()
    {
        if (audioSourceAmbiente == null) return;
        audioSourceAmbiente.loop = true;
        audioSourceAmbiente.playOnAwake = false;
        audioSourceAmbiente.volume = volumeAmbiente;
    }

    public void AtualizarSomDeFundoParaSala(bool naSala1)
    {
        if (audioSourceAmbiente == null) return;

        audioSourceAmbiente.volume = volumeAmbiente;
        audioSourceAmbiente.loop = true;

        AudioClip clipAlvo = naSala1 ? somFundoSala1 : somFundoOutrasSalas;

        if (clipAlvo == null)
        {
            if (audioSourceAmbiente.isPlaying)
                audioSourceAmbiente.Stop();
            audioSourceAmbiente.clip = null;
            return;
        }

        if (audioSourceAmbiente.clip == clipAlvo && audioSourceAmbiente.isPlaying)
            return;

        audioSourceAmbiente.clip = clipAlvo;
        audioSourceAmbiente.Play();
    }

    private void TocarEfeitoSonoro(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        float volFinal = Mathf.Clamp01(volume);

        if (audioSource != null && audioSource.enabled && audioSource.gameObject.activeInHierarchy)
        {
            audioSource.PlayOneShot(clip, volFinal);
        }
        else
        {
            Vector3 pos = fundoSala != null ? fundoSala.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(clip, pos, volFinal);
        }
    }

    public void TocarSomDigitarSenha()
    {
        TocarEfeitoSonoro(somDigitarSenha, volumeSomDigitarSenha);
    }

    private bool EhObjetoDaSala1(GameObject obj)
    {
        if (obj == null) return false;

        if (obj == grupoSala1Raiz ||
            obj == sala1 ||
            obj == grupoQuadroDicasSala1 ||
            obj == grupoSala1Normal ||
            obj == grupoSala1CaixaMovida ||
            obj == grupoSala1PortaAberta ||
            obj == grupoVistaPortaCadeado)
        {
            return true;
        }

        if (grupoSala1Raiz != null && obj.transform.IsChildOf(grupoSala1Raiz.transform))
            return true;

        if (sala1 != null)
        {
            if (obj.transform.IsChildOf(sala1.transform))
                return true;

            if (sala1.transform.parent != null && obj.transform.IsChildOf(sala1.transform.parent))
                return true;
        }

        if (obj.name.StartsWith("Sala-1") || obj.name.StartsWith("Grupo-Sala-1"))
            return true;

        return false;
    }

    public void MarcarBauResolvido()
    {
        bauResolvido = true;
    }

    public void MarcarEnigmaFinalResolvido()
    {
        enigmaFinalResolvido = true;
    }

    public void FinalizarJogoPortaFinal(Sprite spriteOverride = null, GameObject grupoOverride = null, float tempoEsperaOverride = -1f)
    {
        StartCoroutine(RotinaFinalizarJogo(spriteOverride, grupoOverride, tempoEsperaOverride));
    }

    private IEnumerator RotinaFinalizarJogo(Sprite spriteOverride, GameObject grupoOverride, float tempoEsperaOverride)
    {
        estaTransicionando = true;
        MarcarEnigmaFinalResolvido();

        if (somFundoFimDeJogo != null)
        {
            if (audioSourceAmbiente != null)
            {
                audioSourceAmbiente.Stop();
                audioSourceAmbiente.clip = somFundoFimDeJogo;
                audioSourceAmbiente.volume = Mathf.Clamp01(volumeSomFimDeJogo);
                audioSourceAmbiente.loop = loopMusicaFimDeJogo;
                audioSourceAmbiente.Play();
            }
            else
            {
                Vector3 pos = fundoSala != null ? fundoSala.transform.position : transform.position;
                AudioSource.PlayClipAtPoint(somFundoFimDeJogo, pos, Mathf.Clamp01(volumeSomFimDeJogo));
            }
        }
        else if (pararAmbienteAoFinalizar && audioSourceAmbiente != null && audioSourceAmbiente.isPlaying)
        {
            audioSourceAmbiente.Stop();
        }

        Sprite spriteAlvo = spriteOverride != null ? spriteOverride : spriteFimDeJogo;
        GameObject grupoAlvo = grupoOverride != null ? grupoOverride : grupoFimDeJogo;
        float espera = tempoEsperaOverride >= 0f ? tempoEsperaOverride : tempoAntesDeFecharJogo;

        if (grupoAlvo != null)
        {
            DesativarLista(objetosParaDesativarForaDaVistaAtual, grupoAlvo);
            DesativarGruposDeOutrasSalas(false, grupoAlvo);
            grupoAlvo.SetActive(true);
        }

        if (fundoSala != null && spriteAlvo != null)
            fundoSala.sprite = spriteAlvo;

        if (espera > 0f)
            yield return new WaitForSeconds(espera);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private Sprite ObterSpriteAtualSala1()
    {
        if (cadeadoSala1Resolvido)
        {
            if (caixaMovida && spriteSala1CaixaMovidaPortaAberta != null)
                return spriteSala1CaixaMovidaPortaAberta;

            if (spriteSala1PortaAberta != null)
                return spriteSala1PortaAberta;
        }

        return caixaMovida ? spriteSala1CaixaMovida : spriteSala1Normal;
    }

    private void AplicarBloqueiosPortaAbertaSala1()
    {
        if (!cadeadoSala1Resolvido)
            return;

        if (grupoSala1PortaAberta != null)
            grupoSala1PortaAberta.SetActive(true);

        if (objetosDesativadosAposAbrirPortaSala1 != null)
        {
            for (int i = 0; i < objetosDesativadosAposAbrirPortaSala1.Length; i++)
            {
                if (objetosDesativadosAposAbrirPortaSala1[i] != null)
                    objetosDesativadosAposAbrirPortaSala1[i].SetActive(false);
            }
        }
    }

    public void AplicarEstadoSala1()
    {
        Sprite spriteEscolhido = ObterSpriteAtualSala1();

        if (fundoSala != null && spriteEscolhido != null)
            fundoSala.sprite = spriteEscolhido;

        if (grupoSala1Normal != null)
            grupoSala1Normal.SetActive(!caixaMovida);

        if (grupoSala1CaixaMovida != null)
            grupoSala1CaixaMovida.SetActive(caixaMovida);

        AplicarBloqueiosPortaAbertaSala1();
    }

    public void AplicarEstadoCofreSala3(bool atualizarSpriteFundo = false)
    {
        if (!cofreAberto) return;

        if (gatilhoCofreFechadoParaDesativar != null)
            gatilhoCofreFechadoParaDesativar.SetActive(false);

        if (gatilhoAbrirEnigmaCofre != null)
            gatilhoAbrirEnigmaCofre.SetActive(false);

        Sprite spriteAlvo = temLanterna ? spriteCofreAbertoSemLanterna : spriteCofreAbertoComLanterna;
        GameObject ativarAlvo = temLanterna ? grupoCofreAbertoSemLanterna : grupoCofreAbertoComLanterna;
        GameObject desativarOposto = temLanterna ? grupoCofreAbertoComLanterna : grupoCofreAbertoSemLanterna;

        if (desativarOposto != null)
            desativarOposto.SetActive(false);

        if (ativarAlvo != null)
            ativarAlvo.SetActive(true);

        if (atualizarSpriteFundo && fundoSala != null && spriteAlvo != null)
            fundoSala.sprite = spriteAlvo;
    }

    public void ColetarLanterna()
    {
        temLanterna = true;

        if (gatilhoAbrirEnigmaCofre != null)
            gatilhoAbrirEnigmaCofre.SetActive(false);

        if (estaTransicionando)
        {
            if (fundoSala != null && spriteCofreAbertoSemLanterna != null)
                fundoSala.sprite = spriteCofreAbertoSemLanterna;

            if (grupoCofreAbertoComLanterna != null)
                grupoCofreAbertoComLanterna.SetActive(false);

            if (grupoCofreAbertoSemLanterna != null)
                grupoCofreAbertoSemLanterna.SetActive(true);

            return;
        }

        StartCoroutine(RotinaTransicao(
            spriteCofreAbertoSemLanterna,
            grupoCofreAbertoSemLanterna,
            grupoCofreAbertoComLanterna,
            null,
            somTrocaPadrao,
            false,
            false,
            false
        ));
    }

    public Sprite ObterSpriteLugarLanterna(int indice)
    {
        if (lugaresComLanterna == null || indice < 0 || indice >= lugaresComLanterna.Length)
            return null;

        ConfigLugarLanterna lugar = lugaresComLanterna[indice];
        if (temLanterna && lugar.spriteComLanterna != null)
            return lugar.spriteComLanterna;

        return lugar.spriteSemLanterna;
    }

    public void AplicarEstadoLanternaNosLugares()
    {
        if (lugaresComLanterna == null) return;

        for (int i = 0; i < lugaresComLanterna.Length; i++)
        {
            ConfigLugarLanterna lugar = lugaresComLanterna[i];

            if (lugar.grupoComLanterna != null)
                lugar.grupoComLanterna.SetActive(temLanterna);

            if (lugar.grupoSemLanterna != null)
                lugar.grupoSemLanterna.SetActive(!temLanterna);
        }
    }

    public void EntrarLugarLanterna(int indice, GameObject desativarGrupoAnterior)
    {
        if (estaTransicionando) return;

        Sprite spriteAlvo = ObterSpriteLugarLanterna(indice);
        GameObject ativarAlvo = null;

        if (lugaresComLanterna != null && indice >= 0 && indice < lugaresComLanterna.Length)
        {
            ConfigLugarLanterna lugar = lugaresComLanterna[indice];
            ativarAlvo = temLanterna ? lugar.grupoComLanterna : lugar.grupoSemLanterna;

            if (lugar.grupoComLanterna != null && lugar.grupoComLanterna != ativarAlvo)
                lugar.grupoComLanterna.SetActive(false);

            if (lugar.grupoSemLanterna != null && lugar.grupoSemLanterna != ativarAlvo)
                lugar.grupoSemLanterna.SetActive(false);
        }

        StartCoroutine(RotinaTransicao(
            spriteAlvo,
            ativarAlvo,
            desativarGrupoAnterior,
            null,
            somTrocaPadrao,
            false,
            false,
            true
        ));
    }

    public void AbrirCofreRevelandoLanterna(GameObject desativarGrupoAnterior = null)
    {
        cofreAberto = true;

        if (gatilhoCofreFechadoParaDesativar != null)
            gatilhoCofreFechadoParaDesativar.SetActive(false);

        if (gatilhoAbrirEnigmaCofre != null)
            gatilhoAbrirEnigmaCofre.SetActive(false);

        Sprite spriteAlvo = temLanterna ? spriteCofreAbertoSemLanterna : spriteCofreAbertoComLanterna;
        GameObject ativarAlvo = temLanterna ? grupoCofreAbertoSemLanterna : grupoCofreAbertoComLanterna;
        GameObject desativarOposto = temLanterna ? grupoCofreAbertoComLanterna : grupoCofreAbertoSemLanterna;

        if (desativarOposto != null)
            desativarOposto.SetActive(false);

        if (estaTransicionando)
        {
            if (fundoSala != null && spriteAlvo != null)
                fundoSala.sprite = spriteAlvo;

            if (ativarAlvo != null)
                ativarAlvo.SetActive(true);

            return;
        }

        StartCoroutine(RotinaTransicao(
            spriteAlvo,
            ativarAlvo,
            desativarGrupoAnterior,
            desativarOposto,
            somTrocaPadrao,
            false,
            false,
            false
        ));
    }

    private bool PertenceALugaresLanterna(GameObject alvo)
    {
        if (alvo == null || lugaresComLanterna == null) return false;

        for (int i = 0; i < lugaresComLanterna.Length; i++)
        {
            if (lugaresComLanterna[i].grupoComLanterna == alvo || lugaresComLanterna[i].grupoSemLanterna == alvo)
                return true;
        }

        return false;
    }

    private void DesativarLista(GameObject[] lista, GameObject preservar)
    {
        if (lista == null) return;

        for (int i = 0; i < lista.Length; i++)
        {
            GameObject obj = lista[i];
            if (obj != null && obj != preservar)
                obj.SetActive(false);
        }
    }

    private void DesativarSubvistasSala3(GameObject ativarGrupo)
    {
        if (grupoSala3Cofre != null && grupoSala3Cofre != ativarGrupo)
            grupoSala3Cofre.SetActive(false);

        if (grupoSala3Bau != null && grupoSala3Bau != ativarGrupo)
            grupoSala3Bau.SetActive(false);

        if (grupoSala3BauAberto != null && grupoSala3BauAberto != ativarGrupo)
            grupoSala3BauAberto.SetActive(false);

        if (grupoCofreAbertoComLanterna != null && grupoCofreAbertoComLanterna != ativarGrupo)
            grupoCofreAbertoComLanterna.SetActive(false);

        if (grupoCofreAbertoSemLanterna != null && grupoCofreAbertoSemLanterna != ativarGrupo)
            grupoCofreAbertoSemLanterna.SetActive(false);
    }

    private void DesativarGruposDeOutrasSalas(bool entrandoNaVistaPrincipalSala1, GameObject ativarGrupo)
    {
        if (!entrandoNaVistaPrincipalSala1)
        {
            if (grupoSala1Normal != null && grupoSala1Normal != ativarGrupo)
                grupoSala1Normal.SetActive(false);

            if (grupoSala1CaixaMovida != null && grupoSala1CaixaMovida != ativarGrupo)
                grupoSala1CaixaMovida.SetActive(false);

            if (grupoSala1PortaAberta != null && grupoSala1PortaAberta != ativarGrupo)
                grupoSala1PortaAberta.SetActive(false);

            if (grupoVistaPortaCadeado != null && grupoVistaPortaCadeado != ativarGrupo)
                grupoVistaPortaCadeado.SetActive(false);

            if (grupoQuadroDicasSala1 != null && grupoQuadroDicasSala1 != ativarGrupo)
                grupoQuadroDicasSala1.SetActive(false);
        }

        bool entrandoNaSala2 =
            (ativarGrupo == grupoSala2Inicial) ||
            PertenceALugaresLanterna(ativarGrupo) ||
            (objetosExtrasSala2ParaDesativarAoSair != null && System.Array.IndexOf(objetosExtrasSala2ParaDesativarAoSair, ativarGrupo) >= 0);

        if (!entrandoNaSala2)
        {
            if (grupoSala2Inicial != null && grupoSala2Inicial != ativarGrupo)
                grupoSala2Inicial.SetActive(false);

            if (lugaresComLanterna != null)
            {
                for (int i = 0; i < lugaresComLanterna.Length; i++)
                {
                    if (lugaresComLanterna[i].grupoComLanterna != null && lugaresComLanterna[i].grupoComLanterna != ativarGrupo)
                        lugaresComLanterna[i].grupoComLanterna.SetActive(false);

                    if (lugaresComLanterna[i].grupoSemLanterna != null && lugaresComLanterna[i].grupoSemLanterna != ativarGrupo)
                        lugaresComLanterna[i].grupoSemLanterna.SetActive(false);
                }
            }

            DesativarLista(objetosExtrasSala2ParaDesativarAoSair, ativarGrupo);
        }

        bool entrandoNaSala3 =
            (ativarGrupo == sala3) ||
            (ativarGrupo == grupoSala3Normal) ||
            (ativarGrupo == grupoSala3TapeteArrastado) ||
            (ativarGrupo == grupoSala3Cofre) ||
            (ativarGrupo == grupoSala3Bau) ||
            (ativarGrupo == grupoSala3BauAberto) ||
            (ativarGrupo == grupoCofreAbertoComLanterna) ||
            (ativarGrupo == grupoCofreAbertoSemLanterna) ||
            (objetosExtrasSala3ParaDesativarAoSair != null && System.Array.IndexOf(objetosExtrasSala3ParaDesativarAoSair, ativarGrupo) >= 0);

        if (entrandoNaSala3)
        {
            if (ativarGrupo == sala3 && sala3 != null)
                sala3.SetActive(true);

            if (ativarGrupo == sala3 || ativarGrupo == grupoSala3Normal || ativarGrupo == grupoSala3TapeteArrastado)
            {
                DesativarSubvistasSala3(ativarGrupo);
            }
        }
        else
        {
            if (sala3 != null && sala3 != ativarGrupo)
                sala3.SetActive(false);

            if (grupoSala3Normal != null && grupoSala3Normal != ativarGrupo)
                grupoSala3Normal.SetActive(false);

            if (grupoSala3TapeteArrastado != null && grupoSala3TapeteArrastado != ativarGrupo)
                grupoSala3TapeteArrastado.SetActive(false);

            DesativarSubvistasSala3(ativarGrupo);
            DesativarLista(objetosExtrasSala3ParaDesativarAoSair, ativarGrupo);
        }

        if (grupoEnigmaFinal != null && grupoEnigmaFinal != ativarGrupo)
            grupoEnigmaFinal.SetActive(false);

        if (grupoEnigmaFinalResolvido != null && grupoEnigmaFinalResolvido != ativarGrupo)
            grupoEnigmaFinalResolvido.SetActive(false);

        if (grupoFimDeJogo != null && grupoFimDeJogo != ativarGrupo)
            grupoFimDeJogo.SetActive(false);
    }

    public void ClicarNaEscadaSala1()
    {
        if (estaTransicionando) return;

        if (cadeadoSala1Resolvido)
        {
            StartCoroutine(RotinaTransicao(
                spriteSala2Inicial,
                grupoSala2Inicial,
                sala1,
                grupoVistaPortaCadeado,
                somTrocaPadrao,
                false,
                false,
                true
            ));
        }
        else
        {
            StartCoroutine(RotinaTransicao(
                spriteVistaPortaCadeado,
                grupoVistaPortaCadeado,
                sala1,
                null,
                somTrocaPadrao,
                false,
                true,
                true
            ));
        }
    }

    public void IrParaSala2AoResolverCadeado(
        Sprite spriteSala2Override,
        GameObject ativarObjetoSala2Override,
        GameObject desativarObjetoAnterior,
        GameObject telaDoEnigmaParaFechar = null,
        bool marcarCadeadoResolvido = true)
    {
        if (marcarCadeadoResolvido)
        {
            cadeadoSala1Resolvido = true;
            AplicarBloqueiosPortaAbertaSala1();
        }

        Sprite spriteDestino = spriteSala2Override != null ? spriteSala2Override : spriteSala2Inicial;
        GameObject grupoDestino = ativarObjetoSala2Override != null ? ativarObjetoSala2Override : grupoSala2Inicial;

        if (estaTransicionando)
        {
            if (telaDoEnigmaParaFechar != null)
                telaDoEnigmaParaFechar.SetActive(false);

            if (desativarObjetoAnterior != null && desativarObjetoAnterior != grupoDestino)
                desativarObjetoAnterior.SetActive(false);

            DesativarLista(objetosParaDesativarForaDaVistaAtual, grupoDestino);
            DesativarGruposDeOutrasSalas(false, grupoDestino);

            if (fundoSala != null && spriteDestino != null)
                fundoSala.sprite = spriteDestino;

            if (grupoDestino != null)
                grupoDestino.SetActive(true);

            AtualizarSomDeFundoParaSala(false);
            return;
        }

        StartCoroutine(RotinaTransicao(
            spriteDestino,
            grupoDestino,
            desativarObjetoAnterior,
            telaDoEnigmaParaFechar,
            somTrocaPadrao,
            false,
            false,
            true
        ));
    }

    public void ResolverCadeadoSala1(GameObject telaDoEnigmaParaFechar = null)
    {
        cadeadoSala1Resolvido = true;

        if (estaTransicionando)
        {
            if (telaDoEnigmaParaFechar != null)
                telaDoEnigmaParaFechar.SetActive(false);

            AplicarEstadoSala1();
            AtualizarSomDeFundoParaSala(true);
            return;
        }

        Sprite spriteAlvo = ObterSpriteAtualSala1();
        GameObject ativarAlvo = caixaMovida ? grupoSala1CaixaMovida : grupoSala1Normal;
        GameObject desativarAlvo = caixaMovida ? grupoSala1Normal : grupoSala1CaixaMovida;

        StartCoroutine(RotinaTransicao(
            spriteAlvo,
            ativarAlvo,
            desativarAlvo,
            telaDoEnigmaParaFechar,
            somTrocaPadrao,
            true,
            true,
            false
        ));
    }

    public void MudarParaSala(Sprite novoSprite, GameObject ativarGrupo, GameObject desativarGrupo, AudioClip somCustomizado = null)
    {
        if (estaTransicionando) return;

        AudioClip clipParaTocar = somCustomizado != null ? somCustomizado : somTrocaPadrao;
        bool destinoEhSala1 = EhObjetoDaSala1(ativarGrupo);
        bool destinoEhVistaPrincipalSala1 = (
            ativarGrupo == sala1 ||
            ativarGrupo == grupoSala1Normal ||
            ativarGrupo == grupoSala1CaixaMovida ||
            ativarGrupo == grupoSala1PortaAberta
        );

        StartCoroutine(RotinaTransicao(
            novoSprite,
            ativarGrupo,
            desativarGrupo,
            null,
            clipParaTocar,
            destinoEhVistaPrincipalSala1,
            destinoEhSala1,
            true
        ));
    }

    // --- SALA 1 (CAIXA) ---
    public void MoverCaixaSala1()
    {
        if (estaTransicionando) return;
        caixaMovida = true;

        StartCoroutine(RotinaTransicao(
            ObterSpriteAtualSala1(),
            grupoSala1CaixaMovida,
            grupoSala1Normal,
            null,
            somMoverCaixa,
            true,
            true,
            false
        ));
    }

    public void EntrarNaSala1(GameObject desativarGrupoAnterior)
    {
        if (estaTransicionando) return;

        Sprite spriteAlvo = ObterSpriteAtualSala1();
        GameObject ativarAlvo = caixaMovida ? grupoSala1CaixaMovida : grupoSala1Normal;
        GameObject desativarAlvo = caixaMovida ? grupoSala1Normal : grupoSala1CaixaMovida;

        StartCoroutine(RotinaTransicao(
            spriteAlvo,
            ativarAlvo,
            desativarAlvo,
            desativarGrupoAnterior,
            somTrocaPadrao,
            true,
            true,
            true
        ));
    }

    // --- SALA 3 (TAPETE) ---
    public void ArrastarTapeteSala3()
    {
        if (estaTransicionando) return;
        tapeteArrastado = true;

        if (sala3 != null)
            sala3.SetActive(true);

        StartCoroutine(RotinaTransicao(
            spriteSala3TapeteArrastado,
            grupoSala3TapeteArrastado,
            grupoSala3Normal,
            gatilhoTapeteArrastado,
            somArrastarTapete,
            false,
            false,
            false
        ));
    }

    public void EntrarNaSala3(GameObject desativarGrupoAnterior)
    {
        if (estaTransicionando) return;

        Sprite spriteAlvo = tapeteArrastado ? spriteSala3TapeteArrastado : spriteSala3Normal;
        GameObject ativarAlvo = tapeteArrastado ? grupoSala3TapeteArrastado : grupoSala3Normal;
        GameObject desativarAlvo = tapeteArrastado ? grupoSala3Normal : grupoSala3TapeteArrastado;

        if (sala3 != null)
            sala3.SetActive(true);

        if (gatilhoTapeteArrastado != null)
            gatilhoTapeteArrastado.SetActive(!tapeteArrastado);

        StartCoroutine(RotinaTransicao(
            spriteAlvo,
            ativarAlvo,
            desativarAlvo,
            desativarGrupoAnterior,
            somTrocaPadrao,
            false,
            false,
            true
        ));
    }

    private IEnumerator RotinaTransicao(
        Sprite novoSprite,
        GameObject ativarGrupo,
        GameObject desativarGrupo1,
        GameObject desativarGrupo2,
        AudioClip somDaTransicao,
        bool garantirVistaPrincipalSala1Ativa,
        bool atualizarMusicaSala1,
        bool tocarPassos = true)
    {
        estaTransicionando = true;

        if (telaPreta != null)
        {
            telaPreta.gameObject.SetActive(true);
            yield return FadeTelaPreta(0f, 1f, duracaoFade);
        }

        AtualizarSomDeFundoParaSala(atualizarMusicaSala1);

        if (tocarPassos && somPassos != null)
            TocarEfeitoSonoro(somPassos);

        if (somDaTransicao != null && somDaTransicao != somPassos)
        {
            float volClip = (somDaTransicao == somArrastarTapete) ? volumeSomTapete : 1f;
            TocarEfeitoSonoro(somDaTransicao, volClip);
        }

        if (fundoSala != null)
        {
            Sprite spriteParaAplicar = novoSprite != null
                ? novoSprite
                : (garantirVistaPrincipalSala1Ativa ? ObterSpriteAtualSala1() : fundoSala.sprite);

            if (spriteParaAplicar != null)
                fundoSala.sprite = spriteParaAplicar;
        }

        if (desativarGrupo1 != null && desativarGrupo1 != ativarGrupo)
            desativarGrupo1.SetActive(false);

        if (desativarGrupo2 != null && desativarGrupo2 != ativarGrupo)
            desativarGrupo2.SetActive(false);

        if (garantirVistaPrincipalSala1Ativa)
        {
            if (sala1 != null)
                sala1.SetActive(true);

            if (objetosParaReativarNaSala1 != null)
            {
                for (int i = 0; i < objetosParaReativarNaSala1.Length; i++)
                {
                    if (objetosParaReativarNaSala1[i] != null)
                        objetosParaReativarNaSala1[i].SetActive(true);
                }
            }

            if (ativarGrupo != null)
                ativarGrupo.SetActive(true);

            DesativarGruposDeOutrasSalas(true, ativarGrupo);
            AplicarBloqueiosPortaAbertaSala1();
        }
        else
        {
            DesativarLista(objetosParaDesativarForaDaVistaAtual, ativarGrupo);
            DesativarGruposDeOutrasSalas(false, ativarGrupo);

            if (ativarGrupo != null)
                ativarGrupo.SetActive(true);

            bool destinoEhSala3 =
                (ativarGrupo == sala3) ||
                (ativarGrupo == grupoSala3Normal) ||
                (ativarGrupo == grupoSala3TapeteArrastado) ||
                (ativarGrupo == grupoSala3Cofre) ||
                (ativarGrupo == grupoSala3Bau) ||
                (ativarGrupo == grupoSala3BauAberto) ||
                (ativarGrupo == grupoCofreAbertoComLanterna) ||
                (ativarGrupo == grupoCofreAbertoSemLanterna);

            if (destinoEhSala3 && cofreAberto)
            {
                bool forcarSprite =
                    ativarGrupo == grupoSala3Cofre ||
                    ativarGrupo == grupoCofreAbertoComLanterna ||
                    ativarGrupo == grupoCofreAbertoSemLanterna;

                AplicarEstadoCofreSala3(forcarSprite);
            }
        }

        float espera = tempoNaTelaPreta;
        if (somDaTransicao != null && somDaTransicao.length > espera)
            espera = Mathf.Min(somDaTransicao.length, 1.5f);

        if (espera > 0f)
            yield return new WaitForSeconds(espera);

        if (telaPreta != null)
        {
            yield return FadeTelaPreta(1f, 0f, duracaoFade);
            telaPreta.gameObject.SetActive(false);
        }

        estaTransicionando = false;
    }

    private IEnumerator FadeTelaPreta(float inicio, float fim, float duracao)
    {
        if (telaPreta == null) yield break;

        if (duracao <= 0f)
        {
            SetAlphaTelaPreta(fim);
            yield break;
        }

        float tempo = 0f;
        SetAlphaTelaPreta(inicio);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float alpha = Mathf.Lerp(inicio, fim, tempo / duracao);
            SetAlphaTelaPreta(alpha);
            yield return null;
        }

        SetAlphaTelaPreta(fim);
    }

    private void SetAlphaTelaPreta(float alpha)
    {
        if (telaPreta == null) return;
        Color c = telaPreta.color;
        c.a = alpha;
        telaPreta.color = c;
    }
}