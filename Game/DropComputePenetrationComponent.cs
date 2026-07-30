// Decompiled with JetBrains decompiler
// Type: DropComputePenetrationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DropComputePenetrationComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<DropComputePenetrationComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj != (Object) null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityObject>("OnDropEntityCreate", this.m_EntityObj);
    return true;
  }

  public override bool OnExit() => true;
}
