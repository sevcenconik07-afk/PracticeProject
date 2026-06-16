using System;
using UnityEngine;

public class Enemy : EntityFacade,IDamagable
{
    public override ObjectDataFacade ObjectData { get => enemyData; }
    private EntityStateMachine stateMachine => enemyData.StateMachine;

    [SerializeField] private int EnemyId;
    [SerializeField] private float baseSpeed, runSpeed;
    [SerializeField] private float baseHealth;
    [SerializeField] private float baseDamage;
    [SerializeField] private float GroundCheckRadius, WallCheckRadius, AttackCheckRadius;
    [SerializeField] private Transform GroundCheckPoint, WallCheckPoint, AttackCheckPoint;
    [SerializeField] private LayerMask GroundCheckMask, WallCheckMask, AttackCheckMask;

    public EnemyData enemyData { get; private set; }

    public override void ObjectInitialize()
    {

        enemyData = new EnemyData(EnemyId, gameObject);

        LoadObject();

        Animator animator = GetComponent<Animator>();
        enemyData.container.RegisterInstance(animator);

        AnimationEventsReciever animationEventsReciever = GetComponent<AnimationEventsReciever>();
        enemyData.container.RegisterInstance(animationEventsReciever);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        enemyData.container.RegisterInstance(rb);

        enemyData.baseSpeed = baseSpeed;
        enemyData.runSpeed = runSpeed;

        enemyData.baseHealth = baseHealth;
        enemyData.baseDamage = baseDamage;
        enemyData.facingDir = 1;

        enemyData.GroundCheckRadius = GroundCheckRadius;
        enemyData.WallCheckRadius = WallCheckRadius;
        enemyData.AttackCheckRadius = AttackCheckRadius;
        
        enemyData.WallCheckPoint = WallCheckPoint;
        enemyData.GroundCheckPoint = GroundCheckPoint;
        enemyData.AttackCheckPoint = AttackCheckPoint;

        enemyData.GroundCheckMask = GroundCheckMask;
        enemyData.WallCheckMask =  WallCheckMask;
        enemyData.AttackCheckMask = AttackCheckMask;
                
        enemyData.StateMachine?.Initialize(enemyData, enemyData.deffaultState);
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
        enemyData.ToChangeSaveData(saveAndLoad.Load(enemyData.EnemySaveData, GetObjectPath())); ;
    }

    protected override void SaveObject()
    {
        saveAndLoad.Save(enemyData.EnemySaveData, GetObjectPath()); ;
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
        return SceneHandler.linksManager.GamePath + "/" + enemyData.TypeId + "/" + EnemyId;
    }

    public void ToGetDamage(float damage)
    {
        enemyData.ToGetDamageEvent.OnNext(damage);
    }
    
    private void OnEnable()
    {


    }

    private void OnDisable()
    {

    }
    private void OnDestroy()
    {
       
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(GroundCheckPoint.position, GroundCheckRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(WallCheckPoint.position, WallCheckRadius);
        Gizmos.color = Color.bisque;
        Gizmos.DrawWireSphere(AttackCheckPoint.position, AttackCheckRadius);
    }
        

    public void ToGetSpawnerObject(GameObject spawnerObject)
    {
        enemyData.spawner = spawnerObject;
    }
}