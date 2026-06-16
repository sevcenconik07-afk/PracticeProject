using TMPro;
using UnityEngine;
using R3;
public class WalllBuilding : BuldingFacade
{
    public override int buildId { get => buildingData.EntityId; }
    public override bool IsUpgrading { get => buildingData.IsUpgrading; }
    public override ObjectDataFacade ObjectData { get => buildingData; }
    
    public bool IsBuilt { get => buildingData.IsBuilt; }

    private EntityStateMachine stateMachine => buildingData.StateMachine;

    [SerializeField] private int BuildingId;
    [SerializeField] private float baseHealth;
    [SerializeField] private float EnviromentCheckRadius;
    [SerializeField] private GameObject BuildGameObject;
    [SerializeField] private Canvas ObjectCanvas;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Transform EnviromentCheckPoint;
    [SerializeField] private LayerMask EnviromentCheckMask, CustomerCheckMask;

    public WallBuldingData buildingData { get; private set; }

    public override void ObjectInitialize()
    {

        buildingData = new WallBuldingData(BuildingId, gameObject);

        LoadObject();

        buildingData.baseHealth = baseHealth;

        buildingData.ObjectCanvas = ObjectCanvas;
        buildingData.priceText = priceText;

        buildingData.EnviromentCheckRadius = EnviromentCheckRadius;
        buildingData.EnviromentCheckPoint = EnviromentCheckPoint;
        buildingData.EnviromentCheckMask = EnviromentCheckMask;

        buildingData.CustomerCheckMask = CustomerCheckMask;

        buildingData.BuildGameObject = BuildGameObject; 
               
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
        buildingData.ToBuildEvent.OnNext(Unit.Default);
    }

    public override void ToGetDamage(float damage)
    {
        buildingData.GetDamageEvent.OnNext(damage);
    }

    public override void ToStartBuild()
    {
        buildingData.ToStartBuildEvent.OnNext(Unit.Default);
    }
}
