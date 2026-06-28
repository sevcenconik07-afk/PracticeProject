using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectFacade : MonoBehaviour
{
   

    public virtual  ObjectDataFacade ObjectData { get;}

    public abstract void ObjectInitialize();
    

    protected abstract void ObjectStart();

    protected abstract void LoadObject();

    protected abstract void SaveObject();

    
    
}
