// Decompiled with JetBrains decompiler
// Type: CondRoomEnemyClear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CondRoomEnemyClear : ConditionBase
{
  public EntityTriggerType Trigger = EntityTriggerType.EntityEventTrigger;

  public override IConditionComponent Copy()
  {
    CondRoomEnemyClear condRoomEnemyClear = ReferencePool.Acquire<CondRoomEnemyClear>();
    condRoomEnemyClear.Trigger = this.Trigger;
    return (IConditionComponent) condRoomEnemyClear;
  }

  public override bool OnCondition() => this.beUnit is EntityUnit;
}
