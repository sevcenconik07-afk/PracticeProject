using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseObject : MonoBehaviour
{
   

    public virtual  BaseObjectData ObjectData { get;}

    public abstract void ObjectInitialize();
    

    protected abstract void ObjectStart();

    protected abstract void LoadObject();

    protected abstract void SaveObject();

    
    
}
