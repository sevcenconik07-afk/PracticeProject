using R3;
using UnityEngine;

public class EnemyData : EntityDataFacade
{
    public enum EnemyAnimTags
    {
        FinalAnimAttack,
        DeathAnim,
        HitAnim
    }


    public override ObjectSaveDataFacade ObjectSaveData { get => EnemySaveData; }

    public Transform GameObjectTransform { get; private set; }

    public EnemySaveData EnemySaveData { get; private set; }

    public StateFacade deffaultState { get; private set; }

    public GameObject currentGameObject { get; private set; }
     

    public bool IsGrounded;

    public readonly string RunAnimKey, AttackAnimKey,DeathAnimKey,HitAnimKey;

    public Vector2 MovDir;

    public float facingDir;

    public float baseSpeed, runSpeed;

    public float baseHealth;

    public float baseDamage;

    public float GroundCheckRadius, WallCheckRadius, AttackCheckRadius;

    public GameObject spawner;
        
    public Collider2D[] detectedBuidableColliders, detectedAttackColliders;

    public Transform GroundCheckPoint, WallCheckPoint, AttackCheckPoint;

    public LayerMask GroundCheckMask, WallCheckMask,AttackCheckMask;

    public readonly Subject<float> ToGetDamageEvent = new();

    public readonly Subject<float> TimeChangedEvent = new();

    public EnemyData(int EnemyId, GameObject currentGameObject)
    {
        EnemySaveData = new EnemySaveData() { ObjectId = EnemyId};

        this.currentGameObject = currentGameObject;

        GameObjectTransform = currentGameObject.transform;

        deffaultState = new EnemyGrandState();

        RunAnimKey = "IsRun";

        AttackAnimKey = "Attack";

        DeathAnimKey = "Death";

        HitAnimKey = "Hit";
    }

    public void ToChangeSaveData(EnemySaveData enemySaveData)
    {
        EnemySaveData = enemySaveData;
    }
}
