// Decompiled with JetBrains decompiler
// Type: TextDestroyHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TextDestroyHandler : ITextDestroyHandler
{
  public event Action OnEntityTriggerEvent;

  public event Action CharacterTriggerEvent;

  public event Action OnAnyTriggerEvent;

  public void RegisterDestroyEvents(
    TextDestroyType destroyType,
    EntityUnit entity,
    GameObject entityGO)
  {
    if ((bool) (UnityEngine.Object) entityGO)
    {
      if ((destroyType & TextDestroyType.OnCharacterEnter) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) entityGO, "OnCharacterEnter", new Action<CharacterObject>(this.CharacterDestroy));
      if ((destroyType & TextDestroyType.OnCharacterStay) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) entityGO, "OnCharacterStay", new Action<CharacterObject>(this.CharacterDestroy));
      if ((destroyType & TextDestroyType.OnCharacterExit) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) entityGO, "OnCharacterExit", new Action<CharacterObject>(this.CharacterDestroy));
    }
    if (entity == null)
      return;
    if ((destroyType & TextDestroyType.OnInteract) != (TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) entity, "OnInteractSuccess", new Action(this.OnInteractDestroy));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "HideEntityUI", (EntityDestroy));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) entity, "OnDestroyMapUIGuid", new Action(this.OnInteractDestroy));
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent1) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent1", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent2) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent2", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent3) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent3", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent4) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent4", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent5) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent5", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent6) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent6", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent7) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent7", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent8) == (TextDestroyType) 0)
      return;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent8", (EntityDestroy));
  }

  public void UnregisterDestroyEvents(
    TextDestroyType destroyType,
    EntityUnit entity,
    GameObject entityGO)
  {
    if ((UnityEngine.Object) entityGO != (UnityEngine.Object) null)
    {
      if ((destroyType & TextDestroyType.OnCharacterEnter) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) entityGO, "OnCharacterEnter", new Action<CharacterObject>(this.CharacterDestroy));
      if ((destroyType & TextDestroyType.OnCharacterStay) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) entityGO, "OnCharacterStay", new Action<CharacterObject>(this.CharacterDestroy));
      if ((destroyType & TextDestroyType.OnCharacterExit) != (TextDestroyType) 0)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) entityGO, "OnCharacterExit", new Action<CharacterObject>(this.CharacterDestroy));
    }
    if (entity == null)
      return;
    if ((destroyType & TextDestroyType.OnInteract) != (TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) entity, "OnInteractSuccess", new Action(this.OnInteractDestroy));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "HideEntityUI", (EntityDestroy));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) entity, "OnDestroyMapUIGuid", new Action(this.OnInteractDestroy));
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent1) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent1", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent2) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent2", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent3) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent3", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent4) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent4", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent5) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent5", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent6) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent6", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent7) != (TextDestroyType) 0)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent7", (EntityDestroy));
    }
    if ((destroyType & TextDestroyType.QuestEntityUniversalEvent8) == (TextDestroyType) 0)
      return;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) entity, "EntityUniversalEvent8", (EntityDestroy));
  }

  private void OnInteractDestroy()
  {
    Action characterTriggerEvent = this.CharacterTriggerEvent;
    if (characterTriggerEvent != null)
      characterTriggerEvent();
    Action onAnyTriggerEvent = this.OnAnyTriggerEvent;
    if (onAnyTriggerEvent == null)
      return;
    onAnyTriggerEvent();
  }

  private void CharacterDestroy(CharacterObject character)
  {
    Action characterTriggerEvent = this.CharacterTriggerEvent;
    if (characterTriggerEvent != null)
      characterTriggerEvent();
    Action onAnyTriggerEvent = this.OnAnyTriggerEvent;
    if (onAnyTriggerEvent == null)
      return;
    onAnyTriggerEvent();
  }

  private void EntityDestroy(int val1, int val2, int val3, int val4, int val5)
  {
    Action entityTriggerEvent = this.OnEntityTriggerEvent;
    if (entityTriggerEvent != null)
      entityTriggerEvent();
    Action onAnyTriggerEvent = this.OnAnyTriggerEvent;
    if (onAnyTriggerEvent == null)
      return;
    onAnyTriggerEvent();
  }
}
