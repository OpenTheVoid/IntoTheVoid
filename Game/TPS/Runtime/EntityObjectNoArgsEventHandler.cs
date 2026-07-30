// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectNoArgsEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectNoArgsEventHandler : EntityObjectEventHandlerBase
{
  public void Handle()
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.TriggerEvent(this.EventType);
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.gameObject, EntityTools.GetEventName(this.EventType), new Action(this.Handle));
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.gameObject, EntityTools.GetEventName(this.EventType), new Action(this.Handle));
  }
}
