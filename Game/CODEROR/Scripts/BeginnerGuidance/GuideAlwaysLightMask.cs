// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.GuideAlwaysLightMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

public static class GuideAlwaysLightMask
{
  private static Dictionary<string, GameObject> currentShowGuidanceMaskMap;

  public static void ShowGuideMsk(RectTransform currentMapCom, ShadowWaySht _shadowWaySht)
  {
    if (GuideAlwaysLightMask.currentShowGuidanceMaskMap == null)
      GuideAlwaysLightMask.currentShowGuidanceMaskMap = new Dictionary<string, GameObject>();
    GameObject gameObject = currentMapCom.Find("GuidanceMask")?.gameObject;
    if ((Object) gameObject == (Object) null)
    {
      LogManager.LogError($"@吴思越, 新手引导错误,shadowWayShtID:{_shadowWaySht.ID}指示的按钮下没有GuidanceMask的子物体>>>>>>>>>>>>>>>>");
    }
    else
    {
      GuideAlwaysLightMask.currentShowGuidanceMaskMap[$"{_shadowWaySht.EffectPrefab[0]}_{_shadowWaySht.EffectPrefab[1]}"] = gameObject;
      gameObject.CustomActive(true);
    }
  }

  public static void ExitOnlyButtonMask()
  {
    if (GuideAlwaysLightMask.currentShowGuidanceMaskMap == null)
      return;
    foreach (KeyValuePair<string, GameObject> showGuidanceMask in GuideAlwaysLightMask.currentShowGuidanceMaskMap)
    {
      if ((Object) showGuidanceMask.Value == (Object) null)
        LogManager.LogError($"此界面可能已被场景回收:{showGuidanceMask.Key}>>>>>>>>>>>>>>>>>>>>>>>>>");
      else
        showGuidanceMask.Value.CustomActive(false);
    }
    GuideAlwaysLightMask.currentShowGuidanceMaskMap.Clear();
  }
}
