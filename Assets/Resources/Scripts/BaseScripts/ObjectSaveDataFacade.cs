using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public abstract class ObjectSaveDataFacade 
{
    public int ObjectId { get; set; }

    public abstract string TypeId { get; }
        
    public string PrefabPath { get; set; }

   
}
