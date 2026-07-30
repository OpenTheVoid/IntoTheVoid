// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenProShortcuts
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenProShortcuts
{
  static DOTweenProShortcuts()
  {
    SpiralPlugin spiralPlugin = new SpiralPlugin();
  }

  public static Tweener DOSpiral(
    this Transform target,
    float duration,
    Vector3? axis = null,
    SpiralMode mode = 0,
    float speed = 1f,
    float frequency = 10f,
    float depth = 0.0f,
    bool snapping = false)
  {
    if (Mathf.Approximately(speed, 0.0f))
      speed = 1f;
    if (axis.HasValue)
    {
      Vector3? nullable = axis;
      Vector3 zero = Vector3.zero;
      if ((nullable.HasValue ? (nullable.HasValue ? ((nullable ?? default) == zero ? 1 : 0) : 1) : 0) == 0)
        goto label_5;
    }
    axis = new Vector3?(Vector3.forward);
label_5:
    TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3, SpiralOptions>>(DOTween.To<Vector3, Vector3, SpiralOptions>(SpiralPlugin.Get(), (DOGetter<Vector3>) (() => target.localPosition), (DOSetter<Vector3>) (x => target.localPosition = x), axis.Value, duration), (object) target);
    tweenerCore.plugOptions.mode = mode;
    tweenerCore.plugOptions.speed = speed;
    tweenerCore.plugOptions.frequency = frequency;
    tweenerCore.plugOptions.depth = depth;
    tweenerCore.plugOptions.snapping = snapping;
    return (Tweener) tweenerCore;
  }

  public static Tweener DOSpiral(
    this Rigidbody target,
    float duration,
    Vector3? axis = null,
    SpiralMode mode = 0,
    float speed = 1f,
    float frequency = 10f,
    float depth = 0.0f,
    bool snapping = false)
  {
    if (Mathf.Approximately(speed, 0.0f))
      speed = 1f;
    if (axis.HasValue)
    {
      Vector3? nullable = axis;
      Vector3 zero = Vector3.zero;
      if ((nullable.HasValue ? (nullable.HasValue ? ((nullable ?? default) == zero ? 1 : 0) : 1) : 0) == 0)
        goto label_5;
    }
    axis = new Vector3?(Vector3.forward);
label_5:
    TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Vector3, SpiralOptions>>(DOTween.To<Vector3, Vector3, SpiralOptions>(SpiralPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), axis.Value, duration), (object) target);
    tweenerCore.plugOptions.mode = mode;
    tweenerCore.plugOptions.speed = speed;
    tweenerCore.plugOptions.frequency = frequency;
    tweenerCore.plugOptions.depth = depth;
    tweenerCore.plugOptions.snapping = snapping;
    return (Tweener) tweenerCore;
  }
}
