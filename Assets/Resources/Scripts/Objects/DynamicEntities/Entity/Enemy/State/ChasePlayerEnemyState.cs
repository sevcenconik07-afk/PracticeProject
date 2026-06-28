using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ChasePlayerEnemyState : StateFacade
{
    private float runSpeed;

    private float damage;

    private Player player;  
    
    private Transform TargetTransform;

    private Animator animator;

    private AnimationEventsReciever eventsReciever;

    private IDamagable currentDamageTarget;

    private IStateChangable stateChangable;

    private Rigidbody2D rb;

    private EnemyData _entityData;

    private GameObject gameObject;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (EnemyData)objectData;

        this.parentState = parentState;
        Debug.Log(parentState.currentStateMod);
        currentStateMod = stateMod;

        runSpeed = _entityData.runSpeed;

        damage = _entityData.baseDamage;

        gameObject = _entityData.currentGameObject;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        rb = _entityData.container.Resolve<Rigidbody2D>();

        animator = _entityData.container.Resolve<Animator>();

        eventsReciever = _entityData.container.Resolve<AnimationEventsReciever>();

    }

    public override void StartState()
    {
        player = SceneHandler.linksManager.sceneContainer.Resolve<Player>();

        TargetTransform = player.transform;
    }
    public override void UpdateState()
    {

    }

    public override void FixedUpdateState()
    {
        CheckIfMove();
        CheckIfFlip();
        ToFindObjectDamage();
    }
    public override void ExitState()
    {

    }
    private void CheckIfMove()
    {
        if (player && TargetTransform)
        {
            if (gameObject.transform.position.x != TargetTransform.position.x)
            {
                ApplyMove();
            }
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
        rb.linearVelocity = new Vector2(runSpeed * _entityData.facingDir, rb.linearVelocityY);

    }
    private void Flip()
    {

        _entityData.facingDir = -_entityData.facingDir;

        gameObject.transform.Rotate(0, 180, 0);

    }

    private void ToFindObjectDamage()
    {
        if (_entityData.detectedAttackColliders.Length > 0)
        {
            foreach (var i in _entityData.detectedAttackColliders)
            {
                if (i.TryGetComponent(out WalllBuilding walll))
                {
                   
                    if (walll.IsBuilt)
                    {
                        currentDamageTarget = walll;
                        eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.FinalAnimAttack, ToDamage);
                        animator.SetTrigger(_entityData.AttackAnimKey);
                        break;
                    }
                }
                else
                {
                    var bd = i.GetComponentInParent<WalllBuilding>();
                    
                    if (bd != null && bd.IsBuilt)
                    {
                        currentDamageTarget = bd;
                        eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.FinalAnimAttack, ToDamage);
                        animator.SetTrigger(_entityData.AttackAnimKey);
                        break;
                    }

                }

                if (i.TryGetComponent(out IDamagable dm))
                {
                    currentDamageTarget = dm;
                    eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.FinalAnimAttack, ToDamage);
                    animator.SetTrigger(_entityData.AttackAnimKey);
                    break;
                }
                else
                {
                    var damagable = i.GetComponentInChildren<IDamagable>();

                    if (damagable != null)
                    {
                        currentDamageTarget = damagable;
                        eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.FinalAnimAttack, ToDamage);
                        animator.SetTrigger(_entityData.AttackAnimKey);
                        break;
                    }
                    

                }
            }
        }
    }

    private void ToDamage()
    {
        currentDamageTarget.ToGetDamage(damage);
    }
}
