// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDictionaryFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDictionaryFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDictionaryFailureEventArgs).GetHashCode();

  public LoadDictionaryFailureEventArgs()
  {
    this.DictionaryAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => LoadDictionaryFailureEventArgs.EventId;

  public string DictionaryAssetName { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static LoadDictionaryFailureEventArgs Create(ReadDataFailureEventArgs e)
  {
    LoadDictionaryFailureEventArgs failureEventArgs = ReferencePool.Acquire<LoadDictionaryFailureEventArgs>();
    failureEventArgs.DictionaryAssetName = e.DataAssetName;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.DictionaryAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
