using UnityEngine;
using R3;
using System;

public class Villager : EntityFacade,IDamagable,IHireable,IOrderable,ISpawnable
{
    public override ObjectDataFacade ObjectData { get => villagerData; }
    public int HirePrice => villagerData.HirePrice;
    private EntityStateMachine stateMachine => villagerData.StateMachine;

    [SerializeField] private int VillagerId;
    [SerializeField] private float baseSpeed, runSpeed;
    [SerializeField] private float baseHealth;
    [SerializeField] private float GroundCheckRadius, EnviromentCheckRadius, WorkCheckRadius, DangerCheckRadius;
    [SerializeField] private GameObject prefabGameObject;
    [SerializeField] private Transform GroundCheckPoint, EnviromentCheckPoint, WorkCheckPoint;
    [SerializeField] private LayerMask GroundCheckMask, EnviromentCheckMask, WorkCheckMask, DangerCheckMask,MoneyCheckMask;

    public VillagerData villagerData { get; private set; }

    private IDisposable disposable;

    private EventBus eventBus;

    public override void ObjectInitialize()
    {

        villagerData = new VillagerData(VillagerId, gameObject,this);

        LoadObject();
                
        villagerData.baseSpeed = baseSpeed;
        villagerData.runSpeed = runSpeed;

        villagerData.baseHealth = baseHealth;

        villagerData.facingDir = 1;

        villagerData.GroundCheckRadius = GroundCheckRadius;
        villagerData.EnviromentCheckRadius = EnviromentCheckRadius;
        villagerData.WorkCheckRadius = WorkCheckRadius;
        villagerData.DangerCheckRadius = DangerCheckRadius;
                
        villagerData.EnviromentCheckPoint = EnviromentCheckPoint;
        villagerData.GroundCheckPoint = GroundCheckPoint;
        villagerData.WorkCheckPoint = WorkCheckPoint;

        villagerData.GroundCheckMask = GroundCheckMask;
        villagerData.EnviromentCheckMask = EnviromentCheckMask;
        villagerData.WorkCheckMask = WorkCheckMask;
        villagerData.DangerCheckMask = DangerCheckMask;
        villagerData.MoneyCheckMask = MoneyCheckMask;

        disposable = villagerData.currentPrefabObject.Subscribe(i => 
        {
            var animator = i.GetComponent<Animator>();
            villagerData.animator.Value = animator;

            var animationEventsReciever = i.GetComponent<AnimationEventsReciever>();
            villagerData.animationEventsReciever.Value = animationEventsReciever;

            var rb = i.GetComponent<Rigidbody2D>();
            villagerData.rb.Value = rb;

        });

        villagerData.currentPrefabObject.Value = prefabGameObject;

        villagerData.StateMachine?.Initialize(villagerData, villagerData.deffaultState);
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
        villagerData.ToChangeSaveData(saveAndLoad.Load(villagerData.VillagerSaveData, GetObjectPath())); ;
    }

    protected override void SaveObject()
    {
        saveAndLoad.Save(villagerData.VillagerSaveData, GetObjectPath()); ;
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
        return SceneHandler.linksManager.GamePath + "/" + villagerData.TypeId + "/" + VillagerId;
    }

    public void ToGetDamage(float damage)
    {
        villagerData.ToGetDamageEvent.OnNext(damage);
    }
    public void ToHire()
    {
        villagerData.ToHireEvent.OnNext(Unit.Default);
    }
    public bool IsBusy()
    {
      if (villagerData.currentOrder != null)
      {
         return true;
      }
      else if (!villagerData.IsCanWork)
      {
            return true;
      }
       
      return false; 
    }

    public void ToGetOrdrer(JobOrder jobOrder)
    {
        Debug.Log("dtffk");
        villagerData.ToGetOrder.OnNext(jobOrder);
    }

    public void ToGetSpawner(ISpawner spawner )
    {
        villagerData.spawner = spawner;
    }

    private void OnEnable()
    {

        
    }

    private void OnDisable()
    {
       
    }
    private void OnDestroy()
    {
        disposable.Dispose();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(GroundCheckPoint.position, GroundCheckRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(EnviromentCheckPoint.position, EnviromentCheckRadius);
        Gizmos.color = Color.bisque;
        Gizmos.DrawWireSphere(EnviromentCheckPoint.position, DangerCheckRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(WorkCheckPoint.position, WorkCheckRadius);
    }

}
