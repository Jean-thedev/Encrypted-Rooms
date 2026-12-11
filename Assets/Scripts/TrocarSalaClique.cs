using UnityEngine;
using UnityEngine.InputSystem;

public class TrocarSalaClique : MonoBehaviour
{
    public enum TipoDeAcao
    {
        TrocaNormal,
        MoverCaixaSala1,
        IrParaSala1,
        EscadaSala1,
        ArrastarTapeteSala3,
        IrParaSala3,
        AbrirBauSala3,
        AbrirEnigmaFinal,
        ColetarLanterna,
        LugarLanterna0,
        LugarLanterna1
    }

    [Header("O que este clique faz?")]
    public TipoDeAcao acao = TipoDeAcao.TrocaNormal;

    [Header("Configuração (use conforme a ação)")]
    public Sprite spriteProximaSala;
    public GameObject ativarNaProximaSala;
    public GameObject desativarAoTrocar;

    [Header("Destino Direto Após Cadeado Resolvido (EscadaSala1)")]
    public Sprite spriteSala2Direta;
    public GameObject ativarSala2Direta;

    [Header("Destino Direto Após Baú Resolvido (AbrirBauSala3)")]
    public Sprite spriteBauAbertoDireto;
    public GameObject ativarBauAbertoDireto;

    [Header("Destino Direto Após Enigma Final Resolvido (AbrirEnigmaFinal)")]
    public Sprite spriteEnigmaFinalResolvidoDireto;
    public GameObject ativarEnigmaFinalResolvidoDireto;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Vector2 posTela = Mouse.current.position.ReadValue();
        float distanciaZ = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 posMundo3D = mainCamera.ScreenToWorldPoint(new Vector3(posTela.x, posTela.y, distanciaZ));
        Vector2 posMundo = new Vector2(posMundo3D.x, posMundo3D.y);

        RaycastHit2D[] hits = Physics2D.RaycastAll(posMundo, Vector2.zero);
        if (hits == null || hits.Length == 0)
            return;

        TrocarSalaClique gatilhoEscolhido = null;
        int melhorPrioridade = int.MinValue;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider == null)
                continue;

            TrocarSalaClique gatilho = hits[i].collider.GetComponent<TrocarSalaClique>();
            if (gatilho == null || !gatilho.isActiveAndEnabled)
                continue;

            int prioridade = CalcularPrioridadeVisual(gatilho);
            if (prioridade > melhorPrioridade)
            {
                melhorPrioridade = prioridade;
                gatilhoEscolhido = gatilho;
            }
        }

        if (gatilhoEscolhido == this)
        {
            ExecutarAcao();
        }
    }

    private int CalcularPrioridadeVisual(TrocarSalaClique gatilho)
    {
        int prioridade = 0;

        SpriteRenderer sr = gatilho.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            prioridade += SortingLayer.GetLayerValueFromID(sr.sortingLayerID) * 10000;
            prioridade += sr.sortingOrder * 100;
        }

        // Menor Z na cena 2D fica mais perto da câmera (na frente)
        prioridade -= Mathf.RoundToInt(gatilho.transform.position.z * 10f);

        return prioridade;
    }

    void ExecutarAcao()
    {
        if (ControladorSalaSprite.instancia == null)
            return;

        switch (acao)
        {
            case TipoDeAcao.TrocaNormal:
                ControladorSalaSprite.instancia.MudarParaSala(
                    spriteProximaSala,
                    ativarNaProximaSala,
                    desativarAoTrocar
                );
                break;

            case TipoDeAcao.MoverCaixaSala1:
                ControladorSalaSprite.instancia.MoverCaixaSala1();
                break;

            case TipoDeAcao.IrParaSala1:
                ControladorSalaSprite.instancia.EntrarNaSala1(desativarAoTrocar);
                break;

            case TipoDeAcao.EscadaSala1:
                if (ControladorSalaSprite.instancia.cadeadoSala1Resolvido)
                {
                    ControladorSalaSprite.instancia.IrParaSala2AoResolverCadeado(
                        spriteSala2Direta,
                        ativarSala2Direta,
                        desativarAoTrocar,
                        ativarNaProximaSala,
                        false
                    );
                }
                else
                {
                    ControladorSalaSprite.instancia.MudarParaSala(
                        spriteProximaSala,
                        ativarNaProximaSala,
                        desativarAoTrocar
                    );
                }
                break;

            case TipoDeAcao.ArrastarTapeteSala3:
                ControladorSalaSprite.instancia.ArrastarTapeteSala3();
                break;

            case TipoDeAcao.IrParaSala3:
                ControladorSalaSprite.instancia.EntrarNaSala3(desativarAoTrocar);
                break;

            case TipoDeAcao.AbrirBauSala3:
                if (ControladorSalaSprite.instancia.bauResolvido)
                {
                    Sprite spriteAlvo = spriteBauAbertoDireto != null ? spriteBauAbertoDireto : spriteProximaSala;
                    GameObject grupoAlvo = ativarBauAbertoDireto != null ? ativarBauAbertoDireto : ativarNaProximaSala;

                    ControladorSalaSprite.instancia.MudarParaSala(
                        spriteAlvo,
                        grupoAlvo,
                        desativarAoTrocar
                    );
                }
                else
                {
                    ControladorSalaSprite.instancia.MudarParaSala(
                        spriteProximaSala,
                        ativarNaProximaSala,
                        desativarAoTrocar
                    );
                }
                break;

            case TipoDeAcao.AbrirEnigmaFinal:
                if (ControladorSalaSprite.instancia.enigmaFinalResolvido)
                {
                    Sprite spriteAlvo = spriteEnigmaFinalResolvidoDireto != null ? spriteEnigmaFinalResolvidoDireto : spriteProximaSala;
                    GameObject grupoAlvo = ativarEnigmaFinalResolvidoDireto != null ? ativarEnigmaFinalResolvidoDireto : ativarNaProximaSala;

                    ControladorSalaSprite.instancia.MudarParaSala(
                        spriteAlvo,
                        grupoAlvo,
                        desativarAoTrocar
                    );
                }
                else
                {
                    ControladorSalaSprite.instancia.MudarParaSala(
                        spriteProximaSala,
                        ativarNaProximaSala,
                        desativarAoTrocar
                    );
                }
                break;

            case TipoDeAcao.ColetarLanterna:
                ControladorSalaSprite.instancia.ColetarLanterna();
                break;

            case TipoDeAcao.LugarLanterna0:
                ControladorSalaSprite.instancia.EntrarLugarLanterna(0, desativarAoTrocar);
                break;

            case TipoDeAcao.LugarLanterna1:
                ControladorSalaSprite.instancia.EntrarLugarLanterna(1, desativarAoTrocar);
                break;
        }
    }
}