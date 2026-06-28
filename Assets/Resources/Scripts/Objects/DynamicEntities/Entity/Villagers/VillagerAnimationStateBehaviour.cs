using UnityEngine;

public class VillagerAnimationStateBehaviour : AnimationEventStateBehaviour
{
    public VillagerData.VillagerAnimTags animTriggerTag;

    protected override void ToNotifyReceiver(Animator animator)
    {
        var reciever = animator.GetComponent<AnimationEventsReciever>();

        reciever.InvokeDisposableEvents(animTriggerTag);
        reciever.InvokeReusableEvents(animTriggerTag);
    }
}
