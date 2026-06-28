using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEntity : BaseDynamicObject
{
    protected SaveAndLoad saveAndLoad { get; }


    public BaseEntity()
    {
        saveAndLoad = new SaveAndLoad();
    }


    protected abstract void ToEntitySave(SaveEventType saveEventType);

    protected abstract void ToEntityLoad(LoadEventType loadEventType);
}
