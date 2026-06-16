using System;
using UnityEngine;
using R3;

public class BuildWallState : StateFacade
{
    private float health;

    private IStateChangable stateChangable;

    private IDisposable disposable,disposable2;

    private  WallBuldingData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (WallBuldingData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        health = _entityData.baseHealth;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        _entityData.IsBuilt = true;

        disposable = _entityData.ToStartBuildEvent.Subscribe(_ => BuildRequest());
        disposable2 = _entityData.GetDamageEvent.Subscribe(d => GetDamage(d));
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
        _entityData.IsBuilt = false;

        disposable?.Dispose();
        disposable2?.Dispose();
    }
    private void GetDamage(float damage)
    {
        health -= damage;
        Debug.Log("damage");
        if (health <= 0)
        {

            GameObject newBuild = Resources.Load<GameObject>("Prefabs/WallLevel1");

            newBuild = GameObject.Instantiate(newBuild, _entityData.GameObjectTransform.position, Quaternion.identity, _entityData.GameObjectTransform);

            GameObject.Destroy(_entityData.BuildGameObject);

            _entityData.BuildGameObject = newBuild;

            _entityData.IsUpgrading = false;

            _entityData.UpgradeInfos.Insert(0,_entityData.currentBuildingInfo);

            BuildRequest();
        }
    }
    private void BuildRequest()
    {

        stateChangable.ToChangeCurrentState(new BuildBuldingState(), StateMod.ForcedStateMod);
    }
}
