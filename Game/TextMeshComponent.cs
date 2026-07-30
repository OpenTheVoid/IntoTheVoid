// Decompiled with JetBrains decompiler
// Type: TextMeshComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSFramework;
using UnityEngine;

#nullable disable
public class TextMeshComponent : EntityComponentBase
{
  public SharedPInt ResID;
  public SharedPInt LanguageID;
  public SharedPVector3 Offset;
  public SharedPBool UseLocalOffset;
  public SharedPBool IsFollow;
  public TextMeshComponent.UIDestroyType DestroyType = TextMeshComponent.UIDestroyType.FollowEntity;
  private CommonEntityData uiData;
  private CoroutineHandle countdownTimer;
  private TextMeshPro tmpText;
  private Transform textTrans;
  private long eventEndTimestamp;
  private int languageID;
  private bool hasLinkEvent;

  public override void EditorInit()
  {
    this.ResID = SharedPInt.Acquire();
    this.LanguageID = SharedPInt.Acquire();
    this.Offset = SharedPVector3.Acquire();
    this.UseLocalOffset = SharedPBool.Acquire();
    this.IsFollow = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.LanguageID?.SafeSetReferenceID(uid);
    this.Offset?.SafeSetReferenceID(uid);
    this.UseLocalOffset?.SafeSetReferenceID(uid);
    this.IsFollow?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    TextMeshComponent textMeshComponent = ReferencePool.Acquire<TextMeshComponent>();
    textMeshComponent.ResID = this.ResID?.Copy();
    textMeshComponent.LanguageID = this.LanguageID?.Copy();
    textMeshComponent.Offset = this.Offset?.Copy();
    textMeshComponent.UseLocalOffset = this.UseLocalOffset?.Copy();
    textMeshComponent.IsFollow = this.IsFollow?.Copy();
    textMeshComponent.DestroyType = this.DestroyType;
    return (IComponent) textMeshComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPInt languageId = this.LanguageID;
    if (languageId != null)
      ((IReference) languageId).Release();
    SharedPVector3 offset = this.Offset;
    if (offset != null)
      ((IReference) offset).Release();
    SharedPBool useLocalOffset = this.UseLocalOffset;
    if (useLocalOffset != null)
      ((IReference) useLocalOffset).Release();
    SharedPBool isFollow = this.IsFollow;
    if (isFollow == null)
      return;
    ((IReference) isFollow).Release();
  }

  public override bool OnEnter()
  {
    if (this.countdownTimer.IsValid)
      Timing.KillCoroutines(this.countdownTimer);
    SharedPInt resId = this.ResID;
    int excelID = resId != null ? resId.GetValue() : 0;
    SharedPInt languageId = this.LanguageID;
    this.languageID = languageId != null ? languageId.GetValue() : 0;
    SharedPVector3 offset1 = this.Offset;
    Vector3 offset = offset1 != null ? offset1.GetValue() : Vector3.zero;
    SharedPBool useLocalOffset1 = this.UseLocalOffset;
    bool useLocalOffset = (useLocalOffset1 != null ? (useLocalOffset1.GetValue() ? 1 : 0) : 0) != 0;
    SharedPBool isFollow1 = this.IsFollow;
    bool isFollow = (isFollow1 != null ? (isFollow1.GetValue() ? 1 : 0) : 0) != 0;
    this.eventEndTimestamp = 0L;
    this.hasLinkEvent = false;
    if (this.m_Entity.linkInteractiveUnit != null && this.m_Entity.linkInteractiveUnit.InteractionLevelSht != null && this.m_Entity.linkInteractiveUnit.InteractionLevelSht.LinkEvent != 0)
    {
      this.hasLinkEvent = true;
      EventData eventSvrDataById = GameEntry.Lua.GetEventSvrDataById(this.m_Entity.linkInteractiveUnit.InteractionLevelSht.LinkEvent);
      if (eventSvrDataById != null && eventSvrDataById.endTimestamp != 0)
        this.eventEndTimestamp = (long) eventSvrDataById.endTimestamp;
    }
    if (excelID == 0)
      return false;
    if ((this.DestroyType & TextMeshComponent.UIDestroyType.OnInteract) != (TextMeshComponent.UIDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    if ((this.DestroyType & TextMeshComponent.UIDestroyType.ExitCollider) != (TextMeshComponent.UIDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    if ((this.DestroyType & TextMeshComponent.UIDestroyType.InteractEnd) != (TextMeshComponent.UIDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "UIDestroyPriceComponent", new Action(this.InterEnd));
    this.uiData = EntityExtension.ShowCommonEntity(excelID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if ((UnityEngine.Object) this.m_EntityObj == (UnityEngine.Object) null)
        return;
      entity.transform.localScale = Vector3.one;
      this.textTrans = entity.transform.Find("Root/Text");
      if ((bool) (UnityEngine.Object) this.textTrans)
      {
        this.tmpText = this.textTrans.GetComponent<TextMeshPro>();
        if (!this.hasLinkEvent)
        {
          this.textTrans.gameObject.CustomActive(this.languageID > 0);
          if (this.languageID > 0 && (bool) (UnityEngine.Object) this.tmpText)
            this.tmpText.text = LanguageManager.GetText(this.languageID);
        }
        else if (this.eventEndTimestamp > 0L)
          this.RefreshCountdownText();
        else
          this.textTrans.gameObject.CustomActive(false);
      }
      if (isFollow)
      {
        Follower follower = entity.gameObject.SafeAddComponent<Follower>();
        follower.SetFollow(this.m_EntityObj.transform, true);
        follower.SetTranslationOffset(offset);
        follower.constraintActive = true;
      }
      else
      {
        entity.transform.SetPositionAndRotation(this.m_EntityObj.transform.position, this.m_EntityObj.transform.rotation);
        if (useLocalOffset)
          entity.transform.localPosition += offset;
        else
          entity.transform.position += offset;
      }
    }));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (this.countdownTimer.IsValid)
    {
      Timing.KillCoroutines(this.countdownTimer);
      this.countdownTimer = new CoroutineHandle();
    }
    this.HideEntity();
    this.RemoveEvent();
    return base.OnExit();
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    this.HideEntity();
    this.RemoveEvent();
  }

  private void OnInteract()
  {
    this.HideEntity();
    this.RemoveEvent();
  }

  private void InterEnd()
  {
    this.HideEntity();
    this.RemoveEvent();
  }

  private void RemoveEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "UIDestroyPriceComponent", new Action(this.InterEnd));
  }

  private void HideEntity()
  {
    if (this.countdownTimer.IsValid)
    {
      Timing.KillCoroutines(this.countdownTimer);
      this.countdownTimer = new CoroutineHandle();
    }
    if (this.uiData == null)
      return;
    EntityExtension.HideEntityWithLoading(this.uiData.Id);
    this.uiData = (CommonEntityData) null;
    this.tmpText = (TextMeshPro) null;
    this.textTrans = (Transform) null;
  }

  private void RefreshCountdownText()
  {
    if ((UnityEngine.Object) this.textTrans == (UnityEngine.Object) null || (UnityEngine.Object) this.tmpText == (UnityEngine.Object) null || this.eventEndTimestamp == 0L)
      return;
    long num = this.eventEndTimestamp - DateUtility.GetServerTime();
    if (num <= 0L)
    {
      this.textTrans.gameObject.CustomActive(false);
      if (!this.countdownTimer.IsValid)
        return;
      Timing.KillCoroutines(this.countdownTimer);
      this.countdownTimer = new CoroutineHandle();
    }
    else if (num > 86400L)
    {
      this.textTrans.gameObject.CustomActive(false);
      if (this.countdownTimer.IsValid)
        return;
      this.countdownTimer = Timing.CallPeriodically((float) int.MaxValue, 1f, new Action(this.UpdateCountdown), (GameObject) null, MEC.Segment.LateUpdate);
    }
    else
    {
      this.tmpText.text = $"{(int) (num / 3600L):D2}:{(int) (num % 3600L / 60L):D2}:{(int) (num % 60L):D2}";
      this.textTrans.gameObject.CustomActive(true);
      if (this.countdownTimer.IsValid)
        return;
      this.countdownTimer = Timing.CallPeriodically((float) int.MaxValue, 1f, new Action(this.UpdateCountdown), (GameObject) null, MEC.Segment.LateUpdate);
    }
  }

  private void UpdateCountdown() => this.RefreshCountdownText();

  [Flags]
  public enum UIDestroyType : byte
  {
    FollowEntity = 1,
    OnInteract = 2,
    ExitCollider = 4,
    InteractEnd = 8,
  }
}
