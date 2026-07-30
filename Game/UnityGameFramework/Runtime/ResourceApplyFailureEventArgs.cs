// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceApplyFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceApplyFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceApplyFailureEventArgs).GetHashCode();

  public ResourceApplyFailureEventArgs()
  {
    this.Name = (string) null;
    this.ResourcePackPath = (string) null;
    this.ErrorMessage = (string) null;
  }

  public override int Id => ResourceApplyFailureEventArgs.EventId;

  public string Name { get; private set; }

  public string ResourcePackPath { get; private set; }

  public string ErrorMessage { get; private set; }

  public static ResourceApplyFailureEventArgs Create(GameFramework.Resource.ResourceApplyFailureEventArgs e)
  {
    ResourceApplyFailureEventArgs failureEventArgs = ReferencePool.Acquire<ResourceApplyFailureEventArgs>();
    failureEventArgs.Name = e.Name;
    failureEventArgs.ResourcePackPath = e.ResourcePackPath;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.ResourcePackPath = (string) null;
    this.ErrorMessage = (string) null;
  }
}
