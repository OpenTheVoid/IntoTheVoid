// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceVerifySuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceVerifySuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceVerifySuccessEventArgs).GetHashCode();

  public ResourceVerifySuccessEventArgs()
  {
    this.Name = (string) null;
    this.Length = 0;
  }

  public override int Id => ResourceVerifySuccessEventArgs.EventId;

  public string Name { get; private set; }

  public int Length { get; private set; }

  public static ResourceVerifySuccessEventArgs Create(GameFramework.Resource.ResourceVerifySuccessEventArgs e)
  {
    ResourceVerifySuccessEventArgs successEventArgs = ReferencePool.Acquire<ResourceVerifySuccessEventArgs>();
    successEventArgs.Name = e.Name;
    successEventArgs.Length = e.Length;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.Length = 0;
  }
}
