using System.Collections.Generic;
using UnityEngine;
using R3;
using ObservableCollections;
using TMPro;

public abstract class BuildingDataFacade : EntityDataFacade
{
    public List<BuildingsUpgradeInfo> UpgradeInfos { get; set; }

    public Transform GameObjectTransform { get; protected set; }
     
    public StateFacade deffaultState { get; protected set; }

    public GameObject currentGameObject { get; protected set; }


    public int Level;

    public float baseHealth;
    
    public float EnviromentCheckRadius;

    public bool IsUpgrading,IsCustomerFind;

    public BuildingsUpgradeInfo currentBuildingInfo;

    public Collider2D[] detectedColliders;

    public GameObject BuildGameObject;

    public Transform  EnviromentCheckPoint;

    public LayerMask EnviromentCheckMask,CustomerCheckMask;

    public Canvas ObjectCanvas;

    public TextMeshProUGUI priceText;

    public Subject<float> GetDamageEvent = new();

    public readonly Subject<Unit> ToBuildEvent = new();

    public readonly Subject<Unit> ToStartBuildEvent = new();
}
