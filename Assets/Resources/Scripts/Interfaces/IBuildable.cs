using UnityEngine;

public interface  IBuildable 
{
    int buildId { get; }

    bool IsUpgrading { get; }

    bool IsCanBuild();

    int BuildPrice();

    void ToBuild();

    void ToStartBuild();
}
