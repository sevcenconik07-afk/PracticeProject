using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovemenState : BaseState
{
    private float speed;

    private IStateChangable stateChangable;

    private PlayerData _entityData;

    private InputAction  runInputAction;

    private Rigidbody2D rb;

    private AnimationEventsReciever eventsReciever;

    private Animator animator;

    public override void Init(BaseObjectData objectData, StateMod stateMod, BaseGrandState parentState)
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;
        // Segment example2 begin
        rb = _entityData.container.Resolve<Rigidbody2D>();  
        animator = _entityData.container.Resolve<Animator>();
        eventsReciever = _entityData.container.Resolve<AnimationEventsReciever>();
        // Segment example2 end
        runInputAction = _entityData.inputActions.KeyBoard.Run;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        currentStateMod = stateMod;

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
        InputCheck();
    }

    public override void FixedUpdateState()
    {
        ApplyMov();
    }
    public override void ExitState()
    {
        animator.SetBool(_entityData.MoveAnimKey, false);
        animator.SetBool(_entityData.RunAnimKey, false);
    }
    private void InputCheck()
    {
        if (_entityData.MovDir.x != 0)
        {
            if (_entityData.MovDir.x != _entityData.facingDir)
            {
                Flip();
            }

            if (runInputAction.IsPressed())
            {
                speed = _entityData.runSpeed;

                animator.SetBool(_entityData.MoveAnimKey,false);
                animator.SetBool(_entityData.RunAnimKey,true);
            }
            else
            {
                speed = _entityData.baseSpeed;
                animator.SetBool(_entityData.RunAnimKey, false);
                animator.SetBool(_entityData.MoveAnimKey, true);
            }

        }
        else
        {
            animator.SetBool(_entityData.MoveAnimKey, false);
            animator.SetBool(_entityData.RunAnimKey, false);
        }
        
    }
    private void ApplyMov()
    {
       rb.linearVelocity = new Vector2(speed * _entityData.MovDir.x ,rb.linearVelocityY);
    }

    private void Flip()
    {
        _entityData.facingDir = -_entityData.facingDir;
        Debug.Log(_entityData.facingDir);
        _entityData.GameObjectTransform.Rotate(0,180,0);
    }
}
