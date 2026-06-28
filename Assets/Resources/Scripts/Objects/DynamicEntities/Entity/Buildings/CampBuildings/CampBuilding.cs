using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CampBuilding : BuldingFacade,ISpawner
{
    public override int buildId { get => buildingData.EntityId; }
    public override bool IsUpgrading { get => buildingData.IsUpgrading; }
    public override ObjectDataFacade ObjectData { get => buildingData; }
    public List<GameObject> spawnedObjects { get => buildingData.SpawnedObjects; }
    public Transform leftPoint { get => buildingData.leftPoint; }
    public Transform rightPoint { get => buildingData.rightPoint; }

    private EntityStateMachine stateMachine => buildingData.StateMachine;

    [SerializeField] private int BuildingId;
    [SerializeField] private int SpawnLimit;
    [SerializeField] private float baseHealth;
    [SerializeField] private float SpawnTime;
    [SerializeField] private float EnviromentCheckRadius;
    [SerializeField] private GameObject BuildGameObject;
    [SerializeField] private Canvas ObjectCanvas;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Transform RightPoint, LeftPoint;
    [SerializeField] private Transform EnviromentCheckPoint;
    [SerializeField] private LayerMask EnviromentCheckMask, CustomerCheckMask;

    public CampBuildingData buildingData { get; private set; }


    public override void ObjectInitialize()
    {

        buildingData = new CampBuildingData(BuildingId, gameObject,this);

        LoadObject();

        buildingData.baseHealth = baseHealth;

        buildingData.SpawnTime = SpawnTime;
        buildingData.SpawnLimit = SpawnLimit;

        buildingData.ObjectCanvas = ObjectCanvas;
        buildingData.priceText = priceText;

        buildingData.EnviromentCheckRadius = EnviromentCheckRadius;
        buildingData.EnviromentCheckPoint = EnviromentCheckPoint;
        buildingData.EnviromentCheckMask = EnviromentCheckMask;

        buildingData.CustomerCheckMask = CustomerCheckMask;

        buildingData.rightPoint = RightPoint;
        buildingData.leftPoint = LeftPoint; 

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

    public override bool IsCanBuild()
    {
        return buildingData.UpgradeInfos.Count > 0 && !buildingData.IsUpgrading;
    }
    public override int BuildPrice()
    {
        if (buildingData.UpgradeInfos.Count > 0)
        {
            return buildingData.UpgradeInfos[0].Price;
        }

        return 0;
    }
    public override void ToBuild()
    {
        
    }

    public override void ToGetDamage(float damage)
    {
        
    }

    public override void ToStartBuild()
    {
        
    }
}
