using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputPlayerState : StateFacade
{
    private IStateChangable stateChangable;

    private  PlayerData _entityData;

    private InputAction movAction,runInputAction,attackInputAction;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod,GrandStateFacade parentState )
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;
          
        movAction = _entityData.inputActions.KeyBoard.AD;
        runInputAction = _entityData.inputActions.KeyBoard.Run;
        attackInputAction = _entityData.inputActions.KeyBoard.Attack1;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

    }

    public override void StartState()
    {
        
    }

    public override void FixedUpdateState()
    {
        
    }
    public override void ExitState()
    {
      
    }

    public override void UpdateState()
    {
        ToGetInput();
    }

    private void ToGetInput()
    {
        _entityData.MovDir = movAction.ReadValue<Vector2>();

        if (attackInputAction.WasPressedThisFrame())
        {
            stateChangable.ToChangeCurrentState(new AttackState(),StateMod.UsualStateMod);
        }
        else if (_entityData.MovDir.x != 0 || runInputAction.WasPressedThisFrame())
        {
            stateChangable.ToChangeCurrentState(new PlayerMovemenState(), StateMod.UsualStateMod);
        }
    }

}
