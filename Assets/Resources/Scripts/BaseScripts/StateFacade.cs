using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateFacade 
{
    public enum StateMod
    {
       UsualStateMod,
       ForcedStateMod
    }

    public StateMod currentStateMod { get; protected set; }

    protected GrandStateFacade parentState;

    public abstract void Init(ObjectDataFacade objectData,StateMod stateMod,GrandStateFacade parentState = null);

    public abstract void StartState();
    
    public abstract void UpdateState();

    public abstract void FixedUpdateState();


    public abstract void ExitState();
}
