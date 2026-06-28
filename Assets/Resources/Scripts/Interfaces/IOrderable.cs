using UnityEngine;

public interface IOrderable
{
    bool IsBusy();

    void ToGetOrdrer(JobOrder jobOrder);

}
