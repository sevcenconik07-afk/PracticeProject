
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CallPriority
{
    CallFirst = 1,
    CallSecond = 2,
    CallThird = 3,
    CallFourth = 4,
    CallFive = 5,
}

public class PriorityOfCallBack
{
    public readonly object CallBack;

    public readonly CallPriority CallPriority;

    public PriorityOfCallBack(object CallBack,CallPriority CallPriority)
    {
        this.CallBack = CallBack;
        this.CallPriority = CallPriority;
    }
}
