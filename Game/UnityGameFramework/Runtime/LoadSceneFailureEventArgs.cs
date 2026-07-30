// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadSceneFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Scene;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class LoadSceneFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (LoadSceneFailureEventArgs).GetHashCode();

  public LoadSceneFailureEventArgs()
  {
    this.SceneAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => LoadSceneFailureEventArgs.EventId;

  public string SceneAssetName { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static LoadSceneFailureEventArgs Create(GameFramework.Scene.LoadSceneFailureEventArgs e)
  {
    LoadSceneFailureEventArgs failureEventArgs = ReferencePool.Acquire<LoadSceneFailureEventArgs>();
    failureEventArgs.SceneAssetName = e.SceneAssetName;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SceneAssetName = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
