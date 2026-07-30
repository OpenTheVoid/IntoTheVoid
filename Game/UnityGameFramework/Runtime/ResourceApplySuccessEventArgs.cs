// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceApplySuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceApplySuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceApplySuccessEventArgs).GetHashCode();

  public ResourceApplySuccessEventArgs()
  {
    this.Name = (string) null;
    this.ApplyPath = (string) null;
    this.ResourcePackPath = (string) null;
    this.Length = 0;
    this.CompressedLength = 0;
  }

  public override int Id => ResourceApplySuccessEventArgs.EventId;

  public string Name { get; private set; }

  public string ApplyPath { get; private set; }

  public string ResourcePackPath { get; private set; }

  public int Length { get; private set; }

  public int CompressedLength { get; private set; }

  public static ResourceApplySuccessEventArgs Create(GameFramework.Resource.ResourceApplySuccessEventArgs e)
  {
    ResourceApplySuccessEventArgs successEventArgs = ReferencePool.Acquire<ResourceApplySuccessEventArgs>();
    successEventArgs.Name = e.Name;
    successEventArgs.ApplyPath = e.ApplyPath;
    successEventArgs.ResourcePackPath = e.ResourcePackPath;
    successEventArgs.Length = e.Length;
    successEventArgs.CompressedLength = e.CompressedLength;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.ApplyPath = (string) null;
    this.ResourcePackPath = (string) null;
    this.Length = 0;
    this.CompressedLength = 0;
  }
}
