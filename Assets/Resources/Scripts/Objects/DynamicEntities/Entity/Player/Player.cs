using UnityEngine;
using TMPro;


public class Player : BaseEntity,IDamagable
{
    public override BaseObjectData ObjectData { get => playerData;}

    private EntityStateMachine stateMachine => playerData.StateMachine;

    [SerializeField] private int PlayerId;
    [SerializeField] private float baseDamage;
    [SerializeField] private float baseSpeed, runSpeed;
    [SerializeField] private float GroundCheckRadius, EnviromentCheckRadius, AttackCheckRadius;
    [SerializeField] private Transform ThrowPoint, GroundCheckPoint, EnviromentCheckPoint,AttackCheckPoint;
    [SerializeField] private LayerMask GroundCheckMask, EnviromentCheckMask, AttackCheckMask;
    [SerializeField] private TextMeshProUGUI CoinTextUI;

    public PlayerData playerData { get; private set; }

    public override void ObjectInitialize()
    {
        
        playerData = new PlayerData(PlayerId,gameObject);

        LoadObject();
        // Segment example1 begin
        Animator animator = GetComponent<Animator>();
        playerData.container.RegisterInstance(animator);

        AnimationEventsReciever animationEventsReciever = GetComponent<AnimationEventsReciever>();
        playerData.container.RegisterInstance(animationEventsReciever);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        playerData.container.RegisterInstance(rb);
        // Segment example1 end
        playerData.baseSpeed = baseSpeed;
        playerData.runSpeed = runSpeed;

        playerData.baseDamage = baseDamage;

        playerData.facingDir = 1;

        playerData.GroundCheckRadius = GroundCheckRadius;
        playerData.EnviromentCheckRadius = EnviromentCheckRadius;
        playerData.AttackCheckRadius = AttackCheckRadius;

        playerData.ThrowPoint = ThrowPoint;
        playerData.EnviromentCheckPoint = EnviromentCheckPoint;
        playerData.GroundCheckPoint = GroundCheckPoint; 
        playerData.AttackCheckPoint = AttackCheckPoint;

        playerData.GroundCheckMask = GroundCheckMask;
        playerData.EnviromentCheckMask = EnviromentCheckMask;
        playerData.AttackCheckMask = AttackCheckMask;

        playerData.CoinTextUI = CoinTextUI;

        SceneHandler.linksManager.sceneContainer.RegisterInstance(this);

        playerData.StateMachine?.Initialize(playerData, playerData.deffaultState);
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
        playerData.ToChangeSaveData(saveAndLoad.Load(playerData.PlayerSaveData, GetObjectPath())); ;
    }

    protected override void SaveObject()
    {
        saveAndLoad.Save(playerData.PlayerSaveData, GetObjectPath()); ;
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
        return SceneHandler.linksManager.GamePath + "/" + PlayerId;
    }
        
    private void OnEnable()
    {
        
        playerData.eventBus.Subscribe<SaveEventType>(ToEntitySave, CallPriority.CallFirst);
        playerData.eventBus.Subscribe<LoadEventType>(ToEntityLoad, CallPriority.CallFirst);
    }

    private void OnDisable()
    {
        playerData.eventBus.UnSubscribe<SaveEventType>(ToEntitySave);
        playerData.eventBus.UnSubscribe<LoadEventType>(ToEntityLoad);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(GroundCheckPoint.position,GroundCheckRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(EnviromentCheckPoint.position,EnviromentCheckRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(AttackCheckPoint.position,AttackCheckRadius);
    }

    public void ToGetDamage(float damage)
    {
        playerData.ToGetDamageEvent.OnNext(damage);
    }
}
