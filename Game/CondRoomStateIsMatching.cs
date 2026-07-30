// Decompiled with JetBrains decompiler
// Type: CondRoomStateIsMatching
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class CondRoomStateIsMatching : ConditionBase
{
  public RoomState targetRoomState;
  public EntitySubTriggerEventType Trigger = EntitySubTriggerEventType.OnRoomStateChange;

  public override IConditionComponent Copy()
  {
    CondRoomStateIsMatching roomStateIsMatching = ReferencePool.Acquire<CondRoomStateIsMatching>();
    roomStateIsMatching.targetRoomState = this.targetRoomState;
    roomStateIsMatching.Trigger = this.Trigger;
    return (IConditionComponent) roomStateIsMatching;
  }

  public override bool OnCondition()
  {
    EventParams.RoomBaseCache roomBaseCache;
    if (!(this.beUnit is EntityUnit beUnit) || !beUnit.TryGetSubEventArg<EventParams.RoomBaseCache>(this.Trigger, out roomBaseCache) || roomBaseCache.roomBase != beUnit.RoomBase)
      return false;
    RoomState? curRoomState = roomBaseCache.roomBase?.curRoomState;
    RoomState targetRoomState = this.targetRoomState;
    RoomState? nullable = curRoomState.HasValue ? new RoomState?((curRoomState ?? default) & targetRoomState) : new RoomState?();
    RoomState roomState = RoomState.Null;
    return !((nullable ?? default) == roomState & nullable.HasValue);
  }
}
