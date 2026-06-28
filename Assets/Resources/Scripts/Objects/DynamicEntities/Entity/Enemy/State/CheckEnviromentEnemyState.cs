using UnityEngine;

public class CheckEnviromentEnemyState : StateFacade
{
    private float GroundCheckRadius, WallCheckRadius, AttackCheckRadius;

    private Transform GroundCheckPoint, WalllCheckPoint, AttackCheckPoint;

    private LayerMask GroundCheckMask, WallCheckMask, AttackCheckMask;

    private EnemyData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (EnemyData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        GroundCheckPoint = _entityData.GroundCheckPoint;
        GroundCheckRadius = _entityData.GroundCheckRadius;
        GroundCheckMask = _entityData.GroundCheckMask;

        WalllCheckPoint = _entityData.WallCheckPoint;
        WallCheckRadius = _entityData.WallCheckRadius;
        WallCheckMask = _entityData.WallCheckMask;

        AttackCheckPoint = _entityData.AttackCheckPoint;
        AttackCheckRadius = _entityData.AttackCheckRadius;
        AttackCheckMask = _entityData.AttackCheckMask;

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
         _entityData.detectedAttackColliders = Physics2D.OverlapCircleAll(AttackCheckPoint.position, AttackCheckRadius, AttackCheckMask);

        _entityData.detectedBuidableColliders = Physics2D.OverlapCircleAll(WalllCheckPoint.position, WallCheckRadius, WallCheckMask);

        _entityData.IsGrounded = Physics2D.OverlapCircle(GroundCheckPoint.position, GroundCheckRadius, GroundCheckMask);

    }
}
