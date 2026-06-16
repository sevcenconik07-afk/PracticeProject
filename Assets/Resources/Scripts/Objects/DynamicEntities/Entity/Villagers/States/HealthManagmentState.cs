using UnityEngine;
using R3;
using System;


public class HealthManagmentState : StateFacade
{
    private float health,gotDamage;

    private Animator animator;

    private AnimationEventsReciever eventsReciever;

    private IDisposable disposable,disposable2,disposable3;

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

        disposable = _entityData.ToGetDamageEvent.Subscribe(d => ToStartDamageAnim(d));

        disposable2 = _entityData.animator.Subscribe(a =>
        {
            animator = a;
        });

        disposable3 = _entityData.animationEventsReciever.Subscribe(e =>
        {
            eventsReciever = e;
        });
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
        disposable?.Dispose();
        disposable2?.Dispose();
        disposable3?.Dispose(); 
    }

    private void ToStartDamageAnim(float damage)
    {
        gotDamage = damage; 
        animator.SetTrigger(_entityData.GetHitAnimKey);
        eventsReciever.AddToDisposableEvents(VillagerData.VillagerAnimTags.GetHitAnim,ToGetDamage);
    }
    private void ToGetDamage()
    {
        health -= gotDamage;

        if (health <= 0)
        {
            _entityData.StateMachine.ToChangeCurrentState(new HomelessVillageGrandState(), StateMod.UsualStateMod);
        }
    }
}
