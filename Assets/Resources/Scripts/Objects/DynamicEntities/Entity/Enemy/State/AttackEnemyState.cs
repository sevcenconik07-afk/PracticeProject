using UnityEngine;

public class AttackEnemyState : StateFacade
{
    private IStateChangable stateChangable;

    private EnemyData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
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
