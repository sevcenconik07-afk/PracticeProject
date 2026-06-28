using UnityEngine;

public interface IStateChangable
{
    StateFacade DeffaultState { get;}
    void ToChangeCurrentState(StateFacade NewState, StateFacade.StateMod stateMod);
}
