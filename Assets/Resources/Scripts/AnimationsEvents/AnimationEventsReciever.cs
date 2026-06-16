using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;



public class AnimationEventsReciever : MonoBehaviour
{
   private Dictionary<string, Action> disposableAnimEvents = new Dictionary<string, Action>();
   private Dictionary<string, Action> reusableAnimEvents = new Dictionary<string, Action>();

   public void AddToDisposableEvents(Enum actionEnum, Action receiver)
   {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString(); 

        if (disposableAnimEvents.ContainsKey(actionType))
        {          
            if (!disposableAnimEvents[actionType].GetInvocationList().Contains(receiver))
            {
                disposableAnimEvents[actionType] += receiver;
            }
                        
        }
        else 
        {
            disposableAnimEvents.Add(actionType, new Action(receiver));
        }
   }

   public void RemoveFromDisposableEvents(Enum actionEnum, Action currentAction)
   {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString();

        if (disposableAnimEvents.ContainsKey(actionType))
        {
            if (disposableAnimEvents[actionType].GetInvocationList().Contains(currentAction))
            {
                disposableAnimEvents[actionType] -= currentAction;
            }

        }

   }

   public  void AddToReusableEvents(Enum actionEnum, Action receiver)
   {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString();

        if (reusableAnimEvents.ContainsKey(actionType))
        {
            if (!reusableAnimEvents[actionType].GetInvocationList().Contains(receiver))
            {
                reusableAnimEvents[actionType] += receiver;
            }

        }
        else
        {
            reusableAnimEvents.Add(actionType, new Action(receiver));
        }
   }

   public void RemoveFromReusableEvents(Enum actionEnum, Action currentAction)
   {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString();

        if (reusableAnimEvents.ContainsKey(actionType))
        {
            if (reusableAnimEvents[actionType].GetInvocationList().Contains(currentAction))
            {
                reusableAnimEvents[actionType] -= currentAction;
            }

        }
   }
    public void InvokeDisposableEvents(Enum actionEnum)
    {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString();

        if (disposableAnimEvents.ContainsKey(actionType))
        {
           disposableAnimEvents[actionType]?.Invoke();

           disposableAnimEvents[actionType] = null;

           disposableAnimEvents.Remove(actionType);
        }

    }

   public void InvokeReusableEvents(Enum actionEnum)
   {
        string actionType = actionEnum.GetType() + "." + actionEnum.ToString();

        if (reusableAnimEvents.ContainsKey(actionType))
        {
            reusableAnimEvents[actionType]?.Invoke();
            
        }
    }
}
