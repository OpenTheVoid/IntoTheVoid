// Decompiled with JetBrains decompiler
// Type: CheckEntityFlagWhenDestoy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CheckEntityFlagWhenDestoy : ConditionBase
{
  public EntityFlag flag;

  public override bool OnCondition()
  {
    EventParams.EntityUnitCache entityUnitCache;
    return this.flag != EntityFlag.Null && this.beUnit is BuffUnit beUnit && beUnit.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnDestroyEntities, out entityUnitCache) && entityUnitCache.Entity != null && entityUnitCache.Entity.HasEntityFlag(this.flag);
  }

  public override IConditionComponent Copy()
  {
    CheckEntityFlagWhenDestoy entityFlagWhenDestoy = ReferencePool.Acquire<CheckEntityFlagWhenDestoy>();
    entityFlagWhenDestoy.flag = this.flag;
    return (IConditionComponent) entityFlagWhenDestoy;
  }
}
