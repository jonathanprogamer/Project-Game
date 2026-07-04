using UnityEngine;

public class Objetos : MonoBehaviour
{
    // Enumeración que define los tipos de objetos que se pueden usar
    public enum ObjetosEquipo
    {
        SaludPeque,  // Cura un punto de salud
        SaludMed,    // Cura dos puntos de salud
        Velocidad    // Incrementa la velocidad temporalmente
    };

    // Tipo de objeto que representa esta instancia
    [SerializeField] ObjetosEquipo objetoEquipo;

    // Método para usar el objeto y aplicar su efecto al personaje
    public void UsarObjeto()
    {
        // Busca al personaje en la escena
        Personaje personaje = FindAnyObjectByType<Personaje>();
        if (personaje == null) return; // Si no encuentra al personaje, no hace nada

        // Aplica el efecto correspondiente según el tipo de objeto
        switch (objetoEquipo)
        {
            case ObjetosEquipo.SaludPeque:
                personaje.SumaVida(); // Cura un punto de salud
                Debug.Log("Cura un punto de salud");
                break;
            case ObjetosEquipo.SaludMed:
                personaje.Suma2Vidas(); // Cura dos puntos de salud
                Debug.Log("Cura dos puntos de salud");
                break;
            case ObjetosEquipo.Velocidad:
                personaje.AplicarVelocidad(2f, 5f); // Incrementa la velocidad por 5 segundos
                Debug.Log("Concede Velocidad");
                break;
        }

        // Destruye el objeto después de usarlo
        Destroy(gameObject);
    }
}