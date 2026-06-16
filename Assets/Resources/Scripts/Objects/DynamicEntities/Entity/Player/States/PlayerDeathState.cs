using UnityEngine;

public class PlayerDeathState : StateFacade
{
    private Animator animator;

    private AnimationEventsReciever eventsReciever;

    private PlayerData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;
        
        animator = _entityData.container.Resolve<Animator>();

        eventsReciever = _entityData.container.Resolve<AnimationEventsReciever>();

        eventsReciever.AddToDisposableEvents(EnemyData.EnemyAnimTags.DeathAnim,OnDeathAnimEnd);

        animator.SetTrigger(_entityData.DeathAnimKey);

        eventsReciever.AddToDisposableEvents(PlayerData.PlayerAnimTags.DeathAnim,OnDeathAnimEnd);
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

    }


    private void OnDeathAnimEnd()
    {
        _entityData.StateMachine.ExitStateMachine();

        GameObject.Destroy(_entityData.currentGameObject,0.01f);
    }
}
