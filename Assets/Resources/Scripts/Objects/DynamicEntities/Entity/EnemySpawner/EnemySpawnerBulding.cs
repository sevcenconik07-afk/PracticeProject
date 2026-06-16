using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemySpawnerBulding : EntityFacade
{
    public override ObjectDataFacade ObjectData { get => buildingData; }
    
    private EntityStateMachine stateMachine => buildingData.StateMachine;

    [SerializeField] private int BuildingId;
    [SerializeField] private int SpawnLimit;
    [SerializeField] private float EnviromentCheckRadius;
    [SerializeField] private GameObject BuildGameObject;
    [SerializeField] private Transform EnviromentCheckPoint;
    [SerializeField] private LayerMask EnviromentCheckMask;

    public EnemySpawnerBuldingData buildingData { get; private set; }


    public override void ObjectInitialize()
    {

        buildingData = new EnemySpawnerBuldingData(BuildingId, gameObject,this);

        LoadObject();
                
        buildingData.SpawnLimit = SpawnLimit;
        
        buildingData.StateMachine?.Initialize(buildingData, buildingData.deffaultState);
    }


    public void Awake()
    {
        ObjectInitialize();
    }
    public void Start()
    {
        ObjectStart();
    }

    public void FixedUpdate()
    {
        ObjectFixedUpdate();
    }

    public void Update()
    {
        ObjectUpdate();
    }


    protected override void ObjectStart()
    {
        stateMachine?.StartStateMachine();
    }
    protected override void ObjectFixedUpdate()
    {
        stateMachine?.FixedUpdateStateMachine();
    }

    protected override void ObjectUpdate()
    {
        stateMachine?.UpdateStateMachine();
    }
    protected override void LoadObject()
    {
        buildingData.ToChangeSaveData(saveAndLoad.Load(buildingData.buildingSaveData, GetObjectPath())); ;
    }

    protected override void SaveObject()
    {
        saveAndLoad.Save(buildingData.buildingSaveData, GetObjectPath()); ;
    }

    protected override void ToEntityLoad(LoadEventType loadEventType)
    {
        LoadObject();
    }

    protected override void ToEntitySave(SaveEventType saveEventType)
    {
        SaveObject();
    }

    public string GetObjectPath()
    {
        return SceneHandler.linksManager.GamePath + "/" + BuildingId;
    }

    private void OnEnable()
    {


    }

    private void OnDisable()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(EnviromentCheckPoint.position, EnviromentCheckRadius);
    }

  
}
