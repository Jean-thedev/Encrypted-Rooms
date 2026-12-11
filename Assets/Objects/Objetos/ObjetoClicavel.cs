using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoClicavel : MonoBehaviour
{
    public string nomeObjeto = "Terminal";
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
            Debug.Log("Clicaste em: " + nomeObjeto);
        }
    }
}