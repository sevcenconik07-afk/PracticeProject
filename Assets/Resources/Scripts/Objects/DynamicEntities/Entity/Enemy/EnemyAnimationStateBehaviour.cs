using UnityEngine;

public class EnemyAnimationStateBehaviour : AnimationEventStateBehaviour
{
    public EnemyData.EnemyAnimTags animTriggerTag;

    protected override void ToNotifyReceiver(Animator animator)
    {
        var reciever = animator.GetComponent<AnimationEventsReciever>();

        reciever.InvokeDisposableEvents(animTriggerTag);
        reciever.InvokeReusableEvents(animTriggerTag);
    }
}
