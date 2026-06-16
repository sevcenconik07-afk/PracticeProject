using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCheckEnviromentState : StateFacade
{
    private float GroundCheckRadius, EnviromentCheckRadius, AttackCheckRadius;
    
    private Transform GroundCheckPoint, EnviromentCheckPoint, AttackCheckPoint;

    private LayerMask GroundCheckMask, EnviromentCheckMask, AttackCheckMask;

    private PlayerData _entityData;

    private Rigidbody2D rb;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        GroundCheckPoint = _entityData.GroundCheckPoint;
        GroundCheckRadius = _entityData.GroundCheckRadius;
        GroundCheckMask = _entityData.GroundCheckMask;

        EnviromentCheckPoint = _entityData.EnviromentCheckPoint;
        EnviromentCheckRadius = _entityData.EnviromentCheckRadius;
        EnviromentCheckMask = _entityData.EnviromentCheckMask;

        AttackCheckPoint = _entityData.AttackCheckPoint;
        AttackCheckRadius = _entityData.AttackCheckRadius;
        AttackCheckMask = _entityData.AttackCheckMask;

        rb = _entityData.container.Resolve<Rigidbody2D>();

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
        CheckSurroudings();
    }
    public override void ExitState()
    {

    }
    
    private void CheckSurroudings()
    {
      _entityData.detectedColliders = Physics2D.OverlapCircleAll(EnviromentCheckPoint.position,EnviromentCheckRadius,EnviromentCheckMask);

      _entityData.detectedAttackColiders = Physics2D.OverlapCircleAll(AttackCheckPoint.position,AttackCheckRadius,AttackCheckMask); 

      _entityData.IsGrounded = Physics2D.OverlapCircle(GroundCheckPoint.position,GroundCheckRadius,GroundCheckMask);
      
    }
}
