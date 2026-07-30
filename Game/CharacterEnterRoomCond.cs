// Decompiled with JetBrains decompiler
// Type: CharacterEnterRoomCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CharacterEnterRoomCond : ConditionBase
{
  public RoomFlag roomFlag;

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit) || beUnit.TryGetEventArg<EventParams.IntCache>(BuffTriggerEventType.OnCharacterEnterRoom, out EventParams.IntCache _))
      return false;
    LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnCharacterEnterRoom}参数失败，请检查配置");
    return false;
  }

  public override IConditionComponent Copy()
  {
    CharacterEnterRoomCond characterEnterRoomCond = ReferencePool.Acquire<CharacterEnterRoomCond>();
    characterEnterRoomCond.roomFlag = this.roomFlag;
    return (IConditionComponent) characterEnterRoomCond;
  }
}
