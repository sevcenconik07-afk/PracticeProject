using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundGrandState : BaseGrandState
{
    private PlayerData ObjectData;

    public override void Init(BaseObjectData ObjectData, StateMod stateMod, BaseGrandState parentState)
    {

        this.ObjectData = (PlayerData)ObjectData;

        rootStates = new List<StateFacade>() 
        { new InputPlayerState(),new PlayerCheckEnviromentState(),
          new PlayerInventoryManagerState() ,new PlayerHealthManagmentState()
        };

        deffaultState = new PlayerMovemenState();

        if (startState != null) currentState = startState;
        else ToChangeToDeffaultState();

        foreach (var i in rootStates)
        {
            i.Init(ObjectData, StateMod.UsualStateMod, parentState: this);
        }

        currentState.Init(ObjectData, StateMod.UsualStateMod, parentState: this);
    }
    public override void Init(BaseObjectData ObjectData, StateMod stateMod, StateFacade startState, BaseGrandState parentState)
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
    }
}
