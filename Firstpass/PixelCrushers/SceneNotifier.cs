// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SceneNotifier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace PixelCrushers;

public static class SceneNotifier
{
  public static event SceneNotifier.UnloadSceneDelegate willUnloadScene = _param1 => { };

  public static void NotifyWillUnloadScene(int sceneIndex)
  {
    SceneNotifier.willUnloadScene(sceneIndex);
  }

  public delegate void UnloadSceneDelegate(int sceneIndex);
}
