using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityFacade : DynamicObjectFacade
{
    protected SaveAndLoad saveAndLoad { get; }


    public EntityFacade()
    {
        saveAndLoad = new SaveAndLoad();
    }


    protected abstract void ToEntitySave(SaveEventType saveEventType);

    protected abstract void ToEntityLoad(LoadEventType loadEventType);
}
