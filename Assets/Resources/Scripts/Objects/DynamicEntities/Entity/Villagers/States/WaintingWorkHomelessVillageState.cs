using System;
using UnityEngine;
using R3;
using System.Collections;

public class WaintingWorkHomelessVillageState : StateFacade
{
    private bool isWait;

    private float rightdis, leftdis;

    private float movSpeed;

    private Vector2 movVector;

    private GameObject gameObject;
        
    private Transform RightPoint, LeftPoint, TargetTransform;

    private Animator animator;

    private IStateChangable stateChangable;

    private IDisposable disposable,disposable2;

    private VillagerData _entityData;


    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;


        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        movSpeed = _entityData.baseSpeed;
             
        disposable = _entityData.currentPrefabObject.Subscribe(g =>
        {
            gameObject = g;
        });

        disposable2 = _entityData.animator.Subscribe(a => 
        { 
            animator = a; 
        }); 
    }

    public override void StartState()
    {
        RightPoint = _entityData.spawner.rightPoint;
        LeftPoint = _entityData.spawner.leftPoint;

        ToStartChooseNextTarget();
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
        animator.SetBool(_entityData.MoveAnimKey, false);

        disposable?.Dispose();
        disposable2?.Dispose();
    }

    private void CheckIfMove()
    {
        if (TargetTransform)
        {
            if (gameObject.transform.position.x != TargetTransform.position.x)
            {
                animator.SetBool(_entityData.MoveAnimKey, true);
                ApplyMove();
            }
            else if(!isWait)
            {
                animator.SetBool(_entityData.MoveAnimKey, false);
                _entityData.villager.StartCoroutine(WaitUntilChooseNextPoint());
            }
        }
        else
        {
            animator.SetBool(_entityData.MoveAnimKey, false);
            ToChooseNextTarget();
        }
    }
    private void CheckIfTransitState()
    {
        if (_entityData.detectedDangerColliders.Length > 0)
        {
            stateChangable.ToChangeCurrentState(new HideFromDangerHomelessVillagerState(), StateMod.ForcedStateMod);
        }
        else if (_entityData.detectedMoneyColliders.Length > 0)
        {
            
           stateChangable.ToChangeCurrentState(new TakeMoneyVillageState(),StateMod.UsualStateMod);
        }
       
    }
    private void CheckIfFlip()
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
    private void ToStartChooseNextTarget()
    {
        rightdis = Vector2.Distance(_entityData.GameObjectTransform.position, RightPoint.position);
        leftdis = Vector2.Distance(_entityData.GameObjectTransform.position, LeftPoint.position);

        if (leftdis < rightdis)
        {
            TargetTransform = LeftPoint;
        }
        else
        {
            TargetTransform = RightPoint;
        }
    }
    private IEnumerator WaitUntilChooseNextPoint()
    {
        isWait = true;

        yield return new WaitForSeconds(2);

        ToChooseNextTarget();

        isWait = false;
    }
    private void ToChooseNextTarget()
    {
        rightdis = Vector2.Distance(_entityData.GameObjectTransform.position, RightPoint.position);
        leftdis = Vector2.Distance(_entityData.GameObjectTransform.position, LeftPoint.position);

        if (leftdis > rightdis)
        {
            TargetTransform = LeftPoint;
        }
        else
        {
            TargetTransform = RightPoint;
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

        //_entityData.GameObjectTransform.Rotate(0,180,0);

    }
}
