// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadSceneSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Scene;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadSceneSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadSceneSuccessEventArgs).GetHashCode();

  public LoadSceneSuccessEventArgs()
  {
    this.SceneAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadSceneSuccessEventArgs.EventId;

  public string SceneAssetName { get; private set; }

  public float Duration { get; private set; }

  public object UserData { get; private set; }

  public static LoadSceneSuccessEventArgs Create(GameFramework.Scene.LoadSceneSuccessEventArgs e)
  {
    LoadSceneSuccessEventArgs successEventArgs = ReferencePool.Acquire<LoadSceneSuccessEventArgs>();
    successEventArgs.SceneAssetName = e.SceneAssetName;
    successEventArgs.Duration = e.Duration;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.SceneAssetName = (string) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }
}
