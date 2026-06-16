using System;
using UnityEngine;
using R3;

public class UnbuiltWallState : StateFacade
{
    private IStateChangable stateChangable;

    private IDisposable disposable;

    private WallBuldingData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (WallBuldingData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        _entityData.IsBuilt = false;

        disposable = _entityData.ToStartBuildEvent.Subscribe(_ => BuildRequest());
    }

    public override void StartState()
    {
        if (currentStateMod == StateMod.ForcedStateMod)
        {
            UpdateState();
        }
    }

    public override void UpdateState()
    {

    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {
        disposable?.Dispose();
    }

    private void BuildRequest()
    {
        
        stateChangable.ToChangeCurrentState(new BuildBuldingState(), StateMod.ForcedStateMod);
    }
}
