// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadSceneUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Scene;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadSceneUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadSceneUpdateEventArgs).GetHashCode();

  public LoadSceneUpdateEventArgs()
  {
    this.SceneAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => LoadSceneUpdateEventArgs.EventId;

  public string SceneAssetName { get; private set; }

  public float Progress { get; private set; }

  public object UserData { get; private set; }

  public static LoadSceneUpdateEventArgs Create(GameFramework.Scene.LoadSceneUpdateEventArgs e)
  {
    LoadSceneUpdateEventArgs sceneUpdateEventArgs = ReferencePool.Acquire<LoadSceneUpdateEventArgs>();
    sceneUpdateEventArgs.SceneAssetName = e.SceneAssetName;
    sceneUpdateEventArgs.Progress = e.Progress;
    sceneUpdateEventArgs.UserData = e.UserData;
    return sceneUpdateEventArgs;
  }

  public override void Clear()
  {
    this.SceneAssetName = (string) null;
    this.Progress = 0.0f;
    this.UserData = (object) null;
  }
}
