using UnityEngine;
using R3;
using System;
using ObservableCollections;

public class BehaviourHomelessVilagerState : StateFacade
{
    private IDisposable disposable,disposable2;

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

        disposable =  _entityData.ToHireEvent.Subscribe(_ =>ToHire());
        disposable2 = _entityData.coins.ObserveAdd().Subscribe(_ => ToUpgrade());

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
        disposable2?.Dispose();
    }

    private void BehaviourControl()
    {
       
    }

    private void ToUpgrade()
    {
        _entityData.spawner?.spawnedObjects.Remove(_entityData.currentGameObject);

        _entityData.StateMachine.ToChangeCurrentState(new WorkerVillageGrandState(),StateMod.UsualStateMod);
    }
    private void ToHire()
    {
        _entityData.StateMachine.ToChangeCurrentState(new WorkerVillageGrandState(),StateMod.UsualStateMod);
    }
}
