// Decompiled with JetBrains decompiler
// Type: GuildRepairStopComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class GuildRepairStopComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<GuildRepairStopComponent>();
  }

  public override bool OnEnter()
  {
    InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
    if (linkInteractiveUnit == null)
      return false;
    GlobalEvent.DispatchEvent("GuildChangeRepair", (object) new List<int>()
    {
      linkInteractiveUnit.InteractionLevelSht.LinkGuildRoom,
      1
    });
    return true;
  }

  public override bool OnExit() => true;
}
