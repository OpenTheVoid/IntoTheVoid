// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectDropEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectDropEventHandler : EntityObjectEventHandlerBase
{
  public void HandleInteract(BeUnit beUnit)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnDropFunc(beUnit);
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) this.gameObject, "OnDropTriggerEnter", new Action<BeUnit>(this.HandleInteract));
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) this.gameObject, "OnDropTriggerEnter", new Action<BeUnit>(this.HandleInteract));
  }
}
