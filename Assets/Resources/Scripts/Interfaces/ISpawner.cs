using System.Collections.Generic;
using UnityEngine;

public interface ISpawner
{
   List<GameObject> spawnedObjects { get; }

    Transform leftPoint {  get; }
    Transform rightPoint { get; }
}
