using UnityEngine;

public interface IHireable 
{
    int HirePrice { get; }

    void ToHire();
}
