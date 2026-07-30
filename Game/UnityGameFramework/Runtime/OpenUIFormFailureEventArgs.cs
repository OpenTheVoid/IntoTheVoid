// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.OpenUIFormFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class OpenUIFormFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (OpenUIFormFailureEventArgs).GetHashCode();

  public OpenUIFormFailureEventArgs()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => OpenUIFormFailureEventArgs.EventId;

  public int SerialId { get; private set; }

  public string UIFormAssetName { get; private set; }

  public string UIGroupName { get; private set; }

  public bool PauseCoveredUIForm { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static OpenUIFormFailureEventArgs Create(GameFramework.UI.OpenUIFormFailureEventArgs e)
  {
    OpenUIFormFailureEventArgs failureEventArgs = ReferencePool.Acquire<OpenUIFormFailureEventArgs>();
    failureEventArgs.SerialId = e.SerialId;
    failureEventArgs.UIFormAssetName = e.UIFormAssetName;
    failureEventArgs.UIGroupName = e.UIGroupName;
    failureEventArgs.PauseCoveredUIForm = e.PauseCoveredUIForm;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroupName = (string) null;
    this.PauseCoveredUIForm = false;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
