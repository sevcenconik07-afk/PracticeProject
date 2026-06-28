using UnityEngine;
using R3;
using System;

public class WorkVillagerState : StateFacade
{
    private bool isBuild;

    private float movSpeed;

    private Vector2 movVector;
       
    private GameObject gameObject;

    private Transform  TargetTransform;

    private Animator animator;

    private AnimationEventsReciever eventsReciever;

    private IDisposable disposable,disposable2,disposable3,disposable4;

    private IStateChangable stateChangable;

    private VillagerData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;

        movSpeed = _entityData.baseSpeed;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        disposable = _entityData.currentPrefabObject.Subscribe(g =>
        {
            gameObject = g;
        });

        disposable3 = _entityData.animator.Subscribe(a =>
        {
            animator = a;
        });
        disposable4 = _entityData.animationEventsReciever.Subscribe(e =>
        {
            eventsReciever = e;
        });

        ToTreatOrder();
    }


    public override void StartState()
    {

    }
    public override void UpdateState()
    {

    }

    public override void FixedUpdateState()
    {
        CheckIfTransitState();
        CheckIfMove();
        CheckIfFlip();

    }
    public override void ExitState()
    {
        animator.SetBool(_entityData.RunAnimKey, false);
        animator.SetBool(_entityData.WorkAnimKey, false);

        disposable?.Dispose();
        disposable2?.Dispose();
        disposable3?.Dispose();
    }

    private void CheckIfMove()
    {
        if (TargetTransform && _entityData.currentOrder != null)
        {
            if (gameObject.transform.position.x != TargetTransform.position.x && !isBuild)
            {
                animator.SetBool(_entityData.RunAnimKey, true);
                ApplyMove();
            }
            else 
            {
                animator.SetBool(_entityData.RunAnimKey, false);
                ToMakeOrder();
            }
        }
        
    }
    private void CheckIfTransitState()
    {
        if (_entityData.detectedDangerColliders.Length > 0)
        {
            stateChangable.ToChangeCurrentState(new RunAwayVillagerState(), StateMod.ForcedStateMod);
        }
        
    }
    private void CheckIfFlip()
    {
        if(TargetTransform)
        {
            if (_entityData.GameObjectTransform.position.x > TargetTransform.position.x && _entityData.facingDir == 1)
            {
                Flip();
            }
            else if (_entityData.GameObjectTransform.position.x < TargetTransform.position.x && _entityData.facingDir == -1)
            {
                Flip();
            }
        }
    }
    
    private void ApplyMove()
    {
        movVector = new Vector2(TargetTransform.position.x, _entityData.GameObjectTransform.position.y);


        gameObject.transform.position = Vector2.MoveTowards(_entityData.GameObjectTransform.position, movVector, movSpeed);
    }
    private void Flip()
    {
        _entityData.facingDir = -_entityData.facingDir;

        gameObject.transform.Rotate(0, 180, 0);
        _entityData.GameObjectTransform.Rotate(0, 180, 0);

    }

    private void ToTreatOrder()
    {
       if (_entityData.currentOrder != null) 
       { 
         disposable2 = _entityData.currentOrder.onFinishEvent.Subscribe(_ =>
         {
           if (_entityData.currentOrder == _) _entityData.currentOrder = null;

           isBuild = false;

           animator.SetBool(_entityData.WorkAnimKey, false);

           TargetTransform = null;

           stateChangable.ToChangeCurrentState(stateChangable.DeffaultState, StateMod.ForcedStateMod);
         });
         TargetTransform = _entityData.currentOrder.BuildPose;
       }
       else
       {
         stateChangable.ToChangeCurrentState(stateChangable.DeffaultState, StateMod.UsualStateMod);
       }
    }
   
    private void ToMakeOrder()
    {
        

        foreach (var i in _entityData.detectedBuidableColliders) 
        {
            
            var buildable = i.GetComponentInParent<IBuildable>();
            if (buildable != null && _entityData.currentOrder != null)
            {
                 Debug.Log(buildable.buildId);
                Debug.Log(_entityData.currentOrder);
                if (buildable.buildId == _entityData.currentOrder.BuildId)
                {
                    isBuild = true;
                    animator.SetBool(_entityData.WorkAnimKey, true);
                    buildable.ToBuild();
                }
            }
        }
    }
    
}
