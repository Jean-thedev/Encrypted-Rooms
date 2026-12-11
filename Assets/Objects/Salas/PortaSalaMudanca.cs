using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PortaEntreSalas2D : MonoBehaviour
{
    [Tooltip("Nome exato da cena de destino (deve estar no Build Settings)")]
    public string nomeCenaDestino = "Sala2";

    [Tooltip("Posição onde o jogador aparece na nova sala")]
    public Vector2 posicaoNaNovaSala = new Vector2(-3f, 0f);

    public Transform jogador;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 posTela = Mouse.current.position.ReadValue();
        Vector2 posMundo = mainCamera.ScreenToWorldPoint(posTela);

        RaycastHit2D hit = Physics2D.Raycast(posMundo, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            if (jogador != null)
            {
                jogador.position = posicaoNaNovaSala;
            }

            SceneManager.LoadScene(nomeCenaDestino);
        }
    }
}