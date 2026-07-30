// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ExtentionMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class ExtentionMethods
{
  public static T GetOrAddComponent<T>(this GameObject child) where T : Component
  {
    T orAddComponent = child.GetComponent<T>();
    if ((UnityEngine.Object) orAddComponent == (UnityEngine.Object) null)
      orAddComponent = child.AddComponent<T>();
    return orAddComponent;
  }

  public static bool IsPrefab(this GameObject gameObject)
  {
    Scene scene = !((UnityEngine.Object) gameObject == (UnityEngine.Object) null) ? gameObject.scene : throw new ArgumentNullException(nameof (gameObject));
    if (!scene.IsValid())
    {
      scene = gameObject.scene;
      if (!scene.isLoaded && gameObject.GetInstanceID() >= 0)
        return (gameObject.hideFlags & HideFlags.HideInHierarchy) == HideFlags.None;
    }
    return false;
  }
}
