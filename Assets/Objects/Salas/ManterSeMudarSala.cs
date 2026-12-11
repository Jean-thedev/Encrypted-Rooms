using UnityEngine;

public class ManterSeMudarSala : MonoBehaviour
{
    public string idUnico = "InventarioGlobal";

    private static ManterSeMudarSala instanciaExiste;

    void Awake()
    {
       
        if (instanciaExiste != null && instanciaExiste != this)
        {
            Destroy(gameObject);
            return;
        }

        instanciaExiste = this;
        DontDestroyOnLoad(gameObject);
    }
}