using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class StateMachineRunner : MonoBehaviour
{
    public StateMachine stateMachine;
    
    private StateContext stateContext;
    private State currentState;
    [SerializeField] private State[] attackStates;
    [SerializeField] private State jumpState;
    public bool IsAttacking
    {
        get => attackStates.Contains(currentState);
    } 

    private bool isGrounded;
    [SerializeField] private FighterGroundCheck fighterGroundCheck;


    private void Awake()
    {
        stateContext = new StateContext();
    }

    private void Start()
    {
        currentState = stateMachine.initialState;
        currentState.Enter(gameObject, stateContext);
    }

    private void Update()
    {
        foreach(Transition transition in stateMachine.transitions)
        {
            if(!transition.fromStates.Contains(currentState)) continue;

            if (transition.ShouldTransition(gameObject, stateContext))
            {
                Debug.Log("Changing States");
                ChangeState(transition.toState);
                return;
            }
        }

        currentState?.Tick(gameObject, stateContext);
    } 

    private void FixedUpdate()
    {
        isGrounded = fighterGroundCheck.IsTouchingGround;

        stateContext.State = isGrounded ? ActionableStates.Grounded : ActionableStates.Airborne;
    }

    private void ChangeState(State requestedState)
    {
        if (TryGetComponent(out HitboxController hitboxes)) hitboxes.EndHit();
        currentState.Exit(gameObject, stateContext);
        currentState = requestedState;
        currentState.Enter(gameObject, stateContext);
    }

    public void RequestAttack(Attack requestedAttack)
    {
        if(attackStates.Contains(currentState)) return;
        foreach(State attackState in attackStates)
        {
            if(attackState.attackType != requestedAttack) continue;
            stateContext.isAttacking = true;
            ChangeState(attackState);
            return;
        }
    }

    public void RequestJump()
    {
        if (attackStates.Contains(currentState)) return;
        if(currentState is S_Jump) return;
        if(stateContext.State != ActionableStates.Grounded) return;
        ChangeState(jumpState);
    }

    public void SetIsDashing(bool isDashing)
    {
        stateContext.isDashing = isDashing;
        Vector2 ownerPos = transform.position;
        stateContext.dashPoint = new Vector2(ownerPos.x + (3 * stateContext.PlayerInputDir), ownerPos.y);
        Debug.Log(stateContext.dashPoint.x - transform.position.x);
    }
    public void SetPlayerInputDir(float moveDir)
    {
        stateContext.PlayerInputDir = moveDir;
    }
}