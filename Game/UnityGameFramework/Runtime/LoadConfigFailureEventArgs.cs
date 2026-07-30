// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadConfigFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadConfigFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadConfigFailureEventArgs).GetHashCode();

  public LoadConfigFailureEventArgs()
  {
    this.ConfigAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => LoadConfigFailureEventArgs.EventId;

  public string ConfigAssetName { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static LoadConfigFailureEventArgs Create(ReadDataFailureEventArgs e)
  {
    LoadConfigFailureEventArgs failureEventArgs = ReferencePool.Acquire<LoadConfigFailureEventArgs>();
    failureEventArgs.ConfigAssetName = e.DataAssetName;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.ConfigAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
