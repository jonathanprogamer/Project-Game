using UnityEngine;

public class Objetos : MonoBehaviour
{
  public enum ObjetosEquipo
    {
        SaludPeque,
        SaludMed,
        Velocidad
    };

    [SerializeField] ObjetosEquipo objetoEquipo;

    public void UsarObjeto()
    {
        Personaje personaje = GameObject.FindObjectOfType<Personaje>();

        switch (objetoEquipo)
        {
            case ObjetosEquipo.SaludPeque:
                personaje.SumaVida();
                Debug.Log("Cura un punto de salud");
                break;
            case ObjetosEquipo.SaludMed:
                personaje.Suma2Vidas();
                Debug.Log("Cura dos puntos de salud");
                break;
            case ObjetosEquipo.Velocidad:
                Debug.Log("Concede Velocidad");
                break;
        }

        Destroy(this.gameObject);
    }   
}
