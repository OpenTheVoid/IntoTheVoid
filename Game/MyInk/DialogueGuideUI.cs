// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueGuideUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BeginnerGuidance;
using CODEROR.Scripts.UI.SystemUI;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace MyInk;

public class DialogueGuideUI : DialogueCommonUI
{
  [Header("UI")]
  [SerializeField]
  private RectTransform m_HintRoot;
  [SerializeField]
  private TMP_Text m_NextStepText;
  [SerializeField]
  private GameObject m_NextStepObj;
  [Header("personalized")]
  [SerializeField]
  [Range(0.0f, 1f)]
  public float m_mediateOffsetValue = 0.8f;
  private Vector3[] posArray = new Vector3[5];
  private Rect myRect;
  [SerializeField]
  private float m_XAxisOffset = 15f;
  private GuidanceMaskUI _GuidanceMaskUI;

  public override void Awake()
  {
    base.Awake();
    this.gameObject.SafeAddComponent<CanvasScaleMatcher>();
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    if (!((UnityEngine.Object) currentMapEntity != (UnityEngine.Object) null))
      return;
    MapLevelManager component = currentMapEntity.transform.GetComponent<MapLevelManager>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.DontDragMapOverUI();
  }

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3[]>("UpdateMaskPos", new Action<Vector3[]>(this.UpdateMaskPos));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("Mask_ChangeNextText", new Action<int>(this.ChangeNextText));
    Opsive.Shared.Events.EventHandler.RegisterEvent<GuidanceMaskUI>("Mask_InitMaskUI", new Action<GuidanceMaskUI>(this.Init));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("Mask_InvertMask", new Action<bool>(this.SetMaskState));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._dialogueBase, "ReadyContinueStory", new Action(this.ReadyContinueStory));
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3[]>("UpdateMaskPos", new Action<Vector3[]>(this.UpdateMaskPos));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("Mask_ChangeNextText", new Action<int>(this.ChangeNextText));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GuidanceMaskUI>("Mask_InitMaskUI", new Action<GuidanceMaskUI>(this.Init));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("Mask_InvertMask", new Action<bool>(this.SetMaskState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._dialogueBase, "ReadyContinueStory", new Action(this.ReadyContinueStory));
  }

  private void Init(GuidanceMaskUI obj)
  {
    this._GuidanceMaskUI = obj;
    this.m_NextStepObj.CustomActive(obj.currentShadowWaySht.ShadowEffect == ShadowEffect.OnlyLight);
    this.myRect = this.GetComponent<RectTransform>().rect;
    this.SetIcon(61219500);
  }

  private void ChangeNextText(int obj)
  {
    if (!(bool) (UnityEngine.Object) this.m_NextStepText)
      return;
    this.m_NextStepText.text = LanguageManager.GetText(obj);
  }

  private void ReadyContinueStory()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>(DialogueGameEvent.SetMaskState, true);
  }

  private void SetMaskState(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>(DialogueGameEvent.SetMaskState, active);
  }

  private void UpdateMaskPos(Vector3[] obj)
  {
    this.posArray = obj;
    this.SetHintPosition();
  }

  private void SetHintPosition()
  {
    Vector2 sizeDelta = this.m_HintRoot.sizeDelta;
    if (this.posArray == null)
      LogManager.LogError("@引导系统, 没有找到计算位置>>>>>>>>>>>>>>>");
    else
      this.m_HintRoot.anchoredPosition = (double) this.posArray[4].x > 0.0 ? ((double) this.posArray[0].x - (double) sizeDelta.x > (double) this.myRect.xMin ? this.GetLeftHorizontalPos(sizeDelta) : this.GetVerticalPosition(sizeDelta)) : ((double) this.posArray[3].x + (double) sizeDelta.x <= (double) this.myRect.xMax ? this.GetRightHorizontalPos(sizeDelta) : this.GetVerticalPosition(sizeDelta));
  }

  private Vector2 GetVerticalPosition(Vector2 sizeDelta)
  {
    return (double) this.posArray[4].y < 0.0 ? ((double) this.posArray[1].y + (double) sizeDelta.y <= (double) this.myRect.yMax ? new Vector2(this.posArray[4].x, this.posArray[1].y + sizeDelta.y * 0.5f) : new Vector2(0.0f, this.myRect.height * this.m_mediateOffsetValue - this.myRect.yMax)) : ((double) this.posArray[0].y - (double) sizeDelta.y >= (double) this.myRect.yMin ? new Vector2(this.posArray[4].x, this.posArray[0].y - sizeDelta.y * 0.5f) : new Vector2(0.0f, this.myRect.height * this.m_mediateOffsetValue - this.myRect.yMax));
  }

  private Vector2 GetLeftHorizontalPos(Vector2 sizeDelta)
  {
    Vector2 leftHorizontalPos = (double) this.posArray[1].y - (double) sizeDelta.y <= (double) this.myRect.yMin ? ((double) this.posArray[3].y + (double) sizeDelta.y >= (double) this.myRect.yMax ? (Vector2) new Vector3(this.posArray[0].x - sizeDelta.x * 0.5f, 0.0f, 0.0f) : (Vector2) new Vector3(this.posArray[0].x - sizeDelta.x * 0.5f, this.posArray[0].y + sizeDelta.y * 0.5f, 0.0f)) : (Vector2) new Vector3(this.posArray[1].x - sizeDelta.x * 0.5f, this.posArray[1].y - sizeDelta.y * 0.5f, 0.0f);
    leftHorizontalPos.x -= this.m_XAxisOffset;
    return leftHorizontalPos;
  }

  private Vector2 GetRightHorizontalPos(Vector2 sizeDelta)
  {
    Vector2 rightHorizontalPos = (double) this.posArray[2].y - (double) sizeDelta.y <= (double) this.myRect.yMin ? ((double) this.posArray[3].y + (double) sizeDelta.y >= (double) this.myRect.yMax ? (Vector2) new Vector3(this.posArray[3].x + sizeDelta.x * 0.5f, 0.0f, 0.0f) : (Vector2) new Vector3(this.posArray[3].x + sizeDelta.x * 0.5f, this.posArray[3].y + sizeDelta.y * 0.5f, 0.0f)) : (Vector2) new Vector3(this.posArray[2].x + sizeDelta.x * 0.5f, this.posArray[2].y - sizeDelta.y * 0.5f, 0.0f);
    rightHorizontalPos.x += this.m_XAxisOffset;
    return rightHorizontalPos;
  }
}
