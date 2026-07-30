// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.FLOD
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public static class FLOD
{
  public static void AssignDefaultNearestParams(ILODInstance flod) => flod.Name = "Nearest";

  public static void AssignDefaultCulledParams(ILODInstance flod)
  {
    flod.Disable = true;
    flod.Name = "Culled";
  }

  public static void AssignDefaultHiddenParams(ILODInstance flod)
  {
    flod.Disable = true;
    flod.Name = "Hidden";
  }

  public static void ApplyEnableDisableState(ILODInstance flod, Component component)
  {
    Behaviour behaviour = component as Behaviour;
    if (!((Object) behaviour != (Object) null))
      return;
    behaviour.enabled = !flod.Disable;
  }

  public static void DoBaseInterpolation(
    ILODInstance current,
    ILODInstance lodA,
    ILODInstance lodB,
    float transitionToB)
  {
    current.Disable = FLOD.BoolTransition(current.Disable, lodA.Disable, lodB.Disable, transitionToB);
  }

  public static float GetValueForLODLevel(float from, float to, float lodLevel, float lodLevels)
  {
    return Mathf.Lerp(from, to, (lodLevel + 1f) / lodLevels);
  }

  public static bool BoolTransition(bool defaultV, bool a, bool b, float transition)
  {
    if (!b && a)
      return false;
    if ((double) transition >= 1.0)
      return b;
    return (double) transition <= 0.0 ? a : defaultV;
  }

  public static object ObjectTransition(object defaultV, object a, object b, float transition)
  {
    if ((double) transition >= 1.0)
      return b;
    return (double) transition <= 0.0 ? a : defaultV;
  }

  public static Texture GetIcon(Component comp, ILODInstance lod)
  {
    if ((Object) lod.Icon != (Object) null)
      return lod.Icon;
    int num = (Object) comp == (Object) null ? 1 : 0;
    return (Texture) null;
  }

  public static string GetCustomDisableText(this ILODInstance flod)
  {
    return flod is ILODInstance_AnimStateController ? "Disable & Animator Disable" : "Disable";
  }
}
