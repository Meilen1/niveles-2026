using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerEquipment : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject swordInHand;

    [Header("Deteccion")]
    [SerializeField] private float pickupRadius = 2f;
    [SerializeField] private float pickupHeightOffset = 1f;
    [SerializeField] private bool debugLogs = true;

    public bool IsArmed { get; private set; }

    private void Awake()
    {
        IsArmed = false;
        if (swordInHand != null)
            swordInHand.SetActive(false);
    }

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;
        if (IsArmed) return;

        WeaponPickup pickup = FindNearestPickup();

        if (pickup != null)
            Equip(pickup);
    }

    private WeaponPickup FindNearestPickup()
    {
        Vector3 center = transform.position + Vector3.up * pickupHeightOffset;

        Collider[] hits = Physics.OverlapSphere(
            center, pickupRadius, ~0, QueryTriggerInteraction.Collide);

        WeaponPickup best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            WeaponPickup pickup = hit.GetComponentInParent<WeaponPickup>();
            if (pickup == null) continue;

            float distance = Vector3.SqrMagnitude(pickup.transform.position - center);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = pickup;
            }
        }

        return best;
    }

    private void Equip(WeaponPickup pickup)
    {
        IsArmed = true;

        if (swordInHand != null)
            swordInHand.SetActive(true);

        pickup.Consume();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * pickupHeightOffset, pickupRadius);
    }
}