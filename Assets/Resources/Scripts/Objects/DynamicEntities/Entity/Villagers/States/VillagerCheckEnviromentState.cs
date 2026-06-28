using UnityEngine;
using R3;

public class VillagerCheckEnviromentState : StateFacade
{
    private float GroundCheckRadius, EnviromentCheckRadius, WorkCheckRadius, DangerCheckRadius;

    private Transform GroundCheckPoint, EnviromentCheckPoint, WorkCheckPoint;

    private LayerMask GroundCheckMask, EnviromentCheckMask, WorkCheckMask, DangerCheckMask,MoneyCheckMask;

    private VillagerData _entityData;

    private Rigidbody2D rb;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (VillagerData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        GroundCheckPoint = _entityData.GroundCheckPoint;
        GroundCheckRadius = _entityData.GroundCheckRadius;
        GroundCheckMask = _entityData.GroundCheckMask;

        EnviromentCheckPoint = _entityData.EnviromentCheckPoint;
        EnviromentCheckRadius = _entityData.EnviromentCheckRadius;
        EnviromentCheckMask = _entityData.EnviromentCheckMask;

        WorkCheckPoint = _entityData.WorkCheckPoint;
        WorkCheckRadius = _entityData.WorkCheckRadius;
        WorkCheckMask = _entityData.WorkCheckMask;

        DangerCheckRadius = _entityData.DangerCheckRadius;
        DangerCheckMask = _entityData.DangerCheckMask;

        MoneyCheckMask = _entityData.MoneyCheckMask;

        _entityData.rb.Subscribe(r => { rb = r; });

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
        _entityData.detectedColliders = Physics2D.OverlapCircleAll(EnviromentCheckPoint.position, EnviromentCheckRadius, EnviromentCheckMask);

        _entityData.detectedDangerColliders = Physics2D.OverlapCircleAll(EnviromentCheckPoint.position, DangerCheckRadius, DangerCheckMask);

        _entityData.detectedBuidableColliders = Physics2D.OverlapCircleAll(WorkCheckPoint.position, WorkCheckRadius, WorkCheckMask);

        _entityData.detectedMoneyColliders = Physics2D.OverlapCircleAll(EnviromentCheckPoint.position, EnviromentCheckRadius, MoneyCheckMask);

        _entityData.IsGrounded = Physics2D.OverlapCircle(GroundCheckPoint.position, GroundCheckRadius, GroundCheckMask);

    }
}
