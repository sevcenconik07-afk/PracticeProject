using System.Collections.Generic;
using UnityEngine;

public abstract class GrandStateFacade : StateFacade,IStateChangable
{
    public StateFacade DeffaultState { get => deffaultState; }

    protected List<StateFacade> rootStates;

    protected StateFacade currentState;

    protected StateFacade startState;

    protected StateFacade deffaultState;

    public abstract void Init(ObjectDataFacade ObjectData, StateMod stateMod, StateFacade startState, GrandStateFacade parentState);

    public abstract void ToChangeCurrentState(StateFacade NewState, StateMod stateMod);

}
