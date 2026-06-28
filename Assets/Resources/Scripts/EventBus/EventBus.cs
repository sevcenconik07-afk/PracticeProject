using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



public class EventBus 
{
    public readonly Dictionary<string, List<PriorityOfCallBack>> CallBacks;

    public EventBus()
    {
        CallBacks = new Dictionary<string,List<PriorityOfCallBack>>();   
    }

    public void Subscribe<T>(Action<T> CallBack,CallPriority priority) 
    {
        string key = typeof(T).Name;

        if (CallBacks.ContainsKey(key) && !CallBacks[key].Any(i => i.CallBack.Equals(CallBack)))
        {
            CallBacks[key].Add(new PriorityOfCallBack(CallBack,priority));
         
        }
        else
        {
            
            CallBacks.Add(key, new List<PriorityOfCallBack>() {new PriorityOfCallBack(CallBack, priority)});
            
        }

        CallBacks[key] = CallBacks[key].OrderByDescending(x => x.CallPriority).ToList();
    }

    public void UnSubscribe<T>(Action<T> CallBack)
    {
        string key = typeof(T).Name;
                   
        if (CallBacks.ContainsKey(key) && CallBacks[key].Any(i => i.CallBack.Equals(CallBack)))
        {
            var deleteCallBack = CallBacks[key].First(x => x.CallBack.Equals(CallBack));
                
            CallBacks[key].Remove(deleteCallBack);

            
            
        }
        else
        {
            Debug.Log("UnSubcribeExeption");
        }
    }

    public void Invoke<T>(T Signal)
    {
        string key = typeof(T).Name;

        if (CallBacks.ContainsKey(key))
        {
            Debug.Log(key);
            foreach (var obj in CallBacks[key])
            {
               var callback =  obj.CallBack as Action<T>;
                
                callback?.Invoke(Signal);   
            }
        }
        else
        {
            Debug.Log("InvokeExeption");
        }
    }
}
