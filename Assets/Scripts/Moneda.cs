using UnityEngine;

public class Moneda : MonoBehaviour
{
    // Declaración de un delegado que permite notificar cuando se suma una moneda
    public delegate void SumaMoneda(int moneda);

    // Evento estático que otros scripts pueden suscribirse para reaccionar cuando se suma una moneda
    public static event SumaMoneda sumaMoneda;

    // Cantidad de monedas que esta instancia de Moneda representa
    [SerializeField] private int cantidadMonedas;

    // Método que se ejecuta cuando otro objeto entra en el área de colisión de esta Moneda
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica si el objeto que colisiona tiene la etiqueta "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Si hay suscriptores al evento sumaMoneda, se notifica y se destruye esta Moneda
            if (sumaMoneda != null)
            {
                SumarMoneda(); // Llama al método para notificar la suma de monedas
                Destroy(this.gameObject); // Destruye el objeto Moneda
            }
        }
    }

    // Método que invoca el evento sumaMoneda, notificando a los suscriptores
    private void SumarMoneda()
    {
        sumaMoneda(cantidadMonedas); // Notifica la cantidad de monedas sumadas
    }
}
