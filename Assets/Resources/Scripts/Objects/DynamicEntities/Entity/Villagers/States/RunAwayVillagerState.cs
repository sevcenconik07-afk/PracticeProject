using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using R3;
using System;

public class RunAwayVillagerState : StateFacade
{
    private float runSpeed;

    private bool isWait;

    private Enemy enemy;

    private IStateChangable stateChangable;

    private IDisposable disposable,disposable2,disposable3;

    private Rigidbody2D rb;

    private Animator animator;

    private VillagerData _entityData;

    private GameObject gameObject;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;

        runSpeed = _entityData.runSpeed;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        disposable = _entityData.rb.Subscribe(_ => rb = _);
        disposable2 = _entityData.currentPrefabObject.Subscribe(_ => gameObject = _);

        disposable3 = _entityData.animator.Subscribe(a =>
        {
            animator = a;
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
        IfFindEnemy();
        CheckIfMove();
    }
    public override void ExitState()
    {
        animator.SetBool(_entityData.RunAnimKey, false); 

        disposable?.Dispose();
        disposable2?.Dispose();
        disposable3?.Dispose();
    }
    private void CheckIfMove()
    {
        if (enemy != null)
        {
            animator.SetBool(_entityData.RunAnimKey, true);
            ApplyMove();
        }
        else
        {
            animator.SetBool(_entityData.RunAnimKey, false);
        }
    }
    private void IfFindEnemy()
    {
        if (_entityData.detectedDangerColliders.Length > 0 )
        {
            foreach (var i in _entityData.detectedDangerColliders)
            {
                
                    if (i.TryGetComponent(out Enemy Enemy))
                    {

                        enemy = Enemy;
                        CheckIfFlip();
                        break;

                    }
                
            }
        }
        else
        {
            if(enemy!= null)
            {
                if (!isWait) enemy.StartCoroutine(ToTransitState()); isWait = true;
                
               enemy = null;

               
            }
        }
    }

    private void CheckIfFlip()
    {
        if (enemy != null)
        {
          if ((enemy.enemyData.GameObjectTransform.position.x < _entityData.GameObjectTransform.position.x
          && enemy.enemyData.facingDir == 1 && _entityData.facingDir == -1)||
          (enemy.enemyData.GameObjectTransform.position.x > _entityData.GameObjectTransform.position.x
          && enemy.enemyData.facingDir == -1 && _entityData.facingDir == 1))
          {
                Flip();
          }
        }
    }
    private void ApplyMove()
    {
        rb.linearVelocity = new Vector2(runSpeed * _entityData.facingDir,rb.linearVelocityY);
               
    }
    private void Flip()
    {

        _entityData.facingDir = -_entityData.facingDir;
        
        gameObject.transform.Rotate(0, 180, 0);

        _entityData.GameObjectTransform.Rotate(0, 180, 0);

    }
        
    private IEnumerator ToTransitState()
    {
        yield return new WaitForSeconds(10);

        if (!enemy)
        {
           stateChangable.ToChangeCurrentState(stateChangable.DeffaultState, StateMod.UsualStateMod);
           
        }

        isWait = false;
    }
}
