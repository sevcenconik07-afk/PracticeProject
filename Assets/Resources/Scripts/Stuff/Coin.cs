using UnityEngine;

public class Coin : MonoBehaviour
{
    [field: SerializeField] public int value { get; private set; }

    [field: SerializeField] private string prefab;

   
    public string ToGetCoin()
    {
        Destroy(gameObject);
        return prefab;
    }
}
