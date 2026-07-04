using UnityEngine;

public class Espada : MonoBehaviour
{
    // Referencia al componente BoxCollider2D de la espada
    private BoxCollider2D colEspada;

    private void Awake()
    {
        // Obtiene el componente BoxCollider2D asociado al objeto de la espada
        colEspada = GetComponent<BoxCollider2D>();
    }

    // Método que se ejecuta cuando otro objeto entra en el área de colisión de la espada
    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Orco"))
        {
            Orco orco = otro.GetComponent<Orco>();

            if (orco != null)
            {
                Vector2 direccion = (otro.transform.position - transform.position);
                orco.RecibirDanio(direccion);
            }
        }
    }
}
