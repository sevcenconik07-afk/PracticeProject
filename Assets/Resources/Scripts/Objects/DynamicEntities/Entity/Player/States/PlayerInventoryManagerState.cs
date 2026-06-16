using System.Linq;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEditor.Experimental.GraphView;

public class PlayerInventoryManagerState : StateFacade
{
    private IBuildable buildable;

    private PlayerData _entityData;

    private InputAction throwInputAction,takeInputAction;

    private Transform ThrowPoint;

    public override void Init(ObjectDataFacade objectData, StateMod stateMod, GrandStateFacade parentState)
    {
        _entityData = (PlayerData)objectData;

        this.parentState = parentState;

        currentStateMod = stateMod;

        throwInputAction = _entityData.inputActions.KeyBoard.Throw;
        takeInputAction = _entityData.inputActions.KeyBoard.Take;

        ThrowPoint = _entityData.ThrowPoint;

        _entityData.CoinTextUI.text = _entityData.coinsLinks.Count.ToString();
        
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
        InputCheck();

    }

    public override void FixedUpdateState()
    {
        CheckOnBuild();
    }
    public override void ExitState()
    {

    }

    private void InputCheck()
    {
        if (buildable != null && buildable.IsCanBuild())
        {

            if (throwInputAction.WasPressedThisFrame())
            {
                if (_entityData.coinsLinks.Count >= buildable.BuildPrice())
                {
                    Debug.Log(buildable.BuildPrice());
                    for (int i = 0; i < buildable.BuildPrice();i++)
                    {
                        Debug.Log(i);
                        _entityData.coinsLinks.RemoveAt(0);
                        
                    }

                    _entityData.CoinTextUI.text = _entityData.coinsLinks.Count.ToString();

                    buildable.ToStartBuild();

                    buildable = null;


                }

            }
        }
        else
        {
            if (throwInputAction.WasPressedThisFrame())
            {
                ToThrowCoin();
            }
        }

        if (takeInputAction.WasPressedThisFrame())
        {
            CheckIfFindCoin();
        }
    }

    private void CheckIfFindCoin()
    {
        if (_entityData.detectedColliders.Length > 0)
        {
            foreach (var i in _entityData.detectedColliders)
            {
                if (i.TryGetComponent(out Coin coin))
                {
                    ToTakeCoin(coin);
                   
                }
            }
        }
    }
    private void CheckOnBuild()
    {
        if (_entityData.detectedColliders.Length > 0 ) 
        {
            foreach (var i in _entityData.detectedColliders)
            {
                if (i.TryGetComponent(out IBuildable buildabl))
                {
                    
                    buildable = buildabl;
                    break;
                }
                else
                {
                    
                    var bd =  i.GetComponentInParent<IBuildable>();

                    if (bd != null) 
                    { 
                        buildable = bd; break;
                    }
                    else buildable = null;
                }
               
            }

            
        }
        else
        {
            buildable = null;
        }
        
    }
        
    private void ToTakeCoin(Coin coin)
    {
        _entityData.coinsLinks.Add(coin.ToGetCoin());
        _entityData.MoneyAmount += coin.value;

        _entityData.CoinTextUI.text = _entityData.coinsLinks.Count.ToString();
    }

    private void ToThrowCoin()
    {
        if (_entityData.coinsLinks.Count > 0)
        {
            var coinLink = _entityData.coinsLinks[0];
            var coin = Resources.Load<Coin>(coinLink);
            GameObject.Instantiate(coin,ThrowPoint.position,Quaternion.identity);

            _entityData.coinsLinks.Remove(coinLink);
                     
            _entityData.CoinTextUI.text = _entityData.coinsLinks.Count.ToString();
        }
    }
}
