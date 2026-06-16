using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract  class AnimationEventStateBehaviour : StateMachineBehaviour
{

    [Range(0,1)] public float triggerTime;
    

    private bool hasTriggered ;

    private float currentTime;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
        hasTriggered = false;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        currentTime = stateInfo.normalizedTime % 1f;
        

        if (!hasTriggered && currentTime >= triggerTime)
        {
            hasTriggered = true;
            ToNotifyReceiver(animator);
        }
    }

    protected abstract void ToNotifyReceiver(Animator animator);
   
}
