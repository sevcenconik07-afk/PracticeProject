using System;
using UnityEngine;

[Serializable]
public class PalaceBuildingSaveData : BaseBuildingSaveData
{
    public override string TypeId { get => typeId; }

    public string typeId = "PalaceBuilding";
}
