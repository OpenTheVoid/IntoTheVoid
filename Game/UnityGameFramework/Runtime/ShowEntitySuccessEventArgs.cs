// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ShowEntitySuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Entity;
using GameFramework.Event;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ShowEntitySuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ShowEntitySuccessEventArgs).GetHashCode();

  public ShowEntitySuccessEventArgs()
  {
    this.EntityLogicType = (Type) null;
    this.Entity = (UnityGameFramework.Runtime.Entity) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => ShowEntitySuccessEventArgs.EventId;

  public Type EntityLogicType { get; private set; }

  public UnityGameFramework.Runtime.Entity Entity { get; private set; }

  public float Duration { get; private set; }

  public object UserData { get; private set; }

  public static ShowEntitySuccessEventArgs Create(GameFramework.Entity.ShowEntitySuccessEventArgs e)
  {
    ShowEntityInfo userData = (ShowEntityInfo) e.UserData;
    ShowEntitySuccessEventArgs successEventArgs = ReferencePool.Acquire<ShowEntitySuccessEventArgs>();
    successEventArgs.EntityLogicType = userData.EntityLogicType;
    successEventArgs.Entity = (UnityGameFramework.Runtime.Entity) e.Entity;
    successEventArgs.Duration = e.Duration;
    successEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return successEventArgs;
  }

  public override void Clear()
  {
    this.EntityLogicType = (Type) null;
    this.Entity = (UnityGameFramework.Runtime.Entity) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }
}
