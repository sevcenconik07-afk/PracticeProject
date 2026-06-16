using R3;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public abstract class ObjectDataFacade 
{

    public abstract ObjectSaveDataFacade ObjectSaveData { get;}  
    
    public int EntityId => ObjectSaveData.ObjectId;
    public string TypeId => ObjectSaveData.TypeId;
    
}
