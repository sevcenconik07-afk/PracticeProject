using UnityEngine;
using R3;

public class JobOrder 
{
    public readonly int BuildId;

    public readonly Transform BuildPose;

    public readonly Subject<JobOrder> onFinishEvent = new();

    public readonly Subject<JobOrder> onCancelationEvent = new();

    public JobOrder(int BuildId, Transform buildPose)
    {
        this.BuildId = BuildId;
        BuildPose = buildPose;
    }
}
