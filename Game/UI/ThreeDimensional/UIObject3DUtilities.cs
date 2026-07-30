// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public static class UIObject3DUtilities
{
  private static Dictionary<UIObject3DBase, Vector3> targetContainers = new Dictionary<UIObject3DBase, Vector3>();

  public static Vector3 NormalizeRotation(Vector3 rotation)
  {
    return new Vector3(UIObject3DUtilities.NormalizeAngle(rotation.x), UIObject3DUtilities.NormalizeAngle(rotation.y), UIObject3DUtilities.NormalizeAngle(rotation.z));
  }

  public static float NormalizeAngle(float value)
  {
    value %= 360f;
    if ((double) value < 0.0)
      value += 360f;
    return value;
  }

  internal static void RegisterTargetContainerPosition(UIObject3DBase uiObject3D, Vector3 position)
  {
    if (UIObject3DUtilities.targetContainers.ContainsKey(uiObject3D))
      return;
    UIObject3DUtilities.targetContainers.Add(uiObject3D, position);
  }

  internal static Vector3 GetTargetContainerPosition(UIObject3DBase uiObject3d)
  {
    return UIObject3DUtilities.targetContainers.ContainsKey(uiObject3d) ? UIObject3DUtilities.targetContainers[uiObject3d] : UIObject3DUtilities.GetNextFreeTargetContainerPosition();
  }

  internal static Vector3 GetNextFreeTargetContainerPosition()
  {
    return !UIObject3DUtilities.targetContainers.Any<KeyValuePair<UIObject3DBase, Vector3>>() ? new Vector3(0.0f, 0.0f, 20f) : new Vector3(UIObject3DUtilities.targetContainers.Max<KeyValuePair<UIObject3DBase, Vector3>>((Func<KeyValuePair<UIObject3DBase, Vector3>, float>) (v => v.Value.x)) + 250f, 0.0f, 20f);
  }

  internal static void UnRegisterTargetContainer(UIObject3DBase uiObject3D)
  {
    UIObject3DUtilities.targetContainers.Remove(uiObject3D);
    if (UIObject3DUtilities.Exist3DTarget())
      return;
    UIObject3DLight.CloseDirectionalLight(uiObject3D);
  }

  internal static bool Exist3DTarget() => UIObject3DUtilities.targetContainers.Count > 0;
}
