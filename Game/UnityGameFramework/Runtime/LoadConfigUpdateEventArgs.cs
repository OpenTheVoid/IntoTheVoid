// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadConfigUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadConfigUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadConfigUpdateEventArgs).GetHashCode();

  public LoadConfigUpdateEventArgs()
  {
    this.ConfigAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadConfigUpdateEventArgs.EventId;

  public string ConfigAssetName { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static LoadConfigUpdateEventArgs Create(ReadDataUpdateEventArgs e)
  {
    LoadConfigUpdateEventArgs configUpdateEventArgs = ReferencePool.Acquire<LoadConfigUpdateEventArgs>();
    configUpdateEventArgs.ConfigAssetName = e.DataAssetName;
    configUpdateEventArgs.Progress = e.Progress;
    configUpdateEventArgs.UserData = e.UserData;
    return configUpdateEventArgs;
  }

  public override void Clear()
  {
    this.ConfigAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
