// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnRemoveBuffCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnRemoveBuffCond : AddOrRemoveBuffCondBase
{
  protected override AddOrRemoveBuffCondBase ChildCopy()
  {
    return (AddOrRemoveBuffCondBase) ReferencePool.Acquire<OnRemoveBuffCond>();
  }

  protected override BuffUnit m_BuffGetter
  {
    get
    {
      EventParams.BuffUnitCache buffUnitCache;
      if (this.beUnit is BuffUnit beUnit && beUnit.TryGetEventArg<EventParams.BuffUnitCache>(BuffTriggerEventType.OnRemoveBuff, out buffUnitCache))
        return buffUnitCache.Buff;
      LogManager.UnitLogError(this.beUnit, $"@策划：获取参数{(Enum) BuffTriggerEventType.OnRemoveBuff}失败，请检查参数");
      return (BuffUnit) null;
    }
  }
}
