// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UnloadSceneSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Scene;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class UnloadSceneSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (UnloadSceneSuccessEventArgs).GetHashCode();

  public UnloadSceneSuccessEventArgs()
  {
    this.SceneAssetName = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => UnloadSceneSuccessEventArgs.EventId;

  public string SceneAssetName { get; private set; }

  public object UserData { get; private set; }

  public static UnloadSceneSuccessEventArgs Create(GameFramework.Scene.UnloadSceneSuccessEventArgs e)
  {
    UnloadSceneSuccessEventArgs successEventArgs = ReferencePool.Acquire<UnloadSceneSuccessEventArgs>();
    successEventArgs.SceneAssetName = e.SceneAssetName;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.SceneAssetName = (string) null;
    this.UserData = (object) null;
  }
}
