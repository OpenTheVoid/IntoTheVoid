// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadDictionaryUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadDictionaryUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadDictionaryUpdateEventArgs).GetHashCode();

  public LoadDictionaryUpdateEventArgs()
  {
    this.DictionaryAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadDictionaryUpdateEventArgs.EventId;

  public string DictionaryAssetName { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static LoadDictionaryUpdateEventArgs Create(ReadDataUpdateEventArgs e)
  {
    LoadDictionaryUpdateEventArgs dictionaryUpdateEventArgs = ReferencePool.Acquire<LoadDictionaryUpdateEventArgs>();
    dictionaryUpdateEventArgs.DictionaryAssetName = e.DataAssetName;
    dictionaryUpdateEventArgs.Progress = e.Progress;
    dictionaryUpdateEventArgs.UserData = e.UserData;
    return dictionaryUpdateEventArgs;
  }

  public override void Clear()
  {
    this.DictionaryAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
