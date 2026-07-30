// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityUIEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime;

public class EntityUIEventHandler : EntityEventHandlerBase
{
  public void HandleShowUI(int param1, int param2, int param3, int param4, int param5)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnEntityShowUIEvent);
  }

  public override void Unregister()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this.m_Entity, "EntityUI", (HandleShowUI));
  }

  public override void Register()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this.m_Entity, "EntityUI", (HandleShowUI));
  }
}
