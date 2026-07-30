// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.GuideHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

public class GuideHandle
{
  private static ShadowWaySht currentShadowWaySht;
  private static CoroutineHandle _UpdateMaskTimer;
  private static GameObject _maskTargetPanel;
  private static RectTransform _maskTargetComponent;
  private const string _dyTargetStr = "Dy_";

  public static int currentMaskItemID { get; set; }

  public static bool CheckDynamicTarget(ShadowWaySht _currentShadowWaySht)
  {
    GuideHandle.currentShadowWaySht = _currentShadowWaySht;
    if (GuideHandle.currentShadowWaySht.EffectPrefab[1].Contains("Dy_"))
    {
      GuideHandle.currentMaskItemID = int.Parse(GuideHandle.currentShadowWaySht.EffectPrefab[1].Replace("Dy_", string.Empty));
      GlobalEvent.DispatchEvent("MaskWindowItem" + GuideHandle.currentShadowWaySht.EffectPrefab[0], (object) GuideHandle.currentMaskItemID, (object) 1);
      return true;
    }
    if (GuideHandle.currentShadowWaySht.GetShadowWayType != GetShadowWayType.Null)
    {
      switch (GuideHandle.currentShadowWaySht.GetShadowWayType)
      {
        case GetShadowWayType.Roads_Rank:
          if (GuideHandle.currentShadowWaySht.GetDynamicBtn.Length != 0)
          {
            GuideHandle.currentMaskItemID = int.Parse(GuideHandle.currentShadowWaySht.GetDynamicBtn[0]);
            GlobalEvent.DispatchEvent("MaskWindowItem" + GuideHandle.currentShadowWaySht.EffectPrefab[0], (object) GuideHandle.currentMaskItemID, (object) 1);
            return true;
          }
          break;
        case GetShadowWayType.Roads_Rank_Btn:
          if (GuideHandle.currentShadowWaySht.GetDynamicBtn.Length != 0)
          {
            GuideHandle.currentMaskItemID = int.Parse(GuideHandle.currentShadowWaySht.GetDynamicBtn[0]);
            GlobalEvent.DispatchEvent("MaskWindowItem" + GuideHandle.currentShadowWaySht.EffectPrefab[0], (object) GuideHandle.currentMaskItemID, (object) 2);
            return true;
          }
          break;
        case GetShadowWayType.Roads_BreakQuest:
          if (GuideHandle.currentShadowWaySht.GetDynamicBtn.Length != 0)
          {
            GuideHandle.currentMaskItemID = int.Parse(GuideHandle.currentShadowWaySht.GetDynamicBtn[0]);
            GlobalEvent.DispatchEvent("MaskWindowItem" + GuideHandle.currentShadowWaySht.EffectPrefab[0], (object) GuideHandle.currentMaskItemID, (object) 1);
            return true;
          }
          break;
        case GetShadowWayType.Roads_BreakQuest_Btn:
          if (GuideHandle.currentShadowWaySht.GetDynamicBtn.Length != 0)
          {
            GuideHandle.currentMaskItemID = int.Parse(GuideHandle.currentShadowWaySht.GetDynamicBtn[0]);
            GlobalEvent.DispatchEvent("MaskWindowItem" + GuideHandle.currentShadowWaySht.EffectPrefab[0], (object) GuideHandle.currentMaskItemID, (object) 2);
            return true;
          }
          break;
        default:
          GuideHandle.StartDynamicHandle();
          return true;
      }
    }
    GuideHandle.currentMaskItemID = 0;
    return false;
  }

  private static void StartDynamicHandle()
  {
    GuideHandle._UpdateMaskTimer = Timing.CallContinuously(3f, new Action(GuideHandle.TryEnterMask), MEC.Segment.Update, new Action(GuideHandle.FindTargetErrorCheck));
  }

  private static void TryEnterMask()
  {
    GuideHandle.TryGetTargetPanel();
    GuideHandle.TryGetFinalComponentTarget();
    if (!((UnityEngine.Object) GuideHandle._maskTargetComponent != (UnityEngine.Object) null))
      return;
    Singleton<GuideManager>.instance.EnterMask(GuideHandle._maskTargetComponent);
  }

  private static void TryGetTargetPanel()
  {
    int winID;
    if ((UnityEngine.Object) GuideHandle._maskTargetPanel != (UnityEngine.Object) null || !LuaWindowConfig.GetWindowIDByName(GuideHandle.currentShadowWaySht.EffectPrefab[0], out winID))
      return;
    Transform windowById = GameEntry.Lua.GetWindowByID(winID);
    if (!((UnityEngine.Object) windowById != (UnityEngine.Object) null))
      return;
    GuideHandle._maskTargetPanel = windowById.gameObject;
  }

  private static void TryGetFinalComponentTarget()
  {
    if ((UnityEngine.Object) GuideHandle._maskTargetPanel == (UnityEngine.Object) null || (UnityEngine.Object) GuideHandle._maskTargetComponent != (UnityEngine.Object) null)
      return;
    GameObject guideTargetObsolete = GameEntry.Lua.GetGuideTarget_Obsolete(GuideHandle.currentShadowWaySht);
    if (!((UnityEngine.Object) guideTargetObsolete != (UnityEngine.Object) null))
      return;
    GuideHandle._maskTargetComponent = GuideHandle.GetMaskTarget(guideTargetObsolete.transform, GuideHandle.currentShadowWaySht);
  }

  public void FixGuideTarget(GameObject target)
  {
    GuideHandle._maskTargetComponent = GuideHandle.GetMaskTarget(target.transform, GuideHandle.currentShadowWaySht);
  }

  private static void FindTargetErrorCheck()
  {
    if (!((UnityEngine.Object) GuideHandle._maskTargetComponent == (UnityEngine.Object) null))
      return;
    LogManager.LogError($"[引导系统],界面:{GuideHandle.currentShadowWaySht.EffectPrefab[0]}, 遮罩查找超时, 强制退出>>>>>>>>>>>>>>>>");
    Singleton<GuideManager>.instance.ExitMask();
  }

  public static void Clear()
  {
    Timing.KillCoroutines(GuideHandle._UpdateMaskTimer);
    GuideHandle._maskTargetPanel = (GameObject) null;
    GuideHandle._maskTargetComponent = (RectTransform) null;
    GuideHandle.currentMaskItemID = 0;
  }

  public static RectTransform GetMaskTarget(Transform targetRoot, ShadowWaySht shadowWaySht)
  {
    if ((UnityEngine.Object) targetRoot == (UnityEngine.Object) null)
      return (RectTransform) null;
    GuidanceButtonNameMap component = targetRoot.GetComponent<GuidanceButtonNameMap>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      LogManager.LogError($"[引导系统],界面:{shadowWaySht.EffectPrefab[0]}未挂载配置脚本<GuidanceButtonNameMap>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
      return (RectTransform) null;
    }
    RectTransform transform;
    if (!component.TryGetObjByName(shadowWaySht.EffectPrefab[1], out transform))
    {
      targetRoot = GameEntry.Lua.GetWindowCommonPanel();
      if (!(bool) (UnityEngine.Object) targetRoot)
        return (RectTransform) null;
      if (!targetRoot.GetComponent<GuidanceButtonNameMap>().TryGetObjByName(shadowWaySht.EffectPrefab[1], out transform))
      {
        LogManager.LogError($"[引导系统], 当前引导界面:{shadowWaySht.EffectPrefab[0]} 未找到按钮:{shadowWaySht.EffectPrefab[1]}>>>>>>>>>");
        return (RectTransform) null;
      }
    }
    return transform;
  }
}
