using System;
using UnityEngine;

[Serializable]
public class PalaceBuildingSaveData : BuildingSaveDataFacade
{
    public override string TypeId { get => typeId; }

    public string typeId = "PalaceBuilding";
}
