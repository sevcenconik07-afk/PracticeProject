using System;
using UnityEngine;
using R3;

public class TakeMoneyVillageState : StateFacade
{
    private float movSpeed;

    private Vector2 movVector;

    private Coin coinTarget;

    private GameObject gameObject;

    private Transform TargetTransform;

    private Animator animator;

    private IDisposable disposable, disposable2;

    private IStateChangable stateChangable;

    private VillagerData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;
        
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

        ToFindMoney(); 
    }

    public override void StartState()
    {

    }
    public override void UpdateState()
    {
        CheckIfTransitState();
    }

    public override void FixedUpdateState()
    {
        CheckIfMove();
        CheckIfFlip();

    }
    public override void ExitState()
    {
        animator.SetBool(_entityData.RunAnimKey, false);

        disposable?.Dispose();
        disposable2?.Dispose();
    }

    private void CheckIfMove()
    {
        if (TargetTransform && coinTarget != null)
        {
            if (gameObject.transform.position.x != TargetTransform.position.x )
            {
                animator.SetBool(_entityData.RunAnimKey,true);
                ApplyMove();
            }
            else
            {
                ToTakeMoney();
                animator.SetBool(_entityData.RunAnimKey, false);
            }
        }
        else
        {
            animator.SetBool(_entityData.RunAnimKey, false);
        }
       
    }
    private void CheckIfTransitState()
    {
        if (_entityData.detectedDangerColliders.Length > 0)
        {
            stateChangable.ToChangeCurrentState(new RunAwayVillagerState(), StateMod.ForcedStateMod);
        }
        else if (coinTarget == null )
        {
           stateChangable.ToChangeCurrentState(stateChangable.DeffaultState, StateMod.UsualStateMod);
        }
        
    }
    private void CheckIfFlip()
    {
        if (TargetTransform)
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
    private void ToFindMoney()
    {
        foreach (var i in _entityData.detectedMoneyColliders)
        {
            if (i.TryGetComponent(out Coin coin))
            {
                
                coinTarget = coin;
                TargetTransform = i.gameObject.transform;
                
                break;
            } 
        }

        CheckIfTransitState();
    }
    private void ToTakeMoney()
    {
        Debug.Log("dfgg");
        if (_entityData.detectedMoneyColliders.Length > 0)
        {
            foreach (var i in _entityData.detectedMoneyColliders)
            {
                if (i.TryGetComponent(out Coin coin) )
                {
                    if (coinTarget == coin)
                    {
                        _entityData.coins.Add(coin.ToGetCoin());
                         coinTarget = null;
                        break;
                    }
                }
            }

            ToFindMoney();
        }
    }

    
}
