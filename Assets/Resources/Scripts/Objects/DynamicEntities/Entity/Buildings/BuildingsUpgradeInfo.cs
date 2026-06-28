using UnityEngine;

public class BuildingsUpgradeInfo
{
    public readonly string PrefabPath;

    public readonly int Price;

    public readonly float BuildTime;

    public readonly StateFacade nextState;
    public BuildingsUpgradeInfo(string PrefabPath, int Price, float BuildTime, StateFacade nextState)
    {
        this.PrefabPath = PrefabPath;
        this.Price = Price;
        this.BuildTime = BuildTime;
        this.nextState = nextState; 
    }
}



    