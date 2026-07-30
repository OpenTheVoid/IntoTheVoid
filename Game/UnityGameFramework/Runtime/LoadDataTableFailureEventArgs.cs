// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDataTableFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDataTableFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDataTableFailureEventArgs).GetHashCode();

  public LoadDataTableFailureEventArgs()
  {
    this.DataTableAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => LoadDataTableFailureEventArgs.EventId;

  public string DataTableAssetName { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static LoadDataTableFailureEventArgs Create(ReadDataFailureEventArgs e)
  {
    LoadDataTableFailureEventArgs failureEventArgs = ReferencePool.Acquire<LoadDataTableFailureEventArgs>();
    failureEventArgs.DataTableAssetName = e.DataAssetName;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.DataTableAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
