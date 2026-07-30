// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace PixelCrushers;

public static class UIUtility
{
  public static void RequireEventSystem()
  {
    if (!((UnityEngine.Object) UnityEngine.Object.FindObjectOfType<EventSystem>() == (UnityEngine.Object) null))
      return;
    StandaloneInputModule component = new GameObject("EventSystem", new System.Type[2]
    {
      typeof (EventSystem),
      typeof (StandaloneInputModule)
    }).GetComponent<StandaloneInputModule>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.forceModuleActive = true;
  }

  public static int GetAnimatorNameHash(AnimatorStateInfo animatorStateInfo)
  {
    return animatorStateInfo.fullPathHash;
  }
}
