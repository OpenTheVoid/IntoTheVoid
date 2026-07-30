// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleUnityVersion
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleUnityVersion
{
  public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration)
  {
    Sequence sequence = DOTween.Sequence();
    GradientColorKey[] colorKeys = gradient.colorKeys;
    int length = colorKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      GradientColorKey gradientColorKey = colorKeys[index];
      if (index == 0 && (double) gradientColorKey.time <= 0.0)
      {
        target.color = gradientColorKey.color;
      }
      else
      {
        float duration1 = index == length - 1 ? duration - TweenExtensions.Duration((Tween) sequence, false) : duration * (index == 0 ? gradientColorKey.time : gradientColorKey.time - colorKeys[index - 1].time);
        TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(target, gradientColorKey.color, duration1), Ease.Linear));
      }
    }
    TweenSettingsExtensions.SetTarget<Sequence>(sequence, (object) target);
    return sequence;
  }

  public static Sequence DOGradientColor(
    this Material target,
    Gradient gradient,
    string property,
    float duration)
  {
    Sequence sequence = DOTween.Sequence();
    GradientColorKey[] colorKeys = gradient.colorKeys;
    int length = colorKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      GradientColorKey gradientColorKey = colorKeys[index];
      if (index == 0 && (double) gradientColorKey.time <= 0.0)
      {
        target.SetColor(property, gradientColorKey.color);
      }
      else
      {
        float duration1 = index == length - 1 ? duration - TweenExtensions.Duration((Tween) sequence, false) : duration * (index == 0 ? gradientColorKey.time : gradientColorKey.time - colorKeys[index - 1].time);
        TweenSettingsExtensions.Append(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensions.DOColor(target, gradientColorKey.color, property, duration1), Ease.Linear));
      }
    }
    TweenSettingsExtensions.SetTarget<Sequence>(sequence, (object) target);
    return sequence;
  }

  public static CustomYieldInstruction WaitForCompletion(
    this Tween t,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForCompletion(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForRewind(
    this Tween t,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForRewind(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForKill(this Tween t, bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForKill(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForElapsedLoops(
    this Tween t,
    int elapsedLoops,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForElapsedLoops(t, elapsedLoops);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForPosition(
    this Tween t,
    float position,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForPosition(t, position);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForStart(this Tween t, bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForStart(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(
    this Material target,
    Vector2 endValue,
    int propertyID,
    float duration)
  {
    if (!target.HasProperty(propertyID))
    {
      if (Debugger.logPriority > 0)
        Debugger.LogMissingMaterialProperty(propertyID);
      return (TweenerCore<Vector2, Vector2, VectorOptions>) null;
    }
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.GetTextureOffset(propertyID)), (DOSetter<Vector2>) (x => target.SetTextureOffset(propertyID, x)), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>(t, (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(
    this Material target,
    Vector2 endValue,
    int propertyID,
    float duration)
  {
    if (!target.HasProperty(propertyID))
    {
      if (Debugger.logPriority > 0)
        Debugger.LogMissingMaterialProperty(propertyID);
      return (TweenerCore<Vector2, Vector2, VectorOptions>) null;
    }
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.GetTextureScale(propertyID)), (DOSetter<Vector2>) (x => target.SetTextureScale(propertyID, x)), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>(t, (object) target);
    return t;
  }
}
