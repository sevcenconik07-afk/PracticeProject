using UnityEngine;
using System;

[Serializable]
public class PlayerSaveData : EntitySaveDataFacade
{
    public override string TypeId { get => typeId;}

    public string TestSaveString = "Lor";

    private string typeId = "Player";
}
