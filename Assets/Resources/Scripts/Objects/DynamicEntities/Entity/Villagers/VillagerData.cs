using System.Collections.Generic;
using UnityEngine;
using R3;
using ObservableCollections;


public class VillagerData : EntityDataFacade
{
    public enum VillagerAnimTags
    {
       FinalWorkAnim,
       GetHitAnim
    }


    public override ObjectSaveDataFacade ObjectSaveData { get => VillagerSaveData; }

    public ObservableList<string> coins { get; private set; }

    public Transform GameObjectTransform { get; private set; }

    public Villager villager { get; private set; }

    public VillagerSaveData VillagerSaveData { get; private set; }

    public StateFacade deffaultState { get; private set; }

    public GameObject currentGameObject { get; private set; }
       
    public ReactiveProperty<GameObject> currentPrefabObject  { get; private set; } = new();

    public ReactiveProperty<Animator> animator { get; private set; } = new();

    public ReactiveProperty<AnimationEventsReciever> animationEventsReciever { get; private set;} = new();

    public ReactiveProperty<Rigidbody2D> rb { get; private set; } = new();


    public bool IsGrounded,IsCanWork;

    public readonly string homellessPrefabPath,WorkerPrefabPath;
       
    public readonly string MoveAnimKey, RunAnimKey, WorkAnimKey,GetHitAnimKey,HideAnimKey;

    public readonly int HirePrice;

    public Vector2 MovDir;

    public float facingDir;

    public float baseSpeed, runSpeed;

    public float baseHealth;

    public float GroundCheckRadius, EnviromentCheckRadius, WorkCheckRadius, DangerCheckRadius;

    public ISpawner spawner;

    public JobOrder currentOrder;

    public Collider2D[] detectedColliders,detectedBuidableColliders,detectedDangerColliders,detectedMoneyColliders;
      
    public Transform GroundCheckPoint, EnviromentCheckPoint, WorkCheckPoint;

    public LayerMask GroundCheckMask, EnviromentCheckMask,WorkCheckMask,
                     DangerCheckMask,MoneyCheckMask;

    public readonly Subject<float> ToGetDamageEvent = new();

    public readonly Subject<Unit> ToHireEvent = new();

    public readonly Subject<JobOrder> ToGetOrder = new();

    public VillagerData(int VillagerId, GameObject currentGameObject,Villager villager)
    {
        VillagerSaveData = new VillagerSaveData() { ObjectId = VillagerId };
                
        this.currentGameObject = currentGameObject;

        GameObjectTransform = currentGameObject.transform;

        this.villager = villager;

        deffaultState = new HomelessVillageGrandState();

        HirePrice = 1;

        MoveAnimKey = "IsMov";

        RunAnimKey = "IsRun";

        WorkAnimKey = "IsWork";

        GetHitAnimKey = "Hit";

        HideAnimKey = "IsHide";

        homellessPrefabPath = "Prefabs/HomelessVillager";
        WorkerPrefabPath = "Prefabs/WorkerVillager";

        coins = new();
    }

    public void ToChangeSaveData(VillagerSaveData villagerSaveData)
    {
        VillagerSaveData = villagerSaveData;
    }
}
