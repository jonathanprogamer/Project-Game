using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private int totalMonedas;
    private int TotalObjetos;
    private int precioObjeto;

    [SerializeField] private TMP_Text textoMonedas;
    [SerializeField] private List<GameObject> listaCorazones;
    [SerializeField] private Sprite corazonDesactivado, corazonActivado;
    [SerializeField] private GameObject cajaTexto;
    [SerializeField] private TMP_Text textoDialogo;
    [SerializeField] private GameObject panelEquipo;

    private void Start()
    {
        Moneda.sumaMoneda += SumarMoneda;
    }

    private void SumarMoneda(int moneda)
    {
        totalMonedas += moneda;
        textoMonedas.text = totalMonedas.ToString();
    }

    public void RestaCorazones (int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonDesactivado;
    }

    public void SumaCorazones (int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonActivado;
    }

    public void ActivaDesactivaCajaTexto (bool activado)
    {
               cajaTexto.SetActive(activado);
    }

    public void MostrarTextos (string texto)
    {
        textoDialogo.text = texto.ToString();
    }

    #region TIENDA

    public void PrecioObjeto(string objeto)
    {
        switch (objeto)
        {
            case "BotonPocionPeque":
                precioObjeto = 3;
                break;
            case "BotonPocionMedia":
                precioObjeto = 5;
                break;
            case "BotonpocionVel":
                precioObjeto = 7;
                break;
        }
    }



    public void AdquirirObjeto(string objeto)
    {
        PrecioObjeto(objeto);

        if (precioObjeto <= totalMonedas && TotalObjetos < 3)
        {
            TotalObjetos++;
            totalMonedas -= precioObjeto;
            textoMonedas.text = totalMonedas.ToString();

            GameObject equipo = (GameObject)Resources.Load(objeto);
            Instantiate(equipo, Vector3.zero, Quaternion.identity, panelEquipo.transform);
        }
    }
   
    #endregion
}