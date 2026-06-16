using R3;
using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class PlayerData : EntityDataFacade
{

    public enum PlayerAnimTags
    {
       FinalAnimAttack,
       DeathAnim,
       HitAnim
    }


    public override ObjectSaveDataFacade ObjectSaveData { get => PlayerSaveData;}

    public List<string> coinsLinks { get; private set; }

    public Transform GameObjectTransform { get; private set; }

    public PlayerSaveData PlayerSaveData { get; private set; }
    
    public PlayerInputAction inputActions { get; private set; }

    public StateFacade deffaultState { get; private set; }
      
    public GameObject currentGameObject { get; private set; }


    public bool IsGrounded;

    public int MoneyAmount;

    public readonly string MoveAnimKey, RunAnimKey,AttackAnimKey,DeathAnimKey,HitAnimKey;

    public Vector2 MovDir;
         
    public float facingDir;

    public float baseDamage;

    public float baseSpeed,runSpeed;
    
    public float GroundCheckRadius, EnviromentCheckRadius,AttackCheckRadius;

    public Collider2D[] detectedColliders,detectedAttackColiders;

    public Transform ThrowPoint, GroundCheckPoint, EnviromentCheckPoint,AttackCheckPoint;

    public LayerMask GroundCheckMask, EnviromentCheckMask,AttackCheckMask;

    public TextMeshProUGUI CoinTextUI;

    public readonly Subject<float> ToGetDamageEvent = new();

    public PlayerData(int PlayerId, GameObject currentGameObject)
    {
       PlayerSaveData = new PlayerSaveData() { ObjectId = PlayerId};

       coinsLinks = new List<string>(); 

       deffaultState = new PlayerGroundGrandState();

       inputActions = new PlayerInputAction();

       this.currentGameObject = currentGameObject;

       GameObjectTransform = currentGameObject.transform;

       MoveAnimKey = "IsMov";

       RunAnimKey = "IsRun";

       AttackAnimKey = "Attack";

       DeathAnimKey = "Death";

        HitAnimKey = "Hit";

       inputActions.Enable();
    }

    public void ToChangeSaveData(PlayerSaveData playerSaveData) 
    {
        PlayerSaveData = playerSaveData;
    }

}


