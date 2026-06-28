using UnityEngine;

public class BuildingsUpgradeInfo
{
    public readonly string PrefabPath;

    public readonly int Price;

    public readonly float BuildTime;

    public readonly BaseState nextState;
    public BuildingsUpgradeInfo(string PrefabPath, int Price, float BuildTime, BaseState nextState)
    {
        this.PrefabPath = PrefabPath;
        this.Price = Price;
        this.BuildTime = BuildTime;
        this.nextState = nextState; 
    }
}



    