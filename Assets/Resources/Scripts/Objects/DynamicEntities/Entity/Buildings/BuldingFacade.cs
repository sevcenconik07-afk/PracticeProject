using UnityEngine;

public abstract class BuldingFacade : EntityFacade,IDamagable,IBuildable
{
    public abstract int buildId { get; } 
    public abstract bool IsUpgrading { get; }
    public abstract void ToBuild();
    public abstract void ToStartBuild();
    
    public abstract int BuildPrice();

    public abstract bool IsCanBuild();
    public abstract void ToGetDamage(float damage);

}
