using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackState : StateFacade
{
    private bool isAttack;

    private float damage;

    private PlayerData _entityData;

    private InputAction attackInputAction;

    private AnimationEventsReciever eventsReciever;

    private Animator animator;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        damage = _entityData.baseDamage;

        animator = _entityData.container.Resolve<Animator>();
        eventsReciever = _entityData.container.Resolve<AnimationEventsReciever>();

        attackInputAction = _entityData.inputActions.KeyBoard.Attack1;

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
        ToCheckInput();
    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {

    }
    private void ToCheckInput()
    {
        if (attackInputAction.WasPressedThisFrame())
        {
            if (!isAttack)
            {
               ToAttack();

            }
            
        }
    }

    private void ToAttack()
    {
        foreach (var i in _entityData.detectedAttackColiders)
        {
            
            if (i.TryGetComponent(out IDamagable dm))
            {
                ToStartAttack(dm);                
            }
            else
            {
                var bd = i.GetComponentInChildren<IDamagable>();

                if (bd != null)
                {
                    ToStartAttack(bd);
                } 

            }
        }
    }
    private void ToStartAttack(IDamagable dm)
    {
        isAttack = true;

        eventsReciever.AddToDisposableEvents(PlayerData.PlayerAnimTags.FinalAnimAttack, FinishAttack);
        animator.SetTrigger(_entityData.AttackAnimKey);

        dm.ToGetDamage(damage);
    }
    private void FinishAttack()
    {
        Debug.Log("AttackEnd");

        isAttack = false;
    }
}
