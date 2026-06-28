using System.Collections.Generic;
using UnityEngine;
using R3;
using ObservableCollections;

public class PalaceBuildingData : BuildingDataFacade
{
    public override ObjectSaveDataFacade ObjectSaveData { get => buildingSaveData; }

    public PalaceBuildingSaveData buildingSaveData { get; private set; }
    public List<JobOrder> jobOnTreatOrders { get; private set; }
    public List<JobOrder> jobOrders { get; private set; }

    public Transform rightPoint, leftPoint;

    public PalaceBuildingData(int BuildingId, GameObject currentGameObject)
    {
        buildingSaveData = new PalaceBuildingSaveData() { ObjectId = BuildingId};

        UpgradeInfos = new List<BuildingsUpgradeInfo>()
        {
          new BuildingsUpgradeInfo("Prefabs/PalaceLevel2",4,2f,new BasePalaceState())
        };

        jobOrders = new List<JobOrder>();

        jobOnTreatOrders = new List<JobOrder>();

        Level = 0;

        deffaultState = new BasePalaceGrandState(); 

        this.currentGameObject = currentGameObject;

        GameObjectTransform = currentGameObject.transform;
    }

    public void ToChangeSaveData(PalaceBuildingSaveData buildingSaveData)
    {
        this.buildingSaveData = buildingSaveData;
    }
}
