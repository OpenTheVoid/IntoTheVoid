// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceUpdateAllCompleteEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceUpdateAllCompleteEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceUpdateAllCompleteEventArgs).GetHashCode();

  public override int Id => ResourceUpdateAllCompleteEventArgs.EventId;

  public static ResourceUpdateAllCompleteEventArgs Create(GameFramework.Resource.ResourceUpdateAllCompleteEventArgs e)
  {
    return ReferencePool.Acquire<ResourceUpdateAllCompleteEventArgs>();
  }

  public override void Clear()
  {
  }
}
