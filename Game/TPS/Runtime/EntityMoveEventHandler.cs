// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityMoveEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime;

public class EntityMoveEventHandler : EntityEventHandlerBase
{
  public void Handle(int param1, int param2, int param3, int param4, int param5)
  {
    if (this.m_Entity == null)
      return;
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.TrackMovePause:
        this.OnTrackMovePause(param1, param2, param3, param4, param5);
        break;
      case EntitySubTriggerEventType.TrackMoveContinue:
        this.OnTrackMoveContinue(param1, param2, param3, param4, param5);
        break;
    }
  }

  private void OnTrackMovePause(int val1, int val2, int val3, int val4, int val5)
  {
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.TrackMovePause);
  }

  private void OnTrackMoveContinue(int val1, int val2, int val3, int val4, int val5)
  {
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.TrackMoveContinue);
  }

  public override void Unregister()
  {
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.TrackMovePause:
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this.m_Entity, "TrackMovePause", (Handle));
        break;
      case EntitySubTriggerEventType.TrackMoveContinue:
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this.m_Entity, "TrackMoveContinue", (Handle));
        break;
    }
  }

  public override void Register()
  {
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.TrackMovePause:
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this.m_Entity, "TrackMovePause", (Handle));
        break;
      case EntitySubTriggerEventType.TrackMoveContinue:
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this.m_Entity, "TrackMoveContinue", (Handle));
        break;
    }
  }
}
