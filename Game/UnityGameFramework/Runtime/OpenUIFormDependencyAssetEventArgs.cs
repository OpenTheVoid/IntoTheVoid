// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.OpenUIFormDependencyAssetEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class OpenUIFormDependencyAssetEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (OpenUIFormDependencyAssetEventArgs).GetHashCode();

  public OpenUIFormDependencyAssetEventArgs()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }

  public override int Id => OpenUIFormDependencyAssetEventArgs.EventId;

  public int SerialId { get; private set; }

  public string UIFormAssetName { get; private set; }

  public string UIGroupName { get; private set; }

  public bool PauseCoveredUIForm { get; private set; }

  public string DependencyAssetName { get; private set; }

  public int LoadedCount { get; private set; }

  public int TotalCount { get; private set; }

  public object UserData { get; private set; }

  public static OpenUIFormDependencyAssetEventArgs Create(GameFramework.UI.OpenUIFormDependencyAssetEventArgs e)
  {
    OpenUIFormDependencyAssetEventArgs dependencyAssetEventArgs = ReferencePool.Acquire<OpenUIFormDependencyAssetEventArgs>();
    dependencyAssetEventArgs.SerialId = e.SerialId;
    dependencyAssetEventArgs.UIFormAssetName = e.UIFormAssetName;
    dependencyAssetEventArgs.UIGroupName = e.UIGroupName;
    dependencyAssetEventArgs.PauseCoveredUIForm = e.PauseCoveredUIForm;
    dependencyAssetEventArgs.DependencyAssetName = e.DependencyAssetName;
    dependencyAssetEventArgs.LoadedCount = e.LoadedCount;
    dependencyAssetEventArgs.TotalCount = e.TotalCount;
    dependencyAssetEventArgs.UserData = e.UserData;
    return dependencyAssetEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.UserData = (object) null;
  }
}
