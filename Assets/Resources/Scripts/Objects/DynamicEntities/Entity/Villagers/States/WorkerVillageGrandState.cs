using System.Collections.Generic;
using UnityEngine;

public class WorkerVillageGrandState : GrandStateFacade
{
    private VillagerData ObjectData;

    public override void Init(ObjectDataFacade ObjectData, StateMod stateMod, GrandStateFacade parentState)
    {

        this.ObjectData = (VillagerData)ObjectData;

        rootStates = new List<StateFacade>()
        {
            new VillagerCheckEnviromentState(),new BehaviourWorkerVillageState(),
            new HealthManagmentState()
        };

        deffaultState = new RelaxVillagerState();

        if (startState != null) currentState = startState;
        else ToChangeToDeffaultState();

        foreach (var i in rootStates)
        {
            i.Init(ObjectData, StateMod.UsualStateMod, parentState: this);
        }

        this.ObjectData.IsCanWork = true;

        ToCreatePrefab();

        currentState?.Init(ObjectData, StateMod.UsualStateMod, parentState: this);
    }
    public override void Init(ObjectDataFacade ObjectData, StateMod stateMod, StateFacade startState, GrandStateFacade parentState)
    {
        this.startState = startState;
               
        Init(ObjectData, stateMod, parentState);
    }
    public override void StartState()
    {
        foreach (var i in rootStates)
        {
            i.StartState();
        }

        currentState?.StartState();
    }

    public override void UpdateState()
    {
        foreach (var i in rootStates)
        {
            i.UpdateState();
        }

        currentState?.UpdateState();
    }

    public override void FixedUpdateState()
    {
        foreach (var i in rootStates)
        {
            i.FixedUpdateState();
        }

        currentState?.FixedUpdateState();

    }

    public void ToChangeToDeffaultState()
    {
        if (deffaultState != null) currentState = deffaultState;
    }

    public override void ToChangeCurrentState(StateFacade NewState, StateMod stateMod)
    {
        if (currentState.ToString() != NewState.ToString())
        {
            Debug.Log(NewState);

            currentState?.ExitState();

            currentState = NewState;

            currentState.Init(ObjectData, stateMod, parentState: this);

            currentState.StartState();

        }

    }

    public override void ExitState()
    {
        foreach (var i in rootStates)
        {
            i.ExitState();
        }

        currentState?.ExitState();

        ObjectData.IsCanWork = false;
    }

    private void ToCreatePrefab()
    {
        GameObject GM = Resources.Load<GameObject>(ObjectData.WorkerPrefabPath);

        GM = GameObject.Instantiate(GM, ObjectData.GameObjectTransform.position, Quaternion.identity);

        if (ObjectData.facingDir == 1) GM.transform.Rotate(0, 0, 0);
        else GM.transform.Rotate(0, 180, 0);

        ObjectData.GameObjectTransform.parent = GM.transform;

        GameObject.Destroy(ObjectData.currentPrefabObject.Value);

        ObjectData.currentPrefabObject.Value = GM;

    }
}
