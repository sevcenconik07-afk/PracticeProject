using NUnit.Framework;
using ObservableCollections;
using System;
using R3;
using UnityEngine;
using System.Collections.Generic;

public class OrderTreatmentPalaceState : StateFacade 
{
    private List<IDisposable> disposables;

    private PalaceBuildingData _entityData;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PalaceBuildingData)objectData;

        disposables = new List<IDisposable>();

        this.parentState = parentState;

        currentStateMod = stateMod;
            
    }

    public override void StartState()
    {
        if (currentStateMod == StateMod.ForcedStateMod)
        {
            UpdateState();
        }
    }

    public override void UpdateState()
    {
        ToTreatOrder();
    }

    public override void FixedUpdateState()
    {
        
    }
    public override void ExitState()
    {
        disposables.ForEach(d => d.Dispose());
        disposables.Clear();
    }
    private void ToTreatOrder()
    {
        if (_entityData.jobOrders.Count > 0)
        {
           var order = _entityData.jobOrders[0];
           foreach (var i in GameObject.FindObjectsByType<Villager>(FindObjectsSortMode.None))
           {
              if (i is IOrderable orderable)
              {
                  if (!orderable.IsBusy())
                  {
                    orderable.ToGetOrdrer(order);
                    _entityData.jobOnTreatOrders.Add(order);
                    _entityData.jobOrders.Remove(order);
                    order.onFinishEvent.Subscribe(_ => { _entityData.jobOnTreatOrders.Remove(_); }).AddTo(disposables);
                    order.onCancelationEvent.Subscribe(_ => 
                    {
                      if (_entityData.jobOnTreatOrders.Contains(_))
                      {
                         _entityData.jobOnTreatOrders.Remove(order);
                         _entityData.jobOrders.Add(order);
                      }

                    }).AddTo(disposables);

                    break;
                  }
              }

           }
        }
    }

    

}
