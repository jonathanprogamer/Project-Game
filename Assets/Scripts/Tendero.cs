using UnityEngine;

public class Tendero : MonoBehaviour
{
    // Referencia al GameObject que representa la tienda
    [SerializeField] private GameObject tienda;

    // Método que se ejecuta cuando otro objeto colisiona con este objeto
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Activa el GameObject de la tienda cuando ocurre una colisión
        tienda.SetActive(true);
    }
}
