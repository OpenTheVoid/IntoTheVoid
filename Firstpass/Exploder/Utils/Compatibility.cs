// Decompiled with JetBrains decompiler
// Type: Exploder.Utils.Compatibility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder.Utils;

public static class Compatibility
{
  public static void SetVisible(GameObject obj, bool status, bool includeInactive)
  {
    if (!(bool) (Object) obj)
      return;
    foreach (Renderer componentsInChild in obj.GetComponentsInChildren<MeshRenderer>(includeInactive))
      componentsInChild.enabled = status;
    foreach (Renderer componentsInChild in obj.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive))
      componentsInChild.enabled = status;
  }

  public static bool IsActive(GameObject obj) => (bool) (Object) obj && obj.activeSelf;

  public static void SetActive(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    obj.SetActive(status);
  }

  public static void SetActiveRecursively(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    int childCount = obj.transform.childCount;
    for (int index = 0; index < childCount; ++index)
      Compatibility.SetActiveRecursively(obj.transform.GetChild(index).gameObject, status);
    obj.SetActive(status);
  }

  public static void EnableCollider(GameObject obj, bool status)
  {
    if (!(bool) (Object) obj)
      return;
    foreach (Collider componentsInChild in obj.GetComponentsInChildren<Collider>())
      componentsInChild.enabled = status;
  }

  public static void Destroy(Object obj, bool allowDestroyingAssets)
  {
    if (Application.isPlaying)
      Object.Destroy(obj);
    else
      Object.DestroyImmediate(obj, allowDestroyingAssets);
  }

  public static void SetCursorVisible(bool status) => Cursor.visible = status;

  public static void LockCursor(bool status)
  {
    Cursor.lockState = status ? CursorLockMode.Locked : CursorLockMode.Confined;
  }

  public static bool IsCursorLocked() => Cursor.lockState == CursorLockMode.Locked;
}
