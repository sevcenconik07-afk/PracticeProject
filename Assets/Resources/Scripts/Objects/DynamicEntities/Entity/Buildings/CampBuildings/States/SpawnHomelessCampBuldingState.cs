using System;
using System.Collections.Generic;
using UnityEngine;
using R3;



public class SpawnHomelessCampBuldingState : StateFacade
{
    private int spawnLimit;

    private float currentTimer;
        
    
    private Transform leftSpawnPoint,rightSpawnPoint;

    private GameObject spawnedGameObject;

    private List<IDisposable> disposables;
        
    private IStateChangable stateChangable;

    private CampBuildingData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (CampBuildingData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        currentTimer = _entityData.SpawnTime;
        spawnLimit = _entityData.SpawnLimit;

        rightSpawnPoint = _entityData.rightPoint;
        leftSpawnPoint = _entityData.leftPoint;
    }

    public override void StartState()
    {
        if (currentStateMod == StateMod.ForcedStateMod)
        {
            UpdateState();
        }
    }

    public override void UpdateState()
    {
        CheckIfSpawn();
    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {
       
    }

    private void CheckIfSpawn()
    {
        currentTimer -= Time.deltaTime;

        if (currentTimer <= 0)
        {
            Spawn();
            currentTimer = _entityData.SpawnTime;
        }
    }

    private void Spawn()
    {
        for (int i = spawnLimit;i > 0;i--)
        {
            if (_entityData.SpawnedObjects.Count < spawnLimit)
            {
               
                if (i % 2 == 0)
                {
                    spawnedGameObject = GameObject.Instantiate(_entityData.SpawnVillagerPrefab,rightSpawnPoint.position,Quaternion.identity);
                          
                }
                else
                {
                    spawnedGameObject = GameObject.Instantiate(_entityData.SpawnVillagerPrefab,leftSpawnPoint.position,Quaternion.identity);
                                        
                }

                if (spawnedGameObject.TryGetComponent(out ISpawnable spawnable))
                {
                    spawnable.ToGetSpawner(_entityData.campBulding);
                    _entityData.SpawnedObjects.Add(spawnedGameObject);
                }
                else
                {
                    GameObject.Destroy(spawnedGameObject);
                }
                
            }
        }
    }


}
