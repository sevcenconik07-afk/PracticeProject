using UnityEngine;

public class AttackEnemyState : BaseState
{
    private IStateChangable stateChangable;

    private EnemyData _entityData;

    public override void Init(BaseObjectData objectData, StateMod stateMod, BaseGrandState parentState)
    {
        _entityData = (EnemyData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;


        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;
              
    }

    public override void StartState()
    {

    }
    public override void UpdateState()
    {

    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {
        
    }
}
