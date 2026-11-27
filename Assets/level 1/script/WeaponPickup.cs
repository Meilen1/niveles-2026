using UnityEngine;

/// <summary>
/// Va en el arma que esta tirada en el piso.
/// Solo marca el objeto como "levantable" y define que pasa al levantarlo.
/// La deteccion la hace PlayerEquipment con un OverlapSphere, asi que este
/// script no necesita eventos de trigger ni rigidbody.
///
/// Si necesita un Collider (de cualquier tipo, trigger o no) para que el
/// OverlapSphere pueda encontrarlo.
/// </summary>
[RequireComponent(typeof(Collider))]
public class WeaponPickup : MonoBehaviour
{
    [Tooltip("Si esta activado, el arma del piso se destruye al levantarla. " +
             "Si no, solo se desactiva (util para volver a habilitarla despues).")]
    [SerializeField] private bool destroyOnPickup = false;

    /// <summary>Lo llama PlayerEquipment cuando el jugador la levanta.</summary>
    public void Consume()
    {
        if (destroyOnPickup)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
    }
}