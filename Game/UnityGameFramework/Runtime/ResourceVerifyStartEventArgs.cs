// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceVerifyStartEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceVerifyStartEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceVerifyStartEventArgs).GetHashCode();

  public ResourceVerifyStartEventArgs()
  {
    this.Count = 0;
    this.TotalLength = 0L;
  }

  public override int Id => ResourceVerifyStartEventArgs.EventId;

  public int Count { get; private set; }

  public long TotalLength { get; private set; }

  public static ResourceVerifyStartEventArgs Create(GameFramework.Resource.ResourceVerifyStartEventArgs e)
  {
    ResourceVerifyStartEventArgs verifyStartEventArgs = ReferencePool.Acquire<ResourceVerifyStartEventArgs>();
    verifyStartEventArgs.Count = e.Count;
    verifyStartEventArgs.TotalLength = e.TotalLength;
    return verifyStartEventArgs;
  }

  public override void Clear()
  {
    this.Count = 0;
    this.TotalLength = 0L;
  }
}
