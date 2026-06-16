using UnityEngine;

public class PlayerAnimationStateBehaviour : AnimationEventStateBehaviour
{
    public PlayerData.PlayerAnimTags animTriggerTag;

    protected override void ToNotifyReceiver(Animator animator)
    {
        var reciever = animator.GetComponent<AnimationEventsReciever>();

        reciever.InvokeDisposableEvents(animTriggerTag);
        reciever.InvokeReusableEvents(animTriggerTag);
    }
}
