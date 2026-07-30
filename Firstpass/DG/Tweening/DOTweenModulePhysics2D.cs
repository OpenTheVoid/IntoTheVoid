// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModulePhysics2D
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModulePhysics2D
{
  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMove(
    this Rigidbody2D target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveX(
    this Rigidbody2D target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), new Vector2(endValue, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.X, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveY(
    this Rigidbody2D target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), new Vector2(0.0f, endValue), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Y, snapping), (object) target);
    return t;
  }

  public static TweenerCore<float, float, FloatOptions> DORotate(
    this Rigidbody2D target,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.rotation), new DOSetter<float>(target.MoveRotation), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<float, float, FloatOptions>>(t, (object) target);
    return t;
  }

  public static Sequence DOJump(
    this Rigidbody2D target,
    Vector2 endValue,
    float jumpPower,
    int numJumps,
    float duration,
    bool snapping = false)
  {
    if (numJumps < 1)
      numJumps = 1;
    float startPosY = 0.0f;
    float offsetY = -1f;
    bool offsetYSet = false;
    Sequence s = DOTween.Sequence();
    Tween yTween = (Tween) TweenSettingsExtensions.OnStart<Tweener>(TweenSettingsExtensions.SetLoops<Tweener>(TweenSettingsExtensions.SetRelative<Tweener>(TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector2>) (() => target.position), (DOSetter<Vector2>) (x => target.position = x), new Vector2(0.0f, jumpPower), duration / (float) (numJumps * 2)), AxisConstraint.Y, snapping), Ease.OutQuad)), numJumps * 2, LoopType.Yoyo), (TweenCallback) (() => startPosY = target.position.y));
    TweenSettingsExtensions.SetEase<Sequence>(TweenSettingsExtensions.SetTarget<Sequence>(TweenSettingsExtensions.Join(TweenSettingsExtensions.Append(s, (Tween) TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector2>) (() => target.position), (DOSetter<Vector2>) (x => target.position = x), new Vector2(endValue.x, 0.0f), duration), AxisConstraint.X, snapping), Ease.Linear)), yTween), (object) target), DOTween.defaultEaseType);
    TweenSettingsExtensions.OnUpdate<Tween>(yTween, (TweenCallback) (() =>
    {
      if (!offsetYSet)
      {
        offsetYSet = true;
        offsetY = s.isRelative ? endValue.y : endValue.y - startPosY;
      }
      Vector3 position = (Vector3) target.position;
      position.y += DOVirtual.EasedValue(0.0f, offsetY, TweenExtensions.ElapsedPercentage(yTween), Ease.OutQuad);
      target.MovePosition((Vector2) position);
    }));
    return s;
  }
}
