using System.Collections.Generic;
using UnityEngine;

public class CampBuildingData : BuildingDataFacade
{
    public override ObjectSaveDataFacade ObjectSaveData { get => buildingSaveData; }

    public CampBuildingSaveData buildingSaveData { get; private set; }
    
    public List<GameObject> SpawnedObjects { get; private set; }

    public CampBuilding campBulding;

    public readonly GameObject SpawnVillagerPrefab;

    public int SpawnLimit;

    public float SpawnTime;

    public Transform rightPoint, leftPoint;

    public CampBuildingData(int BuildingId, GameObject currentGameObject,CampBuilding campBulding)
    {
        buildingSaveData = new CampBuildingSaveData() { ObjectId = BuildingId };

        UpgradeInfos = new List<BuildingsUpgradeInfo>();

        SpawnedObjects = new List<GameObject>();

        SpawnVillagerPrefab = Resources.Load<GameObject>("Prefabs/Villager");

        Level = 0;

        deffaultState = new CampGrandBuldingState();

        this.currentGameObject = currentGameObject;

        this.campBulding = campBulding;

        GameObjectTransform = currentGameObject.transform;
    }

    public void ToChangeSaveData(CampBuildingSaveData buildingSaveData)
    {
        this.buildingSaveData = buildingSaveData;
    }
}
