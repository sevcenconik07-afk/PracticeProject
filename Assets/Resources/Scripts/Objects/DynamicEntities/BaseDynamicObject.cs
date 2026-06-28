using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseDynamicObject : BaseObject
{ 
    protected abstract void ObjectUpdate();



    protected abstract void ObjectFixedUpdate();
   
}
