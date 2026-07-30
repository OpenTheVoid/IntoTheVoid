// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModulePhysics
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModulePhysics
{
  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(
    this Rigidbody target,
    Vector3 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), endValue, duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveX(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(endValue, 0.0f, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.X, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveY(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, endValue, 0.0f), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Y, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveZ(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, 0.0f, endValue), duration);
    TweenSettingsExtensions.SetTarget<Tweener>(TweenSettingsExtensions.SetOptions(t, AxisConstraint.Z, snapping), (object) target);
    return t;
  }

  public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(
    this Rigidbody target,
    Vector3 endValue,
    float duration,
    RotateMode mode = RotateMode.Fast)
  {
    TweenerCore<Quaternion, Vector3, QuaternionOptions> t = DOTween.To((DOGetter<Quaternion>) (() => target.rotation), new DOSetter<Quaternion>(target.MoveRotation), endValue, duration);
    TweenSettingsExtensions.SetTarget<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(t, (object) target);
    t.plugOptions.rotateMode = mode;
    return t;
  }

  public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLookAt(
    this Rigidbody target,
    Vector3 towards,
    float duration,
    AxisConstraint axisConstraint = AxisConstraint.None,
    Vector3? up = null)
  {
    TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = Extensions.SetSpecialStartupMode<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetTarget<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(DOTween.To((DOGetter<Quaternion>) (() => target.rotation), new DOSetter<Quaternion>(target.MoveRotation), towards, duration), (object) target), SpecialStartupMode.SetLookAt);
    tweenerCore.plugOptions.axisConstraint = axisConstraint;
    tweenerCore.plugOptions.up = !up.HasValue ? Vector3.up : up.Value;
    return tweenerCore;
  }

  public static Sequence DOJump(
    this Rigidbody target,
    Vector3 endValue,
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
    Tween yTween = (Tween) TweenSettingsExtensions.OnStart<Tweener>(TweenSettingsExtensions.SetLoops<Tweener>(TweenSettingsExtensions.SetRelative<Tweener>(TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, jumpPower, 0.0f), duration / (float) (numJumps * 2)), AxisConstraint.Y, snapping), Ease.OutQuad)), numJumps * 2, LoopType.Yoyo), (TweenCallback) (() => startPosY = target.position.y));
    TweenSettingsExtensions.SetEase<Sequence>(TweenSettingsExtensions.SetTarget<Sequence>(TweenSettingsExtensions.Join(TweenSettingsExtensions.Join(TweenSettingsExtensions.Append(s, (Tween) TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(endValue.x, 0.0f, 0.0f), duration), AxisConstraint.X, snapping), Ease.Linear)), (Tween) TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetOptions(DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, 0.0f, endValue.z), duration), AxisConstraint.Z, snapping), Ease.Linear)), yTween), (object) target), DOTween.defaultEaseType);
    TweenSettingsExtensions.OnUpdate<Tween>(yTween, (TweenCallback) (() =>
    {
      if (!offsetYSet)
      {
        offsetYSet = true;
        offsetY = s.isRelative ? endValue.y : endValue.y - startPosY;
      }
      Vector3 position = target.position;
      position.y += DOVirtual.EasedValue(0.0f, offsetY, TweenExtensions.ElapsedPercentage(yTween), Ease.OutQuad);
      target.MovePosition(position);
    }));
    return s;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody target,
    Vector3[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Path, PathOptions>>(DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Path(pathType, path, resolution, gizmoColor), duration), (object) target), UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody target,
    Vector3[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Path, PathOptions>>(DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x))), new Path(pathType, path, resolution, gizmoColor), duration), (object) target), UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Path, PathOptions>>(DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), path, duration), (object) target);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = TweenSettingsExtensions.SetTarget<TweenerCore<Vector3, Path, PathOptions>>(DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x))), path, duration), (object) target);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }
}
