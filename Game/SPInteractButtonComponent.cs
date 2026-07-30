// Decompiled with JetBrains decompiler
// Type: SPInteractButtonComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Runtime.CompilerServices;

using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;

#nullable disable
public class SPInteractButtonComponent : EntityComponentBase
{
  public SharedPInt ResID;
  public IControlChildBase[] ControlGroup;
  public SPInteractButtonComponent.SpDestroyType DestroyType;
  private Transform parent;
  private CommonEntityData buttonEntity;
  private SPInteractButton buttonScript;
  private TMP_Text tickitCount;
  private TMP_Text remainTime;
  private CoroutineHandle handle;

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    IControlChildBase[] controlGroup = this.ControlGroup;
    if (controlGroup == null)
      return;
    controlGroup.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SPInteractButtonComponent interactButtonComponent = ReferencePool.Acquire<SPInteractButtonComponent>();
    interactButtonComponent.ResID = this.ResID?.Copy();
    IControlChildBase[] controlGroup = this.ControlGroup;
    interactButtonComponent.ControlGroup = controlGroup != null ? controlGroup.Copy() : (IControlChildBase[]) null;
    interactButtonComponent.DestroyType = this.DestroyType;
    return (IComponent) interactButtonComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    IControlChildBase[] controlGroup = this.ControlGroup;
    if (controlGroup == null)
      return;
    controlGroup.Release();
  }

  public override bool OnEnter()
  {
    GameObject btnUI;
    if ((UnityEngine.Object) this.parent == (UnityEngine.Object) null && Singleton<SkillUIManager>.instance.TryGetBtnObjBySkillIndex(SkillIndex.Skill_Use, out btnUI))
      this.parent = btnUI.transform.parent.Find("SPInteractButton");
    if ((UnityEngine.Object) this.parent == (UnityEngine.Object) null)
      return false;
    SharedPInt resId = this.ResID;
    int resID = resId != null ? resId.GetValue() : 0;
    if (resID == 0)
      return false;
    this.CreateEntity(resID);
    if ((this.DestroyType & SPInteractButtonComponent.SpDestroyType.ExitCollider) != (SPInteractButtonComponent.SpDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    if ((this.DestroyType & SPInteractButtonComponent.SpDestroyType.OnInteract) != (SPInteractButtonComponent.SpDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>("RemoveAllInteractButton", new Action<CharacterObject>(this.OnCharacterExit));
    return true;
  }

  public override bool OnExit()
  {
    this.UnInit();
    return true;
  }

  private void StartUpdate()
  {
    this.handle = Timing.CallContinuously((float) int.MaxValue, (Action) (() =>
    {
      if (this.ControlGroup == null)
        return;
      foreach (IControlChildBase controlChildBase in this.ControlGroup)
      {
        if (controlChildBase.UpdateActive())
          controlChildBase.Invoke();
      }
    }), MEC.Segment.LateUpdate);
  }

  private void CreateEntity(int resID)
  {
    this.buttonEntity = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.parent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
      if (this.ControlGroup != null)
      {
        foreach (IControlChildBase controlChildBase in this.ControlGroup)
        {
          controlChildBase?.Init(entity.transform);
          controlChildBase?.Invoke();
        }
      }
      this.buttonScript = entity.transform.GetComponent<SPInteractButton>();
      if ((bool) (UnityEngine.Object) this.buttonScript)
      {
        int machineMaxPlayTimes = LuaCSharpBridgeUtil.GetSlotMachineMaxPlayTimes();
        this.buttonScript.UIShowHide(true);
        if (machineMaxPlayTimes > 0)
        {
          this.buttonScript.SetLack(false);
          this.buttonScript.AddOnClick(new Action(this.Click));
        }
        else
        {
          this.buttonScript.SetLack(true);
          this.buttonScript.AddOnClick((Action) (() => this.buttonScript.DoLack()));
        }
      }
      this.StartUpdate();
    }));
  }

  private void Click()
  {
    if (!((UnityEngine.Object) this.m_EntityGO != (UnityEngine.Object) null))
      return;
    if (this.m_Entity != null && this.m_Entity.ExcelID == 22230055)
    {
      // ISSUE: method pointer
      GameEntry.Lua.CheckLostMailReachMaxTips(Singleton<ItemDropManager>.instance.GetSlotMachineLotteryChances(), new Action(this.\u003CClick\u003Eg__InteractEventDispatch\u007C17_0));
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_EntityGO.gameObject, "OnEntityInteractEvent", 1);
  }

  [CompilerGenerated]
  private void \u003CClick\u003Eg__InteractEventDispatch\u007C17_0()
  {
    if (!((UnityEngine.Object) this.m_EntityGO))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_EntityGO.gameObject, "OnEntityInteractEvent", 1);
  }


  private void HideEntity()
  {
    if (this.buttonEntity == null)
      return;
    EntityExtension.HideEntityWithLoading(this.buttonEntity.Id);
    this.buttonEntity = (CommonEntityData) null;
  }

  private void UnInit()
  {
    this.HideEntity();
    this.RemoveEvent();
    Timing.KillCoroutines(this.handle);
    if (this.ControlGroup != null)
    {
      foreach (IControlChildBase controlChildBase in this.ControlGroup)
        controlChildBase?.UnInit();
    }
    if (!(bool) (UnityEngine.Object) this.buttonScript)
      return;
    this.buttonScript.UIShowHide(false);
    this.buttonScript.RemoveOnClick();
    this.buttonScript = (SPInteractButton) null;
  }

  private void RemoveEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>("RemoveAllInteractButton", new Action<CharacterObject>(this.OnCharacterExit));
  }

  private void OnCharacterExit(CharacterObject characterObject) => this.UnInit();

  private void OnInteract() => this.UnInit();

  [Flags]
  public enum SpDestroyType : byte
  {
    FollowEntity = 1,
    ExitCollider = 2,
    OnInteract = 4,
  }
}
