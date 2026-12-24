using UnityEngine;

[CreateAssetMenu(fileName = "T_JumpToIdle", menuName = "Project/FSM/Transition/T_JumpToIdle")]
public class T_JumpToIdle : Transition
{
    public override bool ShouldTransition(GameObject owner, StateContext stateContext)
    { 
        Rigidbody2D rb = owner.GetComponent<Rigidbody2D>();
        if(stateContext.State == ActionableStates.Grounded && rb.linearVelocityY <= .01f) return true;
        return false;
    }
}