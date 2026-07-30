// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DSceneManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

[ExecuteInEditMode]
public class UIObject3DSceneManager : MonoBehaviour
{
  private static Transform _sceneManager;

  internal static Transform sceneManager
  {
    get
    {
      if ((Object) UIObject3DSceneManager._sceneManager == (Object) null)
        UIObject3DSceneManager._sceneManager = Object.FindObjectOfType<UIObject3DSceneManager>()?.transform;
      int num = (Object) UIObject3DSceneManager._sceneManager == (Object) null ? 1 : 0;
      return UIObject3DSceneManager._sceneManager;
    }
  }

  private void OnEnable()
  {
  }

  private void OnDisable()
  {
  }
}
