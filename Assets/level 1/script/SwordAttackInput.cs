using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class SwordAttackInput : MonoBehaviour
{
    [SerializeField] private float cooldown = 0.6f;

    private Animator _animator;
    private PlayerEquipment _equipment;
    private float _nextAttackTime;

    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _equipment = GetComponent<PlayerEquipment>();

        if (_equipment == null)
            Debug.LogError("SwordAttackInput: falta PlayerEquipment en este GameObject.", this);
    }

    public void OnAttack(InputValue value)
    {
        if (!value.isPressed) return;

        // Sin arma no hay ataque.
        if (_equipment == null || !_equipment.IsArmed) return;

        if (Time.time < _nextAttackTime) return;

        _animator.SetTrigger(AttackHash);
        _nextAttackTime = Time.time + cooldown;
    }
}