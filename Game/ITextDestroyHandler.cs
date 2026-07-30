// Decompiled with JetBrains decompiler
// Type: ITextDestroyHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface ITextDestroyHandler
{
  void RegisterDestroyEvents(TextDestroyType destroyType, EntityUnit entity, GameObject entityGO);

  void UnregisterDestroyEvents(TextDestroyType destroyType, EntityUnit entity, GameObject entityGO);

  event Action OnEntityTriggerEvent;

  event Action CharacterTriggerEvent;

  event Action OnAnyTriggerEvent;
}
