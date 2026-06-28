using System.Collections.Generic;
using UnityEngine;

public abstract class GrandStateFacade : BaseState,IStateChangable
{
    public BaseState DeffaultState { get => deffaultState; }

    protected List<BaseState> rootStates;

    protected BaseState currentState;

    protected BaseState startState;

    protected BaseState deffaultState;

    public abstract void Init(BaseObjectData ObjectData, StateMod stateMod, BaseState startState, BaseGrandState parentState);

    public abstract void ToChangeCurrentState(BaseState NewState, StateMod stateMod);

}
