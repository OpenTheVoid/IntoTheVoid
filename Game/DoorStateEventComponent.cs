// Decompiled with JetBrains decompiler
// Type: DoorStateEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
public class DoorStateEventComponent : EntityComponentBase
{
  public RoomState spawnerEffectState;
  public RoomState RecEffectState;
  private RoomBase roomBase;
  private static readonly int Unlock = Animator.StringToHash(nameof (Unlock));
  private static readonly int Lock = Animator.StringToHash(nameof (Lock));

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    DoorStateEventComponent stateEventComponent = ReferencePool.Acquire<DoorStateEventComponent>();
    stateEventComponent.spawnerEffectState = this.spawnerEffectState;
    stateEventComponent.RecEffectState = this.RecEffectState;
    return (IComponent) stateEventComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.roomBase = this.m_Entity.RoomBase;
    if (this.roomBase != null)
      return true;
    Debug.LogError((object) $"DoorStateEventComponent 组件配置错误 没有对应的房间信息 uid={this.m_Entity.UID} name= m_Entity.beObject.name");
    return false;
  }

  public void RoomStateEvent(RoomBase room)
  {
  }

  public override bool OnExit() => true;
}
