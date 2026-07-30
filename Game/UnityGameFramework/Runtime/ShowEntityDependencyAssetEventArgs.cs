// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ShowEntityDependencyAssetEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ShowEntityDependencyAssetEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ShowEntityDependencyAssetEventArgs).GetHashCode();

  public ShowEntityDependencyAssetEventArgs()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }

  public override int Id => ShowEntityDependencyAssetEventArgs.EventId;

  public int EntityId { get; private set; }

  public Type EntityLogicType { get; private set; }

  public string EntityAssetName { get; private set; }

  public string EntityGroupName { get; private set; }

  public string DependencyAssetName { get; private set; }

  public int LoadedCount { get; private set; }

  public int TotalCount { get; private set; }

  public object UserData { get; private set; }

  public static ShowEntityDependencyAssetEventArgs Create(GameFramework.Entity.ShowEntityDependencyAssetEventArgs e)
  {
    ShowEntityInfo userData = (ShowEntityInfo) e.UserData;
    ShowEntityDependencyAssetEventArgs dependencyAssetEventArgs = ReferencePool.Acquire<ShowEntityDependencyAssetEventArgs>();
    dependencyAssetEventArgs.EntityId = e.EntityId;
    dependencyAssetEventArgs.EntityLogicType = userData.EntityLogicType;
    dependencyAssetEventArgs.EntityAssetName = e.EntityAssetName;
    dependencyAssetEventArgs.EntityGroupName = e.EntityGroupName;
    dependencyAssetEventArgs.DependencyAssetName = e.DependencyAssetName;
    dependencyAssetEventArgs.LoadedCount = e.LoadedCount;
    dependencyAssetEventArgs.TotalCount = e.TotalCount;
    dependencyAssetEventArgs.UserData = userData.UserData;
    return dependencyAssetEventArgs;
  }

  public override void Clear()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }
}
