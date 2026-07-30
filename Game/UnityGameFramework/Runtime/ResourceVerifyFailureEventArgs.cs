// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceVerifyFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceVerifyFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceVerifyFailureEventArgs).GetHashCode();

  public ResourceVerifyFailureEventArgs() => this.Name = (string) null;

  public override int Id => ResourceVerifyFailureEventArgs.EventId;

  public string Name { get; private set; }

  public static ResourceVerifyFailureEventArgs Create(GameFramework.Resource.ResourceVerifyFailureEventArgs e)
  {
    ResourceVerifyFailureEventArgs failureEventArgs = ReferencePool.Acquire<ResourceVerifyFailureEventArgs>();
    failureEventArgs.Name = e.Name;
    return failureEventArgs;
  }

  public override void Clear() => this.Name = (string) null;
}
