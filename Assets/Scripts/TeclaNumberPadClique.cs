using UnityEngine;
using UnityEngine.InputSystem;

public class TeclaNumberPadClique : MonoBehaviour
{
    public enum TipoTecla
    {
        Digito,
        Confirmar
    }

    [Header("Alvos (preencha o que estiver usando)")]
    public EnigmaNumberPad enigmaAlvo;
    public EnigmaCofreNumberPad enigmaCofreAlvo;

    public TipoTecla tipoTecla = TipoTecla.Digito;

    [Tooltip("Usado quando Tipo Tecla for Digito (ex.: 0, 1, 2... 9)")]
    public string valorDigito = "1";

    private Camera mainCamera;

    private bool EstaResolvido()
    {
        if (enigmaCofreAlvo != null)
            return enigmaCofreAlvo.resolvido;

        if (enigmaAlvo != null)
            return enigmaAlvo.resolvido;

        return true;
    }

    private void EnviarDigito(string digito)
    {
        if (enigmaCofreAlvo != null)
            enigmaCofreAlvo.ReceberDigito(digito);

        if (enigmaAlvo != null)
            enigmaAlvo.AdicionarDigito(digito);
    }

    private void EnviarConfirmar()
    {
        if (enigmaAlvo != null)
            enigmaAlvo.ConfirmarSenha();
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (EstaResolvido())
            return;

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

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider != null && hits[i].collider.gameObject == gameObject)
            {
                if (tipoTecla == TipoTecla.Digito)
                    EnviarDigito(valorDigito);
                else if (tipoTecla == TipoTecla.Confirmar)
                    EnviarConfirmar();

                break;
            }
        }
    }
}