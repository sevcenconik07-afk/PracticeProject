using System;
using UnityEngine;
using System.Collections;
using R3;

public class HideFromDangerHomelessVillagerState : StateFacade
{
    private Animator animator;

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

        disposable = _entityData.animator.Subscribe(a =>
        {
            animator = a;
        });

        animator.SetBool(_entityData.HideAnimKey,true);
    }

    public override void StartState()
    {

    }
    public override void UpdateState()
    {
        CheckIfDangerGone();
    }

    public override void FixedUpdateState()
    {
        
    }
    public override void ExitState()
    {
        animator.SetBool(_entityData.HideAnimKey, false);

        disposable?.Dispose();
    }
    
    private void CheckIfDangerGone()
    {
        if (_entityData.detectedDangerColliders.Length <= 0)
        {
          stateChangable.ToChangeCurrentState(stateChangable.DeffaultState, StateMod.UsualStateMod);
        }
    }

}
