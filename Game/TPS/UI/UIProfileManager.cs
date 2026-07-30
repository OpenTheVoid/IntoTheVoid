// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIProfileManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public static class UIProfileManager
{
  private static AnimationClip _animationClip;
  private static readonly Dictionary<int, AnimationClip> AnimationClips = new Dictionary<int, AnimationClip>();
  private static readonly Dictionary<int, RuntimeAnimatorController> AnimatorControllers = new Dictionary<int, RuntimeAnimatorController>();

  public static void LoadAnimatorController(int resID, Animator animator)
  {
    if ((Object) animator == (Object) null || resID <= 0)
      return;
    animator.enabled = false;
    RuntimeAnimatorController animatorController;
    string resPath;
    if (UIProfileManager.AnimatorControllers.TryGetValue(resID, out animatorController))
    {
      animator.runtimeAnimatorController = animatorController;
      animator.enabled = true;
    }
    else if (!UIProfileManager.TryGetAssetResPath(resID, out resPath))
      LogManager.LogError($"[UIProfileManager]=>LoadAnimatorController获取资源路径失败，ResID={resID}，Path={resPath}");
    else
      ResourceManager.LoadAsset<RuntimeAnimatorController>(resPath, (CallBack<RuntimeAnimatorController>) (asset =>
      {
        UIProfileManager.AnimatorControllers.TryAdd(resID, asset);
        animator.runtimeAnimatorController = asset;
        animator.enabled = true;
      }), (CallBack) (() => LogManager.LogError($"[UIProfileManager]=>LoadAnimatorController加载AnimatorController失败，ResID={resID}，Path={resPath}")));
  }

  public static void UnloadAnimatorController()
  {
    Dictionary<int, RuntimeAnimatorController> animatorControllers = UIProfileManager.AnimatorControllers;
    if (animatorControllers == null || animatorControllers.Count <= 0)
      return;
    foreach (KeyValuePair<int, RuntimeAnimatorController> animatorController in UIProfileManager.AnimatorControllers)
    {
      if ((bool) (Object) animatorController.Value)
        ResourceManager.UnloadAsset((object) animatorController.Value);
    }
    UIProfileManager.AnimatorControllers?.Clear();
  }

  private static bool TryGetAssetResPath(int resID, out string assetResPath)
  {
    assetResPath = string.Empty;
    if (resID <= 0)
      return false;
    assetResPath = AssetPathUtility.GetAnimatorControllerFullPath(resID);
    return !string.IsNullOrEmpty(assetResPath);
  }
}
