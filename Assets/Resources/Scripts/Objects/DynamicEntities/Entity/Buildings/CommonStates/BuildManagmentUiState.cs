using UnityEngine;

public class BuildManagmentUiState : BaseState
{
    private bool isShowPriceUi;

    private BaseBuildingData _entityData;

    public override void Init(BaseObjectData objectData, StateMod stateMod, BaseGrandState parentState)
    {
        _entityData = (BuildingDataFacade)objectData;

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
        
    }

    public override void FixedUpdateState()
    {
         CheckIfShowUi();
    }
    public override void ExitState()
    {

    }

    private void CheckIfShowUi()
    {
        if (_entityData.UpgradeInfos.Count > 0 && !_entityData.IsUpgrading)
        {
            if (_entityData.IsCustomerFind && !isShowPriceUi)
            {
                ToShowPriceUi();
            }
            
        }

        if (isShowPriceUi && (!_entityData.IsCustomerFind||_entityData.IsUpgrading|| _entityData.UpgradeInfos.Count <= 0))
        {
            ToHidePriceUi();

        }
    }

    private void ToShowPriceUi()
    {
        Debug.Log("fa");
        _entityData.priceText.text = _entityData.UpgradeInfos[0].Price.ToString() + " ";
        _entityData.ObjectCanvas?.gameObject.SetActive(true);

        isShowPriceUi = true;
    }
    private void ToHidePriceUi()
    {
        Debug.Log("ff");
        _entityData.ObjectCanvas?.gameObject.SetActive(false); 
        
        isShowPriceUi  = false;
    }
}
