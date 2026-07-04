using UnityEngine;

public class ControlTextos : MonoBehaviour
{
    // Arreglo de textos que se mostrarán en el UI, con un área de texto ajustable en el Inspector
    [SerializeField, TextArea(3, 10)] private string[] arrayTextos;

    // Referencia al UIManager para controlar la interfaz de usuario
    [SerializeField] private UIManager uIManager;

    // Referencia al script del personaje para interactuar con él
    [SerializeField] private Personaje personaje;

    // Índice actual del texto que se está mostrando
    private int indice;

    private void Awake()
    {
        // Busca al personaje en la escena usando su etiqueta "Player" y obtiene su componente Personaje
        personaje = GameObject.FindGameObjectWithTag("Player").GetComponent<Personaje>();
    }

    private void OnMouseDown()
    {
        // Calcula la distancia entre este objeto y el personaje
        float distancia = Vector2.Distance(this.gameObject.transform.position, personaje.transform.position);

        // Si la distancia es menor o igual a 2, activa el cuadro de texto y muestra el texto
        if (distancia <= 2)
        {
            uIManager.ActivaDesactivaCajaTexto(true); // Activa el cuadro de texto en la UI
            personaje.ChequearSiHablo(true); // Indica que el personaje está hablando
            ActivaCartel(); // Muestra el texto correspondiente
        }
    }

    // Método para mostrar el texto actual o cerrar el cuadro de texto si se han mostrado todos
    void ActivaCartel()
    {
        if (indice < arrayTextos.Length)
        {
            // Muestra el texto actual en el cuadro de texto y avanza al siguiente índice
            uIManager.MostrarTextos(arrayTextos[indice]);
            indice++;
        }
        else
        {
            // Si no hay más textos, desactiva el cuadro de texto y permite que el personaje se mueva
            uIManager.ActivaDesactivaCajaTexto(false);
            personaje.ChequearSiHablo(false);
        }
    }
}
