// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDataTableUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDataTableUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDataTableUpdateEventArgs).GetHashCode();

  public LoadDataTableUpdateEventArgs()
  {
    this.DataTableAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadDataTableUpdateEventArgs.EventId;

  public string DataTableAssetName { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static LoadDataTableUpdateEventArgs Create(ReadDataUpdateEventArgs e)
  {
    LoadDataTableUpdateEventArgs tableUpdateEventArgs = ReferencePool.Acquire<LoadDataTableUpdateEventArgs>();
    tableUpdateEventArgs.DataTableAssetName = e.DataAssetName;
    tableUpdateEventArgs.Progress = e.Progress;
    tableUpdateEventArgs.UserData = e.UserData;
    return tableUpdateEventArgs;
  }

  public override void Clear()
  {
    this.DataTableAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
