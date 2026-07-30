// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectCharacterEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectCharacterEventHandler : EntityObjectEventHandlerBase
{
  private void HandleCharacterEnter(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnCharacterEnterFuc(characterObject);
  }

  private void HandleCharacterEnterImmediate(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnCharacterEnterImmediateFuc(characterObject);
  }

  private void HandleCharacterStay(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnCharacterStayFuc(characterObject);
  }

  private void HandleCharacterExit(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnCharacterExitFunc(characterObject);
  }

  public override void Unregister()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnCharacterEnter:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterEnter));
        break;
      case EntityTriggerType.OnCharacterStay:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterStay));
        break;
      case EntityTriggerType.OnCharacterExit:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterExit));
        break;
      case EntityTriggerType.OnCharacterEnterImmediate:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterEnterImmediate));
        break;
    }
  }

  public override void Register()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnCharacterEnter:
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterEnter));
        break;
      case EntityTriggerType.OnCharacterStay:
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterStay));
        break;
      case EntityTriggerType.OnCharacterExit:
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterExit));
        break;
      case EntityTriggerType.OnCharacterEnterImmediate:
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.gameObject, eventName, new Action<CharacterObject>(this.HandleCharacterEnterImmediate));
        break;
    }
  }
}
