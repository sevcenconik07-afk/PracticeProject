using R3;
using System;
using UnityEngine;

public class BuildBuldingState : StateFacade
{
    private float TimePassed;

    private IStateChangable stateChangable;

    private IDisposable disposable;

    private BuildingsUpgradeInfo buildInfo;

    private JobOrder currentOrder;

    private PalaceBuilding palaceBuilding;

    private BuildingDataFacade _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (BuildingDataFacade)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        palaceBuilding = SceneHandler.linksManager.sceneContainer.Resolve<PalaceBuilding>();

        disposable = _entityData.ToBuildEvent.Subscribe(_ => ToBuild());

        ToMakeBuildOrder();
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
        disposable?.Dispose();
    }

    private void ToMakeBuildOrder()
    {
        if (_entityData.UpgradeInfos.Count > 0)
        {
            buildInfo = _entityData.UpgradeInfos[0];
            currentOrder = new JobOrder(_entityData.EntityId,_entityData.GameObjectTransform);
            palaceBuilding.buildingData.jobOrders.Add(currentOrder);

            _entityData.IsUpgrading = true;
        }
    }

    private void ToBuild()
    {
        TimePassed += Time.deltaTime;

        if (TimePassed >= buildInfo.BuildTime)
        {
            ToFinishBuild();
        }
    }

    private void ToFinishBuild()
    {
        GameObject newBuild = Resources.Load<GameObject>(buildInfo.PrefabPath);

        newBuild = GameObject.Instantiate(newBuild,_entityData.GameObjectTransform.position,Quaternion.identity,_entityData.GameObjectTransform);

        currentOrder.onFinishEvent.OnNext(currentOrder);

        GameObject.Destroy(_entityData.BuildGameObject);

        _entityData.BuildGameObject = newBuild;

        _entityData.currentBuildingInfo = buildInfo;

        _entityData.UpgradeInfos.Remove(buildInfo);

        palaceBuilding.buildingData.jobOrders.Remove(currentOrder);

        _entityData.IsUpgrading = false;    

        stateChangable.ToChangeCurrentState(buildInfo.nextState,StateMod.ForcedStateMod);
    }
}
