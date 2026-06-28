using UnityEngine;

public class EnemySaveData : BaseEntitySaveData
{
    public override string TypeId { get => typeId; }

    private string typeId = "Enemy";
}
