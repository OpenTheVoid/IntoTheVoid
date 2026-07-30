// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadGameObject : MonoBehaviour
{
  public static void SetActive(GameObject go, bool active) => go.SetActive(active);

  public static bool IsActive(GameObject go) => go.activeInHierarchy;

  public static void SafeDestroy(Object go)
  {
    if (Application.isPlaying)
      Object.Destroy(go);
    else
      Object.DestroyImmediate(go);
  }

  public static bool AnyNull(params object[] objects)
  {
    foreach (object obj in objects)
    {
      if (obj == null)
        return true;
    }
    return false;
  }
}
