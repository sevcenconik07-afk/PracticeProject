using UnityEngine;

public class EnemySaveData : EntitySaveDataFacade
{
    public override string TypeId { get => typeId; }

    private string typeId = "Villager";
}
