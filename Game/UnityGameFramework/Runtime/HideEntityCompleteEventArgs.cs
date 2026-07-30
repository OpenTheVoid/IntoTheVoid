// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.HideEntityCompleteEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class HideEntityCompleteEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (HideEntityCompleteEventArgs).GetHashCode();

  public HideEntityCompleteEventArgs()
  {
    this.EntityId = 0;
    this.EntityAssetName = (string) null;
    this.EntityGroup = (IEntityGroup) null;
    this.UserData = (object) null;
  }

  public override int Id => HideEntityCompleteEventArgs.EventId;

  public int EntityId { get; private set; }

  public string EntityAssetName { get; private set; }

  public IEntityGroup EntityGroup { get; private set; }

  public object UserData { get; private set; }

  public static HideEntityCompleteEventArgs Create(GameFramework.Entity.HideEntityCompleteEventArgs e)
  {
    HideEntityCompleteEventArgs completeEventArgs = ReferencePool.Acquire<HideEntityCompleteEventArgs>();
    completeEventArgs.EntityId = e.EntityId;
    completeEventArgs.EntityAssetName = e.EntityAssetName;
    completeEventArgs.EntityGroup = e.EntityGroup;
    completeEventArgs.UserData = e.UserData;
    return completeEventArgs;
  }

  public override void Clear()
  {
    this.EntityId = 0;
    this.EntityAssetName = (string) null;
    this.EntityGroup = (IEntityGroup) null;
    this.UserData = (object) null;
  }
}
