using System.Collections;
using UnityEngine;

public class EnemySpawnEnemySpawnerBuldingState : StateFacade
{
    private int spawnLimit;

    private Transform spawnPoint;

    private GameObject spawnedGameObject;

    private IStateChangable stateChangable;

    private EnemySpawnerBuldingData _entityData;

    private EventBus eventBus;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (EnemySpawnerBuldingData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        if (parentState != null) stateChangable = parentState;
        else stateChangable = _entityData.StateMachine;

        spawnLimit = _entityData.SpawnLimit;

        spawnPoint = _entityData.GameObjectTransform;

        eventBus = SceneHandler.linksManager.sceneContainer.Resolve<EventBus>();

        eventBus.Subscribe<WeatherChangedEvent>(Spawn,CallPriority.CallFirst);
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
        
    }

    public override void FixedUpdateState()
    {

    }
    public override void ExitState()
    {
        eventBus.UnSubscribe<WeatherChangedEvent>(Spawn);
    }

    private void Spawn(WeatherChangedEvent weatherChangedEvent)
    {
        Debug.Log(_entityData.spawnerBulding.didStart);
        _entityData.spawnerBulding.StartCoroutine(ToSpawnEnemy());
       
    }

    private IEnumerator ToSpawnEnemy()
    {
        for (float i = spawnLimit; i > 0;i--)
        {

            spawnedGameObject = GameObject.Instantiate(_entityData.SpawnEnemyPrefab, spawnPoint.position, Quaternion.identity);

            if (spawnedGameObject.TryGetComponent(out Enemy enemy))
            {
                enemy.ToGetSpawnerObject(_entityData.currentGameObject);
            }
            else
            {
                GameObject.Destroy(spawnedGameObject);
            }

            yield return new WaitForSeconds(1);
        }
    }
}
 
