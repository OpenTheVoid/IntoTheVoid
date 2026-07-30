// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ShowEntityUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ShowEntityUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ShowEntityUpdateEventArgs).GetHashCode();

  public ShowEntityUpdateEventArgs()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => ShowEntityUpdateEventArgs.EventId;

  public int EntityId { get; private set; }

  public Type EntityLogicType { get; private set; }

  public string EntityAssetName { get; private set; }

  public string EntityGroupName { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static ShowEntityUpdateEventArgs Create(GameFramework.Entity.ShowEntityUpdateEventArgs e)
  {
    ShowEntityInfo userData = (ShowEntityInfo) e.UserData;
    ShowEntityUpdateEventArgs entityUpdateEventArgs = ReferencePool.Acquire<ShowEntityUpdateEventArgs>();
    entityUpdateEventArgs.EntityId = e.EntityId;
    entityUpdateEventArgs.EntityLogicType = userData.EntityLogicType;
    entityUpdateEventArgs.EntityAssetName = e.EntityAssetName;
    entityUpdateEventArgs.EntityGroupName = e.EntityGroupName;
    entityUpdateEventArgs.Progress = e.Progress;
    entityUpdateEventArgs.UserData = userData.UserData;
    return entityUpdateEventArgs;
  }

  public override void Clear()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
