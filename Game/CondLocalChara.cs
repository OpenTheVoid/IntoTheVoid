// Decompiled with JetBrains decompiler
// Type: CondLocalChara
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondLocalChara : ConditionBase
{
  public bool shouldBeLocalChara;

  public override bool IsStateless => true;

  public override IConditionComponent Copy()
  {
    CondLocalChara condLocalChara = ReferencePool.Acquire<CondLocalChara>();
    condLocalChara.shouldBeLocalChara = this.shouldBeLocalChara;
    return (IConditionComponent) condLocalChara;
  }

  public override bool OnCondition(BaseUnit unit)
  {
    if (!(unit is EntityUnit entityUnit))
      return false;
    EventParams.OnTrigger onTrigger;
    if (!entityUnit.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger))
      return false;
    HashSet<Collider> cacheColliders = onTrigger.CacheColliders;
    if (cacheColliders == null)
      return false;
    bool flag = false;
    foreach (Collider collider in cacheColliders)
    {
      if (!((Object) collider == (Object) null) && !((Object) collider.gameObject == (Object) null))
      {
        BeUnit beUnitByCollider = collider.TryGetBeUnitByCollider();
        if (beUnitByCollider == null)
          return true;
        BeUnit ownerFromUnit = ConditionBase.GetOwnerFromUnit(unit);
        BeUnit beUnit = beUnitByCollider;
        if (beUnitByCollider is EntityUnit)
        {
          if (beUnitByCollider.OriginalCreator != null)
            beUnit = beUnitByCollider.OriginalCreator;
          else
            continue;
        }
        if (ownerFromUnit != beUnit && beUnitByCollider.IsLocalPlayer())
          flag = true;
      }
    }
    return this.shouldBeLocalChara ? flag : !flag;
  }

  public override bool OnCondition() => this.OnCondition(this.beUnit);
}
