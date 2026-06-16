using UnityEngine;

public class BuildingCheckEnviromentState : StateFacade
{
    private float  EnviromentCheckRadius;

    private Transform EnviromentCheckPoint;

    private LayerMask EnviromentCheckMask,CustomerCheckMask;

    private BuildingDataFacade _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (BuildingDataFacade)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        EnviromentCheckPoint = _entityData.EnviromentCheckPoint;
        EnviromentCheckRadius = _entityData.EnviromentCheckRadius;
        EnviromentCheckMask = _entityData.EnviromentCheckMask;

        CustomerCheckMask = _entityData.CustomerCheckMask;
        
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
        _entityData.IsCustomerFind = Physics2D.OverlapCircle(EnviromentCheckPoint.position, EnviromentCheckRadius, CustomerCheckMask);

    }
}
