// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDataTableSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDataTableSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDataTableSuccessEventArgs).GetHashCode();

  public LoadDataTableSuccessEventArgs()
  {
    this.DataTableAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadDataTableSuccessEventArgs.EventId;

  public string DataTableAssetName { get; private set; }

  public float Duration { get; private set; }

  public object UserData { get; private set; }

  public static LoadDataTableSuccessEventArgs Create(ReadDataSuccessEventArgs e)
  {
    LoadDataTableSuccessEventArgs successEventArgs = ReferencePool.Acquire<LoadDataTableSuccessEventArgs>();
    successEventArgs.DataTableAssetName = e.DataAssetName;
    successEventArgs.Duration = e.Duration;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.DataTableAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }
}
