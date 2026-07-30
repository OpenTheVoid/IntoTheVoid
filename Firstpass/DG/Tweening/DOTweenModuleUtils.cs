// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleUtils
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleUtils
{
  private static bool _initialized;

  [Preserve]
  public static void Init()
  {
    if (DOTweenModuleUtils._initialized)
      return;
    DOTweenModuleUtils._initialized = true;
    DOTweenExternalCommand.SetOrientationOnPath += new Action<PathOptions, Tween, Quaternion, Transform>(DOTweenModuleUtils.Physics.SetOrientationOnPath);
  }

  [Preserve]
  private static void Preserver()
  {
    AppDomain.CurrentDomain.GetAssemblies();
    typeof (MonoBehaviour).GetMethod("Stub");
  }

  public static class Physics
  {
    public static void SetOrientationOnPath(
      PathOptions options,
      Tween t,
      Quaternion newRot,
      Transform trans)
    {
      if (options.isRigidbody)
        ((Rigidbody) t.target).rotation = newRot;
      else
        trans.rotation = newRot;
    }

    public static bool HasRigidbody2D(Component target)
    {
      return (UnityEngine.Object) target.GetComponent<Rigidbody2D>() != (UnityEngine.Object) null;
    }

    [Preserve]
    public static bool HasRigidbody(Component target)
    {
      return (UnityEngine.Object) target.GetComponent<Rigidbody>() != (UnityEngine.Object) null;
    }

    [Preserve]
    public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(
      MonoBehaviour target,
      bool tweenRigidbody,
      bool isLocal,
      Path path,
      float duration,
      PathMode pathMode)
    {
      Rigidbody component = tweenRigidbody ? target.GetComponent<Rigidbody>() : (Rigidbody) null;
      return !tweenRigidbody || !((UnityEngine.Object) component != (UnityEngine.Object) null) ? (isLocal ? ShortcutExtensions.DOLocalPath(target.transform, path, duration, pathMode) : ShortcutExtensions.DOPath(target.transform, path, duration, pathMode)) : (isLocal ? component.DOLocalPath(path, duration, pathMode) : component.DOPath(path, duration, pathMode));
    }
  }
}
