// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectInteractEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectInteractEventHandler : EntityObjectEventHandlerBase
{
  public void HandleInteract(int index)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnInteractEventFunc(index);
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.gameObject, "OnEntityInteractEvent", new Action<int>(this.HandleInteract));
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.gameObject, "OnEntityInteractEvent", new Action<int>(this.HandleInteract));
  }
}
