using R3;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public abstract class BaseObjectData
{

    public abstract BaseObjectSaveData ObjectSaveData { get;}  
    
    public int EntityId => ObjectSaveData.ObjectId;
    public string TypeId => ObjectSaveData.TypeId;
    
}
