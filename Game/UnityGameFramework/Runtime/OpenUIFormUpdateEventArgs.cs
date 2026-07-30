// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.OpenUIFormUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class OpenUIFormUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (OpenUIFormUpdateEventArgs).GetHashCode();

  public OpenUIFormUpdateEventArgs()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => OpenUIFormUpdateEventArgs.EventId;

  public int SerialId { get; private set; }

  public string UIFormAssetName { get; private set; }

  public string UIGroupName { get; private set; }

  public bool PauseCoveredUIForm { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static OpenUIFormUpdateEventArgs Create(GameFramework.UI.OpenUIFormUpdateEventArgs e)
  {
    OpenUIFormUpdateEventArgs formUpdateEventArgs = ReferencePool.Acquire<OpenUIFormUpdateEventArgs>();
    formUpdateEventArgs.SerialId = e.SerialId;
    formUpdateEventArgs.UIFormAssetName = e.UIFormAssetName;
    formUpdateEventArgs.UIGroupName = e.UIGroupName;
    formUpdateEventArgs.PauseCoveredUIForm = e.PauseCoveredUIForm;
    formUpdateEventArgs.Progress = e.Progress;
    formUpdateEventArgs.UserData = e.UserData;
    return formUpdateEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
