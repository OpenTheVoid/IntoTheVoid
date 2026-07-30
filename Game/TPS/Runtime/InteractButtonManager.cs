// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractButtonManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using ControlFreak2.Internal;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InteractButtonManager : BattleSingletonBase<InteractButtonManager>
{
  private List<InteractButtonManager.InteractButtonData> m_AllButton;
  private List<InteractButtonManager.InteractButtonData> m_DelayQuitButton;
  private Queue<InteractButtonManager.InteractButtonData> m_ButtonPool;
  private Transform parentPath;
  private int maxCount;
  private int curInteractIndex;

  private int buttonResID => 61289000;

  public override void Init()
  {
    base.Init();
    this.m_AllButton = new List<InteractButtonManager.InteractButtonData>();
    this.m_DelayQuitButton = new List<InteractButtonManager.InteractButtonData>();
    this.m_ButtonPool = new Queue<InteractButtonManager.InteractButtonData>();
    this.maxCount = 0;
    this.curInteractIndex = 0;
  }

  public override void UnInit()
  {
    base.UnInit();
    this.maxCount = 0;
    this.curInteractIndex = 0;
    if (this.m_AllButton != null)
    {
      for (int index = 0; index < this.m_AllButton.Count; ++index)
      {
        InteractButtonManager.InteractButtonData interactButtonData = this.m_AllButton[index];
        if (interactButtonData != null)
        {
          if (interactButtonData.entityData != null)
          {
            EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
            interactButtonData.entityData = (CommonEntityData) null;
          }
          Timing.KillCoroutines(interactButtonData.delayQuit);
          this.m_AllButton[index] = (InteractButtonManager.InteractButtonData) null;
        }
      }
      this.m_AllButton.Clear();
      this.m_AllButton = (List<InteractButtonManager.InteractButtonData>) null;
    }
    if (this.m_DelayQuitButton != null)
    {
      for (int index = 0; index < this.m_DelayQuitButton.Count; ++index)
      {
        InteractButtonManager.InteractButtonData interactButtonData = this.m_DelayQuitButton[index];
        if (interactButtonData != null)
        {
          if (interactButtonData.entityData != null)
          {
            EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
            interactButtonData.entityData = (CommonEntityData) null;
          }
          Timing.KillCoroutines(interactButtonData.delayQuit);
          this.m_DelayQuitButton[index] = (InteractButtonManager.InteractButtonData) null;
        }
      }
      this.m_DelayQuitButton.Clear();
      this.m_DelayQuitButton = (List<InteractButtonManager.InteractButtonData>) null;
    }
    if (this.m_ButtonPool == null)
      return;
    while (this.m_ButtonPool.Count > 0)
    {
      InteractButtonManager.InteractButtonData interactButtonData = this.m_ButtonPool.Dequeue();
      if (interactButtonData != null)
      {
        if (interactButtonData.entityData != null)
        {
          EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
          interactButtonData.entityData = (CommonEntityData) null;
        }
        Timing.KillCoroutines(interactButtonData.delayQuit);
      }
    }
    this.m_ButtonPool.Clear();
    this.m_ButtonPool = (Queue<InteractButtonManager.InteractButtonData>) null;
  }

  public override void OnEnter()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    this.maxCount = 0;
    this.curInteractIndex = 0;
  }

  protected override void OnExit()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    this.maxCount = 0;
    this.curInteractIndex = 0;
    if (this.m_AllButton != null)
    {
      for (int index = 0; index < this.m_AllButton.Count; ++index)
      {
        InteractButtonManager.InteractButtonData interactButtonData = this.m_AllButton[index];
        if (interactButtonData != null)
        {
          if (interactButtonData.entityData != null)
          {
            EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
            interactButtonData.entityData = (CommonEntityData) null;
          }
          Timing.KillCoroutines(interactButtonData.delayQuit);
          this.m_AllButton[index] = (InteractButtonManager.InteractButtonData) null;
        }
      }
      this.m_AllButton.Clear();
    }
    if (this.m_DelayQuitButton != null)
    {
      for (int index = 0; index < this.m_DelayQuitButton.Count; ++index)
      {
        InteractButtonManager.InteractButtonData interactButtonData = this.m_DelayQuitButton[index];
        if (interactButtonData != null)
        {
          if (interactButtonData.entityData != null)
          {
            EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
            interactButtonData.entityData = (CommonEntityData) null;
          }
          Timing.KillCoroutines(interactButtonData.delayQuit);
          this.m_DelayQuitButton[index] = (InteractButtonManager.InteractButtonData) null;
        }
      }
      this.m_DelayQuitButton.Clear();
    }
    if (this.m_ButtonPool == null)
      return;
    while (this.m_ButtonPool.Count > 0)
    {
      InteractButtonManager.InteractButtonData interactButtonData = this.m_ButtonPool.Dequeue();
      if (interactButtonData != null)
      {
        if (interactButtonData.entityData != null)
        {
          EntityExtension.HideEntityWithLoading(interactButtonData.entityData.Id);
          interactButtonData.entityData = (CommonEntityData) null;
        }
        Timing.KillCoroutines(interactButtonData.delayQuit);
      }
    }
    this.m_ButtonPool.Clear();
  }

  private void Update(float timer)
  {
    if (this.m_AllButton == null)
      return;
    for (int index = 0; index < this.m_AllButton.Count; ++index)
    {
      InteractSkillButton script = this.m_AllButton[index].script;
      if ((bool) (UnityEngine.Object) script)
      {
        script.Index = index;
        script.UpdatePosition();
      }
    }
  }

  public void InitParent()
  {
    GameObject btnUI;
    if (Singleton<SkillUIManager>.instance.TryGetBtnObjBySkillIndex(SkillIndex.Skill_Use, out btnUI))
    {
      this.parentPath = btnUI.transform;
      this.Preload(3);
    }
    else
      LogManager.LogError("UCC预制体下找不到SkillIndex.Skill_Use对应的子物体");
  }

  private void Preload(int count)
  {
    for (int index = 0; index < count; ++index)
      this.m_ButtonPool.Enqueue(this.CreateButtonData(0, 1, (CallBack<InteractSkillButton>) (script =>
      {
        if (!(bool) (UnityEngine.Object) script)
          return;
        script.UIShowHide(false, true);
      })));
  }

  public void CreateButton(BeUnit beUnit, int iconResID, string text, int selectIndex)
  {
    if (beUnit == null)
      return;
    InteractButtonManager.InteractButtonData interactButtonData;
    if (this.m_ButtonPool.Count > 0)
    {
      interactButtonData = this.m_ButtonPool.Dequeue();
      interactButtonData.script.UIShowHide(true);
      interactButtonData.script.SetSprite(iconResID);
      interactButtonData.script.SetText(text);
      interactButtonData.script.Index = this.maxCount;
      interactButtonData.script.SelectIndex = selectIndex;
      interactButtonData.script.UpdatePosition(true);
      if (this.maxCount == this.curInteractIndex)
        interactButtonData.script.Select();
    }
    else
      interactButtonData = this.CreateButtonData(this.maxCount, selectIndex, (CallBack<InteractSkillButton>) (script =>
      {
        if (!(bool) (UnityEngine.Object) script)
          return;
        script.UIShowHide(true);
        script.SetSprite(iconResID);
        script.SetText(text);
        if (this.maxCount != this.curInteractIndex)
          return;
        script.Select();
      }));
    interactButtonData.beUnit = beUnit;
    this.m_AllButton.Add(interactButtonData);
    ++this.maxCount;
  }

  public void RemoveButton(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    for (int index = this.m_AllButton.Count - 1; index >= 0; --index)
    {
      if (this.m_AllButton[index].beUnit == beUnit)
        this.RemoveButton(index);
    }
  }

  public void RemoveAllButton()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>("RemoveAllInteractButton", (CharacterObject) null);
    for (int index = this.m_AllButton.Count - 1; index >= 0; --index)
      this.RemoveButton(index);
  }

  private void RemoveButton(int index, bool delayQuit = false)
  {
    if (this.maxCount < index)
      return;
    InteractButtonManager.InteractButtonData buttonData = this.m_AllButton[index];
    this.m_AllButton.RemoveAt(index);
    --this.maxCount;
    InteractSkillButton script = buttonData.script;
    if ((UnityEngine.Object) script == (UnityEngine.Object) null)
    {
      if (buttonData.entityData != null)
      {
        EntityExtension.HideEntityWithLoading(buttonData.entityData.Id);
        buttonData.entityData = (CommonEntityData) null;
      }
      Timing.KillCoroutines(buttonData.delayQuit);
    }
    else
    {
      script.Cancel();
      if (delayQuit)
      {
        this.m_DelayQuitButton.Add(buttonData);
        Timing.KillCoroutines(buttonData.delayQuit);
        buttonData.delayQuit = Timing.CallDelayed(0.21f, (Action) (() =>
        {
          script.UIShowHide(false, true);
          this.m_DelayQuitButton.Remove(buttonData);
          this.m_ButtonPool.Enqueue(buttonData);
        }));
      }
      else
      {
        script.UIShowHide(false);
        this.m_ButtonPool.Enqueue(buttonData);
      }
    }
  }

  private InteractButtonManager.InteractButtonData CreateButtonData(
    int index,
    int selectIndex,
    CallBack<InteractSkillButton> callBack = null)
  {
    InteractButtonManager.InteractButtonData buttonData = new InteractButtonManager.InteractButtonData();
    buttonData.entityData = EntityExtension.ShowCommonEntity(this.buttonResID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.parentPath);
      entity.transform.localScale = Vector3.one;
      InteractSkillButton component1 = entity.GetComponent<InteractSkillButton>();
      if ((bool) (UnityEngine.Object) component1)
      {
        component1.Index = index;
        component1.SelectIndex = selectIndex;
        component1.UpdatePosition(true);
      }
      foreach (ComponentBase component2 in entity.GetComponents<TouchControl>())
        component2.ForceInit();
      buttonData.script = component1;
      CallBack<InteractSkillButton> callBack1 = callBack;
      if (callBack1 == null)
        return;
      callBack1(component1);
    }));
    return buttonData;
  }

  public void ShiftInteractIndex(int index)
  {
    if (this.maxCount == 0)
    {
      this.curInteractIndex = index;
    }
    else
    {
      if (this.curInteractIndex < this.maxCount)
      {
        InteractSkillButton script = this.m_AllButton[this.curInteractIndex].script;
        if ((bool) (UnityEngine.Object) script)
          script.Cancel();
      }
      if (index < this.maxCount)
      {
        InteractSkillButton script = this.m_AllButton[index].script;
        if ((bool) (UnityEngine.Object) script)
          script.Select();
      }
      this.curInteractIndex = index;
    }
  }

  public void DoInteract()
  {
    int curInteractIndex = this.curInteractIndex;
    if (this.m_AllButton.Count <= curInteractIndex)
      return;
    InteractSkillButton script = this.m_AllButton[curInteractIndex].script;
    if ((UnityEngine.Object) script == (UnityEngine.Object) null)
      return;
    script.DoInteract();
    this.RemoveButton(curInteractIndex, true);
  }

  private class InteractButtonData
  {
    public CommonEntityData entityData;
    public InteractSkillButton script;
    public CoroutineHandle delayQuit;
    public BeUnit beUnit;
  }
}
