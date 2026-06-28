using System.Collections.Generic;
using UnityEngine;

public class WallBuldingData : BuildingDataFacade
{
    public override ObjectSaveDataFacade ObjectSaveData { get => buildingSaveData; }

    public WallBuldingSaveData buildingSaveData { get; private set; }

    public bool IsBuilt;

    public WallBuldingData(int BuildingId, GameObject currentGameObject)
    {
        buildingSaveData = new WallBuldingSaveData() { ObjectId = BuildingId };

        UpgradeInfos = new List<BuildingsUpgradeInfo>()
        {
           new BuildingsUpgradeInfo("Prefabs/WallLevel2", 2, 2f,new BuildWallState())
        };

        IsBuilt = false;
        Level = 0;

        deffaultState = new WallGrandBuildingState();

        this.currentGameObject = currentGameObject;

        GameObjectTransform = currentGameObject.transform;
    }

    public void ToChangeSaveData(WallBuldingSaveData buildingSaveData)
    {
        this.buildingSaveData = buildingSaveData;
    }
}
