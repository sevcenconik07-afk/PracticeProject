using System;
using UnityEngine;
using R3;

public class HealthManagmentEnemyState : StateFacade
{
    private float health,gotDamage;

    private Animator animator;

    private AnimationEventsReciever eventsReciever;

    private IDisposable disposable;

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

        animator = _entityData.container.Resolve<Animator>();

        eventsReciever = _entityData.container.Resolve<AnimationEventsReciever>();

        disposable = _entityData.ToGetDamageEvent.Subscribe(d => ToStartGetDamage(d));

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
    }

    private void ToStartGetDamage(float damage)
    {
        gotDamage = damage;
        eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.HitAnim,ToGetDamage);
        animator.SetTrigger(_entityData.HitAnimKey);
    }
    private void ToGetDamage()
    {
        health -= gotDamage;

        if (health <= 0)
        {
            _entityData.StateMachine.ToChangeCurrentState(new DeathEnemyState(), StateMod.UsualStateMod);
        }
    }
}
