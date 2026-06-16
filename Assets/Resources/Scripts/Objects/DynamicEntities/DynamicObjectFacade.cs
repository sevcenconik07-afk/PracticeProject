using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DynamicObjectFacade : ObjectFacade
{ 
    protected abstract void ObjectUpdate();



    protected abstract void ObjectFixedUpdate();
   
}
