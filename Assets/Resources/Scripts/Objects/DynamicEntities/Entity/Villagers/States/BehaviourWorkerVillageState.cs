using UnityEngine;
using R3;
using System;


public class BehaviourWorkerVillageState : StateFacade
{
    private IDisposable disposable;

    private IStateChangable stateChangable;

    private VillagerData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;


        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        disposable = _entityData.ToGetOrder.Subscribe(_ => ToWork(_));
                
    }

    public override void StartState()
    {

    }
    public override void UpdateState()
    {
        BehaviourControl();
    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {
        disposable?.Dispose();
    }

    private void BehaviourControl()
    {
        

    }

    private void ToWork(JobOrder jobOrder)
    {
        _entityData.currentOrder?.onCancelationEvent.OnNext(_entityData.currentOrder);
        _entityData.currentOrder = jobOrder;
        stateChangable.ToChangeCurrentState(new WorkVillagerState(),StateMod.ForcedStateMod);
    }
}
