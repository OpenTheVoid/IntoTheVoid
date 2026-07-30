// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.CommonMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

internal class CommonMask : IGuideMask
{
  protected RectTransform _Finger;
  protected readonly GameObject _Root;
  private Canvas currentCanvas;
  private RectTransform uiRectTransform;
  protected ShadowWaySht _shadowWaySht;
  protected readonly Vector3[] posArray = new Vector3[5];

  public RectTransform currentMaskTarget { get; private set; }

  protected bool bInMasking { get; private set; }

  protected CommonMask(GameObject root) => this._Root = root;

  protected virtual void RegisterEvent()
  {
  }

  protected virtual void UnRegisterEvent()
  {
  }

  public virtual void EnterMask(RectTransform maskTarget, ShadowWaySht shadowWaySht)
  {
    this.currentMaskTarget = maskTarget;
    this._shadowWaySht = shadowWaySht;
    this.currentCanvas = GameEntry.Lua.Get2DUICanvas();
    this.uiRectTransform = GameEntry.Lua.Get2DUICanvas().GetComponent<RectTransform>();
    this.TryMoveScrollView(shadowWaySht.ScrollMoveValue);
    this._Root.CustomActive(true);
    this.RegisterEvent();
    this.bInMasking = true;
  }

  [JahroCommand("移动滑动框", "", "系统")]
  public void TryMoveScrollView(float moveValue)
  {
    if ((double) moveValue < 0.0)
      return;
    ScrollRect componentInParent = this.currentMaskTarget.GetComponentInParent<ScrollRect>();
    if ((Object) componentInParent == (Object) null)
      LogManager.LogError("[引导系统], 配置了Scroll需要滑动, 但没有找到滑动框>>>>>>>>>>>>>>>");
    else
      componentInParent.verticalNormalizedPosition = 1f - moveValue;
  }

  public virtual void UpdateMask()
  {
    if (!this.bInMasking)
      return;
    if (!(bool) (Object) this.currentMaskTarget)
    {
      Singleton<GuideManager>.instance.ExitMask();
    }
    else
    {
      this.GetUIScreenPosition(this.currentMaskTarget, this.currentCanvas);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3[]>("UpdateMaskPos", this.posArray);
      this._Finger.sizeDelta = this.currentMaskTarget.rect.size;
      this._Finger.rotation = this.currentMaskTarget.rotation;
      this._Finger.localScale = this.currentMaskTarget.localScale;
      this._Finger.anchoredPosition = (Vector2) this.posArray[4];
      if (!Input.GetKey(KeyCode.Escape))
        return;
      string winName;
      LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.MainWindow_Roam, out winName);
      if (!(this._shadowWaySht.EffectPrefab[0] == winName) || !(this._shadowWaySht.EffectPrefab[1] == "MenuBtn"))
        return;
      this.ForceClick();
    }
  }

  protected virtual void ForceClick()
  {
  }

  public virtual void Exit()
  {
    this.UnRegisterEvent();
    this.bInMasking = false;
  }

  private void GetUIScreenPosition(RectTransform trans, Canvas canvas = null)
  {
    if ((bool) (Object) canvas)
    {
      trans.GetWorldCorners(this.posArray);
      this.posArray[4] = new Vector3((float) (((double) this.posArray[3].x + (double) this.posArray[0].x) / 2.0), (float) (((double) this.posArray[1].y + (double) this.posArray[0].y) / 2.0), this.posArray[0].z);
      for (int index = 0; index < 5; ++index)
        this.posArray[index] = (Vector3) RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, this.posArray[index]);
      for (int index = 0; index < this.posArray.Length; ++index)
      {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.uiRectTransform, (Vector2) this.posArray[index], Singleton<UICameraManager>.instance.uiCamera, out localPoint);
        this.posArray[index] = (Vector3) localPoint;
      }
    }
    else
      LogManager.LogError("[引导系统] 遮罩没有拿到Canvas信息>>>>>>>>>>>>>>>");
  }
}
