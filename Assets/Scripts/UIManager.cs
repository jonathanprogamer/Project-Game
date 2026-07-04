using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // Variables para el manejo de monedas y objetos
    private int totalMonedas; // Total de monedas acumuladas
    private int TotalObjetos; // Total de objetos adquiridos

    // Referencia al texto que muestra las monedas en la UI
    [SerializeField] private TMP_Text textoMonedas;

    // Lista de corazones en la UI para representar la vida del jugador
    [SerializeField] private List<GameObject> listaCorazones;

    // Sprites para los corazones activados y desactivados
    [SerializeField] private Sprite corazonDesactivado, corazonActivado;

    // Referencia al cuadro de texto en la UI
    [SerializeField] private GameObject cajaTexto;

    // Referencia al texto dentro del cuadro de diálogo
    [SerializeField] private TMP_Text textoDialogo;

    // Panel donde se instanciarán los objetos adquiridos
    [SerializeField] private GameObject panelEquipo;

    private void Start()
    {
        // Suscribe el método SumarMoneda al evento estático sumaMoneda de la clase Moneda
        Moneda.sumaMoneda += SumarMoneda;
    }

    // Método para sumar monedas y actualizar el texto en la UI
    private void SumarMoneda(int moneda)
    {
        totalMonedas += moneda; // Incrementa el total de monedas
        textoMonedas.text = totalMonedas.ToString(); // Actualiza el texto en la UI
    }

    // Método para desactivar un corazón en la UI
    public void RestaCorazones(int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonDesactivado; // Cambia el sprite a desactivado
    }

    // Método para activar un corazón en la UI
    public void SumaCorazones(int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonActivado; // Cambia el sprite a activado
    }

    // Método para activar o desactivar el cuadro de texto en la UI
    public void ActivaDesactivaCajaTexto(bool activado)
    {
        cajaTexto.SetActive(activado); // Activa o desactiva el cuadro de texto
    }

    // Método para mostrar un texto en el cuadro de diálogo
    public void MostrarTextos(string texto)
    {
        textoDialogo.text = texto; // Actualiza el texto mostrado en la UI
    }

    #region TIENDA

    // Método para obtener el precio de un objeto según su nombre
    public int PrecioObjeto(string objeto)
    {
        switch (objeto)
        {
            case "BotonPocionPeque": return 3; // Precio de la poción pequeña
            case "BotonPocionMedia": return 5; // Precio de la poción mediana
            case "BotonPocionVel": return 7;   // Precio de la poción de velocidad
            default: return -1; // Retorna -1 si el objeto no existe
        } 
    }

    // Método para adquirir un objeto si se cumplen las condiciones
    public void AdquirirObjeto(string objeto)
    {
        int precioObjeto = PrecioObjeto(objeto); // Obtiene el precio del objeto

        // Verifica si hay suficientes monedas y espacio para más objetos
        if (precioObjeto <= totalMonedas && TotalObjetos < 3)
        {
            TotalObjetos++; // Incrementa el contador de objetos adquiridos
            totalMonedas -= precioObjeto; // Resta el precio del objeto de las monedas
            textoMonedas.text = totalMonedas.ToString(); // Actualiza el texto de monedas

            // Instancia el objeto adquirido en el panel de equipo
            GameObject equipo = (GameObject)Resources.Load(objeto);
            Instantiate(equipo, Vector3.zero, Quaternion.identity, panelEquipo.transform);
        }
    }

    #endregion
}