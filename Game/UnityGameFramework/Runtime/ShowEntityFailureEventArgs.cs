// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ShowEntityFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ShowEntityFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ShowEntityFailureEventArgs).GetHashCode();

  public ShowEntityFailureEventArgs()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => ShowEntityFailureEventArgs.EventId;

  public int EntityId { get; private set; }

  public Type EntityLogicType { get; private set; }

  public string EntityAssetName { get; private set; }

  public string EntityGroupName { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static ShowEntityFailureEventArgs Create(GameFramework.Entity.ShowEntityFailureEventArgs e)
  {
    ShowEntityInfo userData = (ShowEntityInfo) e.UserData;
    ShowEntityFailureEventArgs failureEventArgs = ReferencePool.Acquire<ShowEntityFailureEventArgs>();
    failureEventArgs.EntityId = e.EntityId;
    failureEventArgs.EntityLogicType = userData.EntityLogicType;
    failureEventArgs.EntityAssetName = e.EntityAssetName;
    failureEventArgs.EntityGroupName = e.EntityGroupName;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.EntityId = 0;
    this.EntityLogicType = (Type) null;
    this.EntityAssetName = (string) null;
    this.EntityGroupName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
