// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadConfigDependencyAssetEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadConfigDependencyAssetEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadConfigDependencyAssetEventArgs).GetHashCode();

  public LoadConfigDependencyAssetEventArgs()
  {
    this.ConfigAssetName = (string) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }

  public override int Id => LoadConfigDependencyAssetEventArgs.EventId;

  public string ConfigAssetName { get; private set; }

  public string DependencyAssetName { get; private set; }

  public int LoadedCount { get; private set; }

  public int TotalCount { get; private set; }

  public object UserData { get; private set; }

  public static LoadConfigDependencyAssetEventArgs Create(ReadDataDependencyAssetEventArgs e)
  {
    LoadConfigDependencyAssetEventArgs dependencyAssetEventArgs = ReferencePool.Acquire<LoadConfigDependencyAssetEventArgs>();
    dependencyAssetEventArgs.ConfigAssetName = e.DataAssetName;
    dependencyAssetEventArgs.DependencyAssetName = e.DependencyAssetName;
    dependencyAssetEventArgs.LoadedCount = e.LoadedCount;
    dependencyAssetEventArgs.TotalCount = e.TotalCount;
    dependencyAssetEventArgs.UserData = e.UserData;
    return dependencyAssetEventArgs;
  }

  public override void Clear()
  {
    this.ConfigAssetName = (string) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }
}
