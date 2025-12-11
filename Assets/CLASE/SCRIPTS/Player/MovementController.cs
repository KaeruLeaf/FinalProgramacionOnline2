using Fusion;
using Fusion.Addons.KCC;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(KCC))]
public class MovementController : NetworkBehaviour
{
    private KCC kcc;
    [SerializeField] private Animator _animator;

    private InputManager inputManager;
    Vector2 inputs;

    private void Awake()
    {
        inputManager = InputManager.Instance;
        kcc = GetComponent<KCC>();
    }

    public override void FixedUpdateNetwork()
    {

        if (GetInput(out NetworkInfoData input))
        {
            Movement(input);
        }

        if (Object.HasStateAuthority)
        {
            UpdateAnimationsLocal(input);
        }
    }

    #region Movimiento
    [SerializeField] private float walkSpeed = 5.5f; 
    [SerializeField] private float runSpeed = 7.7f; 

    private void Movement(NetworkInfoData input)
    {
        Vector3 dir = new Vector3(input.move.x, 0, input.move.y);

        if (dir.sqrMagnitude > 1)
            dir.Normalize();
        dir = transform.TransformDirection(dir);

        kcc.SetInputDirection(dir);
        kcc.SetKinematicVelocity(dir * Speed(input));
    }

    private float Speed(NetworkInfoData input) 
    { 
        return input.move.y < 0 || input.move.x != 0 ? walkSpeed : 
            input.isRunning ? runSpeed : walkSpeed; 
    }
    private void UpdateAnimationsLocal(NetworkInfoData input)
    {
        _animator.SetBool("IsWalking", input.move.magnitude > 0.01f);
        _animator.SetBool("IsRunning", input.isRunning);
        _animator.SetFloat("WalkingZ", input.move.y);
        _animator.SetFloat("WalkingX", input.move.x);
    }
    #endregion
}