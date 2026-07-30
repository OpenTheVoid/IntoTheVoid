// Decompiled with JetBrains decompiler
// Type: CondEntityFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CondEntityFlag : ConditionBase
{
  public EntityFlag flag;
  public EntityTriggerType Trigger = EntityTriggerType.OnEnter;

  public override IConditionComponent Copy()
  {
    CondEntityFlag condEntityFlag = ReferencePool.Acquire<CondEntityFlag>();
    condEntityFlag.flag = this.flag;
    condEntityFlag.Trigger = this.Trigger;
    return (IConditionComponent) condEntityFlag;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is EntityUnit beUnit))
      return false;
    Collider collider = (Collider) null;
    EventParams.OnTrigger onTrigger;
    if (beUnit.TryGetEventArg<EventParams.OnTrigger>(this.Trigger, out onTrigger))
      collider = onTrigger.CacheColliders.First<Collider>();
    if ((Object) collider == (Object) null)
      return false;
    EntityObject component = collider.GetComponent<EntityObject>();
    return !((Object) component == (Object) null) && component.beUnit != null && !component.beUnit.isDestroyed && component.beUnit.HasEntityFlag(this.flag);
  }
}
