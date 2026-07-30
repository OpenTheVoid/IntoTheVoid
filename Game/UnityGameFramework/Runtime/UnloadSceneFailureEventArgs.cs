// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UnloadSceneFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Scene;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class UnloadSceneFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (UnloadSceneFailureEventArgs).GetHashCode();

  public UnloadSceneFailureEventArgs()
  {
    this.SceneAssetName = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => UnloadSceneFailureEventArgs.EventId;

  public string SceneAssetName { get; private set; }

  public object UserData { get; private set; }

  public static UnloadSceneFailureEventArgs Create(GameFramework.Scene.UnloadSceneFailureEventArgs e)
  {
    UnloadSceneFailureEventArgs failureEventArgs = ReferencePool.Acquire<UnloadSceneFailureEventArgs>();
    failureEventArgs.SceneAssetName = e.SceneAssetName;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SceneAssetName = (string) null;
    this.UserData = (object) null;
  }
}
