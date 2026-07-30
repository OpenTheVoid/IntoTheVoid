// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDictionarySuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDictionarySuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDictionarySuccessEventArgs).GetHashCode();

  public LoadDictionarySuccessEventArgs()
  {
    this.DictionaryAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadDictionarySuccessEventArgs.EventId;

  public string DictionaryAssetName { get; private set; }

  public float Duration { get; private set; }

  public object UserData { get; private set; }

  public static LoadDictionarySuccessEventArgs Create(ReadDataSuccessEventArgs e)
  {
    LoadDictionarySuccessEventArgs successEventArgs = ReferencePool.Acquire<LoadDictionarySuccessEventArgs>();
    successEventArgs.DictionaryAssetName = e.DataAssetName;
    successEventArgs.Duration = e.Duration;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.DictionaryAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }
}
