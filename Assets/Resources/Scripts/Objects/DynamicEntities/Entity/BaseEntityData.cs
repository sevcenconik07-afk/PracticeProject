using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEntityData : BaseObjectData
{
    public EntityStateMachine StateMachine { get; private set; }

    public EventBus eventBus { get; private set; }

    public DiContainer container { get; private set; }

    public BaseEntityData()
    {
        container = new DiContainer();

        StateMachine = new EntityStateMachine();

        eventBus = new EventBus();
    }
}
