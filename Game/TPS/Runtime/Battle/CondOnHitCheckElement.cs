// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnHitCheckElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnHitCheckElement : ConditionBase
{
  public BuffTriggerEventType BuffTriggerEventType;

  public override bool OnCondition() => false;

  public override IConditionComponent Copy()
  {
    CondOnHitCheckElement onHitCheckElement = ReferencePool.Acquire<CondOnHitCheckElement>();
    onHitCheckElement.BuffTriggerEventType = this.BuffTriggerEventType;
    return (IConditionComponent) onHitCheckElement;
  }
}
