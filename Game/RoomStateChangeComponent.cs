// Decompiled with JetBrains decompiler
// Type: RoomStateChangeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class RoomStateChangeComponent : EntityComponentBase
{
  public RoomState targetRoomState;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    RoomStateChangeComponent stateChangeComponent = ReferencePool.Acquire<RoomStateChangeComponent>();
    stateChangeComponent.targetRoomState = this.targetRoomState;
    return (IComponent) stateChangeComponent;
  }

  public override bool OnEnter()
  {
    RoomBase roomBase = this.m_Entity?.RoomBase;
    if (roomBase == null)
    {
      LogManager.LogError($"组件配置错误 没有对应的房间信息 uid={this.m_Entity.UID} name= m_Entity.beObject.name");
      return false;
    }
    roomBase.SetRoomState(this.targetRoomState);
    return true;
  }
}
