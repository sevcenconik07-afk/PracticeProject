using UnityEngine;
using R3;
using System;

public class BasePalaceState : StateFacade
{
    private IStateChangable stateChangable;

    private IDisposable disposable;

    private PalaceBuildingData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PalaceBuildingData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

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
        Debug.Log("ert");
        stateChangable.ToChangeCurrentState(new BuildBuldingState(), StateMod.ForcedStateMod);
    }
       
}
