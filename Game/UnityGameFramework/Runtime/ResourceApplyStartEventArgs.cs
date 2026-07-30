// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceApplyStartEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceApplyStartEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceApplyStartEventArgs).GetHashCode();

  public ResourceApplyStartEventArgs()
  {
    this.ResourcePackPath = (string) null;
    this.Count = 0;
    this.TotalLength = 0L;
  }

  public override int Id => ResourceApplyStartEventArgs.EventId;

  public string ResourcePackPath { get; private set; }

  public int Count { get; private set; }

  public long TotalLength { get; private set; }

  public static ResourceApplyStartEventArgs Create(GameFramework.Resource.ResourceApplyStartEventArgs e)
  {
    ResourceApplyStartEventArgs applyStartEventArgs = ReferencePool.Acquire<ResourceApplyStartEventArgs>();
    applyStartEventArgs.ResourcePackPath = e.ResourcePackPath;
    applyStartEventArgs.Count = e.Count;
    applyStartEventArgs.TotalLength = e.TotalLength;
    return applyStartEventArgs;
  }

  public override void Clear()
  {
    this.ResourcePackPath = (string) null;
    this.Count = 0;
    this.TotalLength = 0L;
  }
}
