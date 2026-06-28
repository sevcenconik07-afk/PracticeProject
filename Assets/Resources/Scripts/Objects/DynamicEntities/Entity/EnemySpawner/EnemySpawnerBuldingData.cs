using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerBuldingData : EntityDataFacade
{
    public override ObjectSaveDataFacade ObjectSaveData { get => buildingSaveData; }

    public Transform GameObjectTransform { get; private set; }
    public StateFacade deffaultState { get; private set; }
    public GameObject currentGameObject { get; private set; }

    public EnemySpawnerBulding spawnerBulding { get; private set; }
    public EnemySpawnerBuldingSaveData buildingSaveData { get; private set; }

    public readonly GameObject SpawnEnemyPrefab;

    public int SpawnLimit;

    public EnemySpawnerBuldingData(int BuildingId, GameObject currentGameObject, EnemySpawnerBulding spawnerBulding)
    {
        buildingSaveData = new EnemySpawnerBuldingSaveData() { ObjectId = BuildingId };

        SpawnEnemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy");

        deffaultState = new EnemySpawnerBuldingGrandState();

        this.currentGameObject = currentGameObject;

        GameObjectTransform = currentGameObject.transform;

        this.spawnerBulding = spawnerBulding;
    }

    public void ToChangeSaveData(EnemySpawnerBuldingSaveData buildingSaveData)
    {
        this.buildingSaveData = buildingSaveData;
    }
}
