// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.GuidanceMaskUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine;



#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

public class GuidanceMaskUI : MonoBehaviour
{
  private Dictionary<ShadowEffect, IGuideMask> _MaskTypeDic;
  [Header("UI")]
  [SerializeField]
  private GameObject OnlyLightRoot;
  [SerializeField]
  private GameObject OnlyClickRoot;
  [SerializeField]
  private GameObject ThroughRoot;
  private IGuideMask _GuideMask;

  public ShadowWaySht currentShadowWaySht { get; private set; }

  private void Awake()
  {
    this._MaskTypeDic = new Dictionary<ShadowEffect, IGuideMask>()
    {
      {
        ShadowEffect.OnlyLight,
        (IGuideMask) new OnlyLightMask(this.OnlyLightRoot)
      },
      {
        ShadowEffect.OnlyClick,
        (IGuideMask) new OnlyClickMask(this.OnlyClickRoot)
      },
      {
        ShadowEffect.ThroughClick,
        (IGuideMask) new ThroughMask(this.ThroughRoot)
      }
    };
    this.SetMaskRootActive(false);
    this.gameObject.SafeAddComponent<CanvasScaleMatcher>();
  }

  private void Update() => this._GuideMask.UpdateMask();

  public void EnterMask(ShadowWaySht shadowWaySht, RectTransform rectTransform)
  {
    this.gameObject.CustomActive(true);
    this.currentShadowWaySht = shadowWaySht;
    this._GuideMask = this._MaskTypeDic[shadowWaySht.ShadowEffect];
    this._GuideMask.EnterMask(rectTransform, shadowWaySht);
    if (shadowWaySht.Ink > 0)
      MonoSingleton<DialogueManager>.Instance.EnterDialogue(shadowWaySht.Ink, (Action) null, (object) this);
    GlobalEvent.DispatchEvent("EnterGuideMask");
    Opsive.Shared.Events.EventHandler.ExecuteEvent("EnterGuideMask");
    CursorManager.SetCursor(true, CursorFlag.GuideMask);
  }

  public void ExitMaskUI(Action onClickEvent = null)
  {
    int id = this.currentShadowWaySht.ID;
    GlobalEvent.DispatchEvent("ExitGuideMask");
    Opsive.Shared.Events.EventHandler.ExecuteEvent("ExitGuideMask");
    CursorManager.SetCursor(false, CursorFlag.GuideMask);
    this._GuideMask.Exit();
    this.SetMaskRootActive(false);
    this.gameObject.CustomActive(false);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.MaskGuide);
    if (onClickEvent != null)
      onClickEvent();
    QuestEvent.ClickShadowWay(id);
  }

  public void SetMaskRootActive(bool active)
  {
    this.OnlyLightRoot.CustomActive(active);
    this.OnlyClickRoot.CustomActive(active);
    this.ThroughRoot.CustomActive(active);
  }
}
