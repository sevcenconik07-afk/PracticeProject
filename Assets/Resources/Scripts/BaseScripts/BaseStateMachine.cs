using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseStateMachine : IStateChangable
{
    public BaseState DeffaultState { get => deffaultState; }

    private BaseObjectData ObjectData;

    private BaseState currentState;

    private BaseState deffaultState;

    public virtual void Initialize(BaseObjectData ObjectData,BaseState deffaultState,BaseState startState = null)
    {
        
        this.ObjectData = ObjectData;

        this.deffaultState = deffaultState;

        if (startState != null) currentState = startState;
        else ToChangeToDeffaultState();

        currentState?.Init(ObjectData,BaseState.StateMod.UsualStateMod);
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

    public virtual void ToChangeCurrentState(BaseState NewState,BaseState.StateMod stateMod)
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
