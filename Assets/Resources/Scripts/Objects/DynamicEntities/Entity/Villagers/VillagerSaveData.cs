using UnityEngine;

public class VillagerSaveData : EntitySaveDataFacade
{
    public override string TypeId { get => typeId; }

    private string typeId = "Villager";
}
