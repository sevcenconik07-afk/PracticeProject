using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateMachineFacade : IStateChangable
{
    public StateFacade DeffaultState { get => deffaultState; }

    private ObjectDataFacade ObjectData;

    private StateFacade currentState;

    private StateFacade deffaultState;

    public virtual void Initialize(ObjectDataFacade ObjectData,StateFacade deffaultState,StateFacade startState = null)
    {
        
        this.ObjectData = ObjectData;

        this.deffaultState = deffaultState;

        if (startState != null) currentState = startState;
        else ToChangeToDeffaultState();

        currentState?.Init(ObjectData,StateFacade.StateMod.UsualStateMod);
    }
    
    public virtual void StartStateMachine()
    {
       currentState?.StartState();
    }

    public virtual void UpdateStateMachine()
    {
      currentState?.UpdateState();
    }

    public virtual void FixedUpdateStateMachine()
    {
      currentState?.FixedUpdateState();
    }
    public virtual void ExitStateMachine()
    {
        currentState?.ExitState();
    }    
    public virtual void ToChangeToDeffaultState()
    {
        if (deffaultState != null) currentState = deffaultState;
    }

    public virtual void ToChangeCurrentState(StateFacade NewState,StateFacade.StateMod stateMod)
    {
        if (currentState.ToString() != NewState.ToString()) 
        {
            Debug.Log(NewState);

            currentState?.ExitState();

            currentState = NewState;

            currentState.Init(ObjectData, stateMod);

            currentState.StartState();

        }

    }
}
