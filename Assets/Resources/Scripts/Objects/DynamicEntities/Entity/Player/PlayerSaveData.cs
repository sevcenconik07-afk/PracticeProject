using UnityEngine;
using System;

[Serializable]
public class PlayerSaveData : BaseEntitySaveData
{
    public override string TypeId { get => typeId;}

    public string TestSaveString = "Lor";

    private string typeId = "Player";
}
