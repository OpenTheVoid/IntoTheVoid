// Decompiled with JetBrains decompiler
// Type: PixelCrushers.ComponentUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class ComponentUtility
{
  public static bool IsComponentEnabled(Component component)
  {
    switch (component)
    {
      case Animation animation:
        return animation.enabled;
      case Animator animator:
        return animator.enabled;
      case AudioSource audioSource:
        return audioSource.enabled;
      case Behaviour behaviour:
        return behaviour.enabled;
      case Renderer renderer:
        return renderer.enabled;
      case Collider collider:
        return collider.enabled;
      default:
        return false;
    }
  }

  public static void SetComponentEnabled(Component component, bool value)
  {
    if ((Object) component == (Object) null)
      return;
    if (component is Behaviour)
      (component as Behaviour).enabled = value;
    if (component is Renderer)
      (component as Renderer).enabled = value;
    if (component is Collider)
      (component as Collider).enabled = value;
    if (component is Animation)
      (component as Animation).enabled = value;
    if (component is Animator)
      (component as Animator).enabled = value;
    if (!(component is AudioSource))
      return;
    (component as AudioSource).enabled = value;
  }
}
