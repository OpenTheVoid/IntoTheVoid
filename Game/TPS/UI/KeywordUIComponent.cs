// Decompiled with JetBrains decompiler
// Type: TPS.UI.KeywordUIComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.UI;

[RequireComponent(typeof (RectTransform))]
public class KeywordUIComponent : MonoBehaviour
{
  public KeywordBtnType btnType;
  public KeywordUIShowType showType;
  public int belongWindID;
  private RectTransform rt;
  private RectTransform root;
  public DynamicLayoutType dynamicType;
  public float dynamicConfigVal;
  private GameSettingManager.GameSettingFieldObserver observer;
  private const float MaxOffset = 200f;
  private const float MinOffset = 5f;

  private void Awake()
  {
    this.rt = this.GetComponent<RectTransform>();
    if (this.belongWindID > 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<int>("WindowRootAdjust", new Action<int>(this.WindowAdjustEvent));
    GlobalEvent.AddEvent("ResetKeywordSeting", new EventHandle(this.ResetSkillBtnPos));
    this.observer = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 0, (Action<object>) (value => this.ReceiveOffsetChangeEvent((int) value)));
  }

  private void ReceiveOffsetChangeEvent(int offset)
  {
    this.FixedOffsetRoot(Singleton<GameSettingManager>.instance.keywordSelectIndex);
  }

  private void ResetSkillBtnPos(params object[] objects) => this.SetKeyword();

  private void WindowAdjustEvent(int winID)
  {
    if (winID != this.belongWindID)
      return;
    this.FixedOffsetRoot(Singleton<GameSettingManager>.instance.keywordSelectIndex);
  }

  private void OnEnable() => this.SetKeyword();

  private void SetKeyword()
  {
    if (this.showType == KeywordUIShowType.JustInBattle && !(GameEntry.Procedure.CurrentProcedure is ProcedureBattle))
      return;
    int keywordSelectIndex = Singleton<GameSettingManager>.instance.keywordSelectIndex;
    SingleKeywordData keywordSetData1 = Singleton<GameSettingManager>.instance.GetKeywordSetData(keywordSelectIndex);
    Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> keywordDict = keywordSetData1?.keywordDict;
    SingleKeywordData.KeywordSetData keywordSetData2;
    if (keywordDict == null || keywordDict.Count <= 0 || !keywordSetData1.keywordDict.TryGetValue(this.btnType, out keywordSetData2))
      return;
    if (!Singleton<GameSettingManager>.instance.CanShowKeywordUI(this.btnType))
    {
      this.gameObject.CustomActive(false);
    }
    else
    {
      float scale = keywordSetData2.scale;
      this.rt.localScale = new Vector3(scale, scale, 1f);
      Vector2 pivot = this.rt.pivot;
      Rect rect = this.rt.rect;
      float num1 = rect.width;
      float num2 = rect.height;
      if (this.dynamicType != DynamicLayoutType.Null && (double) this.dynamicConfigVal > 0.0)
      {
        if (this.dynamicType == DynamicLayoutType.Height)
          num2 = this.dynamicConfigVal;
        else
          num1 = this.dynamicConfigVal;
      }
      float num3 = (keywordSetData2.xPivot - pivot.x) * num1 * scale;
      float num4 = (keywordSetData2.yPivot - pivot.y) * num2 * scale;
      CanvasGroup canvasGroup = this.gameObject.SafeAddComponent<CanvasGroup>();
      float num5 = keywordSetData2.isHide ? 0.0f : keywordSetData2.fade;
      float x = keywordSetData2.xPos - num3;
      float y = keywordSetData2.yPos - num4;
      this.rt.anchorMin = new Vector2(keywordSetData2.anchorsMinX, keywordSetData2.anchorsMinY);
      this.rt.anchorMax = new Vector2(keywordSetData2.anchorsMaxX, keywordSetData2.anchorsMaxY);
      this.rt.anchoredPosition3D = new Vector3(x, y, 0.0f);
      double num6 = (double) num5;
      canvasGroup.alpha = (float) num6;
      if ((double) math.abs((float) ((double) keywordSetData2.anchorsMinX + (double) keywordSetData2.anchorsMinY + (double) keywordSetData2.anchorsMaxX + (double) keywordSetData2.anchorsMaxY - 2.0)) >= 0.0099999997764825821)
        return;
      this.FixedOffsetRoot(keywordSelectIndex);
    }
  }

  private void FixedOffsetRoot(int index)
  {
    try
    {
      if (Singleton<GameSettingManager>.instance == null)
        return;
      int w1;
      Singleton<GameSettingManager>.instance.GetKeywordUIRootSize(index, out w1, out int _);
      if (w1 <= 0 || !(bool) (UnityEngine.Object) this.transform || !(bool) (UnityEngine.Object) this.rt)
        return;
      if (!(bool) (UnityEngine.Object) this.root)
      {
        Transform parentByName = this.transform.FindParentByName("root", true);
        if (!(bool) (UnityEngine.Object) parentByName)
          return;
        this.root = parentByName.GetComponent<RectTransform>();
      }
      if (!(bool) (UnityEngine.Object) this.root)
        return;
      RectTransform component = this.root.GetComponent<RectTransform>();
      if (!(bool) (UnityEngine.Object) component)
        return;
      float w2;
      component.GetUIScaleSize(out w2, out float _);
      float num = math.abs(w2 - (float) w1);
      if ((double) num > 200.0 || (double) num < 5.0)
        return;
      this.CalculateRootOffsetPos((float) w1, w2);
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.ToString());
    }
  }

  private void CalculateRootOffsetPos(float recordW, float currentW)
  {
    Vector3 localPosition = this.rt.localPosition;
    float w;
    this.rt.GetUIScaleSize(out w, out float _);
    float num1 = recordW / 2f;
    float num2 = currentW / 2f;
    float x = localPosition.x / num1 * num2;
    float num3 = w * (1f - this.rt.pivot.x);
    float num4 = w - num3;
    if ((double) x + (double) num3 > (double) num2)
      x = num2 - num3;
    else if ((double) x - (double) num4 < -(double) num2)
      x = -num2 + num3;
    this.rt.SetLocalPosition(x, localPosition.y, 0.0f);
  }

  private void OnDestroy()
  {
    if (this.belongWindID > 0)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("WindowRootAdjust", new Action<int>(this.WindowAdjustEvent));
    GlobalEvent.RemoveEvent("ResetKeywordSeting", new EventHandle(this.ResetSkillBtnPos));
    this.observer?.Release();
    this.observer = (GameSettingManager.GameSettingFieldObserver) null;
  }
}
