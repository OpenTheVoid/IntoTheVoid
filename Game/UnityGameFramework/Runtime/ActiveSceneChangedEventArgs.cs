// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ActiveSceneChangedEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ActiveSceneChangedEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ActiveSceneChangedEventArgs).GetHashCode();

  public ActiveSceneChangedEventArgs()
  {
    this.LastActiveScene = new Scene();
    this.ActiveScene = new Scene();
  }

  public override int Id => ActiveSceneChangedEventArgs.EventId;

  public Scene LastActiveScene { get; private set; }

  public Scene ActiveScene { get; private set; }

  public static ActiveSceneChangedEventArgs Create(Scene lastActiveScene, Scene activeScene)
  {
    ActiveSceneChangedEventArgs changedEventArgs = ReferencePool.Acquire<ActiveSceneChangedEventArgs>();
    changedEventArgs.LastActiveScene = lastActiveScene;
    changedEventArgs.ActiveScene = activeScene;
    return changedEventArgs;
  }

  public override void Clear()
  {
    this.LastActiveScene = new Scene();
    this.ActiveScene = new Scene();
  }
}
