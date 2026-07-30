// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.SkillAbility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultInputName("Fire1")]
[DefaultItemStateIndex(2)]
[DefaultState("Use")]
[AllowDuplicateTypes]
public class SkillAbility : Ability
{
  public SkillButtonUIBase m_SkillButtonUI;
  protected PlayerInput m_PlayerInput;
  protected CharacterUnit m_CharacterUnit;
  protected SkillUnitBase m_OldSkillUnit;
  protected SkillUnitBase m_SkillUnit;
  protected SkillAnimationType _priority;
  protected AllSkillSht _skillSht;
  public float SkillStartTime;

  public int m_SkillId { get; set; }

  public SkillIndex m_SkillIndex { get; set; }

  public virtual bool SkillCanReceiveMultipleStart { get; set; } = true;

  public override bool CanReceiveMultipleStarts => this.SkillCanReceiveMultipleStart;

  public override bool IsConcurrent => true;

  public CharacterUnit CharacterUnit => this.m_CharacterUnit;

  public SkillUnitBase RuntimeSkillUnit => this.m_SkillUnit;

  public SkillAnimationType Priority => this._priority;

  public SkillState GetSkillState()
  {
    SkillUnitBase skillUnit = this.m_SkillUnit;
    return skillUnit == null ? SkillState.None : skillUnit.GetState();
  }

  public virtual void Initialize(CharacterUnit characterUnit)
  {
    if (!this.AssertSkill())
      return;
    this.SkillCanReceiveMultipleStart = true;
    this.m_CharacterUnit = characterUnit;
    this.m_characterObject = this.m_CharacterUnit.beObject;
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null)
      return;
    this.m_PlayerInput = this.m_characterObject.CharacterLocomotionHandler.getPlayerInput;
    this.TryGetSkillUnitBase(out this.m_SkillUnit);
    this._skillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(this.m_SkillId);
    this._priority = this._skillSht.SkillAnimationType;
    this.OnRefreshBindBtn();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  protected virtual bool TryGetSkillUnitBase(out SkillUnitBase skillUnit)
  {
    if (!SkillUnitBase.TryGetCharacterSkillUnit(this.m_SkillId, this.m_CharacterUnit, this.m_SkillIndex, out skillUnit))
      return false;
    skillUnit.CacheInputs(this.m_PlayerInput, this.m_SkillId.ToString());
    this._priority = skillUnit.Priority;
    return true;
  }

  public bool InRecover()
  {
    SkillUnitBase skillUnit = this.m_SkillUnit;
    return skillUnit == null || skillUnit.InRecover;
  }

  protected virtual bool CommonConditionCanStartSkill()
  {
    if (this.m_SkillId == 0)
      return false;
    if (this.m_SkillUnit == null)
      this.TryGetSkillUnitBase(out this.m_SkillUnit);
    if (!base.CanStartAbility())
      return false;
    CharacterUnit characterUnit = this.m_CharacterUnit;
    if ((characterUnit != null ? (characterUnit.Invalid() ? 1 : 0) : 1) != 0 || this.m_SkillUnit == null)
      return false;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      if ((this.m_SkillIndex == SkillIndex.Skill_R1 || this.m_SkillIndex == SkillIndex.Skill_R2) && this.m_SkillUnit is MultiRSkill skillUnit1)
      {
        if (this.m_PlayerInput is CODEROR.Scripts.Battle.Multiplayer.VirtualInput)
        {
          if (skillUnit1._characterUnit.IsLocalPlayer())
          {
            skillUnit1._characterUnit = this.m_PlayerInput.gameObject.TryGetBeUnit() as CharacterUnit;
            return false;
          }
        }
        else
          skillUnit1._characterUnit = (CharacterUnit) Singleton<CharacterManager>.GetInstance().Character;
      }
      if ((this.m_SkillIndex == SkillIndex.Skill_Team_QTE1 || this.m_SkillIndex == SkillIndex.Skill_Team_QTE2) && this.m_SkillUnit is MultiQTESkill skillUnit2)
      {
        if (this.m_PlayerInput is CODEROR.Scripts.Battle.Multiplayer.VirtualInput)
        {
          if (skillUnit2._characterUnit.IsLocalPlayer())
          {
            skillUnit2._characterUnit = this.m_PlayerInput.gameObject.TryGetBeUnit() as CharacterUnit;
            return false;
          }
        }
        else
          skillUnit2._characterUnit = (CharacterUnit) Singleton<CharacterManager>.GetInstance().Character;
      }
    }
    return this.m_SkillUnit.CanStartSkill();
  }

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    if (this.m_SkillUnit == null || !this.m_SkillUnit.HasFlag(SkillFlag.IgnoreInput))
      return base.CanInputStartAbility(playerInput);
    this.m_SkillUnit.ForcePress();
    return true;
  }

  public override bool CanStartAbility()
  {
    if (this.m_SkillUnit == null)
      this.TryGetSkillUnitBase(out this.m_SkillUnit);
    if (this.m_SkillUnit == null)
    {
      LogManager.LogError($"获取 m_SkillUnit 失败{this.m_SkillId}");
      SkillDebugLogger.LogStartPrevented(this, "m_SkillUnit is null");
      return false;
    }
    if (this.m_SkillUnit.HasFlag(SkillFlag.BlockSkill) && !this.m_SkillUnit.HasFlag(SkillFlag.IgnoreBlockSkill))
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "SkillFlag.BlockSkill without IgnoreBlockSkill");
      return false;
    }
    if (this.m_CharacterUnit.HasState(StateFlag.BlockSkill) && this.m_SkillIndex != SkillIndex.Skill_M && this.m_SkillIndex != SkillIndex.Skill_ExitTransform)
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "CharacterUnit StateFlag.BlockSkill");
      return false;
    }
    if (this.m_CharacterUnit.HasState(StateFlag.SkillSilence))
    {
      switch (this.m_SkillIndex)
      {
        case SkillIndex.Skill_R:
        case SkillIndex.Skill_A1:
        case SkillIndex.Skill_QTE:
        case SkillIndex.Skill_Team_QTE1:
        case SkillIndex.Skill_Team_QTE2:
        case SkillIndex.Skill_A5:
        case SkillIndex.Skill_R4:
          LuaCSharpBridgeUtil.ShowTips("被沉默", LuaCSharpBridgeUtil.BattleToastTypeEnums.NotRepeat);
          this.DispatchButtonStateEvent(false);
          SkillDebugLogger.LogStartPrevented(this, "SkillSilence restricts current skill index");
          return false;
      }
    }
    if (this.IsActive && this.m_SkillUnit.AnimationType != AnimationType.SelfBreak)
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "Already active and AnimationType != SelfBreak");
      return false;
    }
    if (this.IsActive && !this.m_SkillUnit.InRecover)
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "Already active and not InRecover");
      return false;
    }
    if (!this.CommonConditionCanStartSkill())
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "CommonConditionCanStartSkill returned false");
      return false;
    }
    if ((UnityEngine.Object) this.m_SkillButtonUI != (UnityEngine.Object) null && !this.m_SkillButtonUI.gameObject.activeSelf)
    {
      SkillDebugLogger.LogStartPrevented(this, "SkillButtonUI inactive");
      return false;
    }
    if ((UnityEngine.Object) this.m_PlayerInput == (UnityEngine.Object) null)
    {
      this.DispatchButtonStateEvent(false);
      SkillDebugLogger.LogStartPrevented(this, "PlayerInput is null");
      return false;
    }
    this.DispatchButtonStateEvent(true);
    return true;
  }

  private void DispatchButtonStateEvent(bool canStartAbility)
  {
    if ((UnityEngine.Object) this.m_SkillButtonUI == (UnityEngine.Object) null || (UnityEngine.Object) this.m_PlayerInput == (UnityEngine.Object) null)
      return;
    if (this.m_PlayerInput.GetButtonDown(this.m_InputNames[0]))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_SkillButtonUI.gameObject, "SkillBtnDown", canStartAbility);
    else if (this.m_PlayerInput.GetButtonUp(this.m_InputNames[0]))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_SkillButtonUI.gameObject, "SkillBtnUp", canStartAbility);
    }
    else
    {
      if (!this.m_PlayerInput.GetLongPress(this.m_InputNames[0], 2f, false))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_SkillButtonUI.gameObject, "SkillBtnLongPress", canStartAbility);
    }
  }

  protected override void AbilityStarted()
  {
    this.TryGetSkillUnitBase(out this.m_SkillUnit);
    if (this.m_SkillUnit == null)
      return;
    if (this.m_OldSkillUnit != this.m_SkillUnit)
    {
      this.m_OldSkillUnit?.StopSkill();
      this.m_OldSkillUnit = this.m_SkillUnit;
    }
    if (this.m_SkillIndex != SkillIndex.Skill_A4 && this.m_SkillIndex != SkillIndex.Skill_T2 && this.m_SkillIndex != SkillIndex.Skill_T1)
      this.m_CharacterUnit.SetStateMachine("STATE_AIM8DIR");
    else if (this.m_SkillUnit.mCombatState == 1)
      this.m_CharacterUnit.SetStateMachine("STATE_AIM8DIR");
    this.m_SkillUnit.StartSkill(this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", this.m_SkillIndex == SkillIndex.Skill_R ? Singleton<TeamManager>.instance.GetSkillTypeByID(this.m_SkillId) : this.m_SkillIndex);
    this.m_characterObject.TryExitFocusBySkill();
    this.RecordSkillStartTime();
    base.AbilityStarted();
  }

  protected void RecordSkillStartTime() => this.SkillStartTime = Time.time;

  public override void Update()
  {
    base.Update();
    if (!this.IsActive || this.m_SkillUnit == null || this.m_SkillUnit.SkillRunning)
      return;
    this.StopAbility(true);
  }

  public override bool CanStopAbility()
  {
    SkillUnitBase skillUnit = this.m_SkillUnit;
    return skillUnit == null || !skillUnit.SkillRunning;
  }

  public override void WillTryStopAbility()
  {
    this.m_SkillUnit?.WillTryStopAbility();
    base.WillTryStopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    this.m_SkillUnit?.StopSkill();
    base.AbilityStopped(force);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    switch (startingAbility)
    {
      case SkillAbility skillAbility:
        if (this.m_SkillUnit != null)
        {
          int num = this.m_SkillUnit.ShouldBlockAbilityStart(skillAbility) ? 1 : 0;
          if (num == 0)
            return num != 0;
          SkillDebugLogger.LogBlocked(this, skillAbility, $"ShouldBlockAbilityStart by priority={this._priority} vs {skillAbility._priority}");
          return num != 0;
        }
        int num1 = this.BlockSkillAbility(skillAbility) ? 1 : 0;
        if (num1 == 0)
          return num1 != 0;
        SkillAbility blocked = skillAbility;
        // ISSUE: variable of a boxed type
        var priority1 = (Enum) this._priority;
        // ISSUE: variable of a boxed type
        var priority2 = (Enum) skillAbility._priority;
        SkillUnitBase skillUnit = this.m_SkillUnit;
        // ISSUE: variable of a boxed type
        var local = (ValueType) (bool) (skillUnit == null || (!skillUnit.InRecover));
        string reason = $"BlockSkillAbility by priority={priority1} vs {priority2} recover={local}";
        SkillDebugLogger.LogBlocked(this, blocked, reason);
        return num1 != 0;
      case FocusState focusState:
        if (!this._skillSht.IntoFocus)
        {
          focusState.Pause(this);
          break;
        }
        break;
    }
    return false;
  }

  private bool BlockSkillAbility(SkillAbility otherSkill)
  {
    bool flag = false;
    if (this.m_SkillId == otherSkill.m_SkillId)
      return this.m_SkillIndex == otherSkill.m_SkillIndex;
    switch (this._priority)
    {
      case SkillAnimationType.Secondary:
        flag = otherSkill._priority == SkillAnimationType.Secondary;
        break;
      case SkillAnimationType.Driven:
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Driven:
          case SkillAnimationType.Active:
          case SkillAnimationType.Alteration:
            flag = !this.m_SkillUnit.InRecover;
            break;
        }
        break;
      case SkillAnimationType.Active:
        if (otherSkill._priority == SkillAnimationType.Particular)
        {
          flag = true;
          break;
        }
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Driven:
          case SkillAnimationType.Active:
          case SkillAnimationType.HighActive:
          case SkillAnimationType.Motility:
          case SkillAnimationType.Alteration:
          case SkillAnimationType.LowMotility:
            flag = !this.m_SkillUnit.InRecover;
            break;
        }
        break;
      case SkillAnimationType.Particular:
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
        }
        break;
      case SkillAnimationType.HighActive:
        if (otherSkill._priority == SkillAnimationType.Particular)
        {
          flag = true;
          break;
        }
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Active:
          case SkillAnimationType.HighActive:
          case SkillAnimationType.Motility:
          case SkillAnimationType.Alteration:
          case SkillAnimationType.LowMotility:
            flag = !this.m_SkillUnit.InRecover;
            break;
        }
        break;
      case SkillAnimationType.Motility:
        if (otherSkill._priority == SkillAnimationType.Particular)
        {
          flag = true;
          break;
        }
        if (otherSkill._priority == SkillAnimationType.Alteration)
        {
          flag = !this.m_SkillUnit.InRecover;
          break;
        }
        break;
      case SkillAnimationType.HighMotility:
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Alteration:
            flag = !this.m_SkillUnit.InRecover;
            break;
        }
        break;
      case SkillAnimationType.LowMotility:
        switch (otherSkill._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
          default:
            if (otherSkill._priority == SkillAnimationType.Alteration)
            {
              flag = !this.m_SkillUnit.InRecover;
              break;
            }
            break;
        }
        break;
    }
    return flag;
  }

  private bool StopSkillAbility(SkillAbility other)
  {
    bool flag = false;
    if (this.m_SkillId == other.m_SkillId)
      return this.m_SkillIndex == other.m_SkillIndex;
    switch (this._priority)
    {
      case SkillAnimationType.Synchronize:
        flag = false;
        break;
      case SkillAnimationType.Secondary:
        flag = false;
        break;
      case SkillAnimationType.Driven:
        switch (other._priority)
        {
          case SkillAnimationType.Driven:
          case SkillAnimationType.Active:
            flag = other.InRecover();
            break;
        }
        break;
      case SkillAnimationType.Active:
        switch (other._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
          default:
            switch (other._priority)
            {
              case SkillAnimationType.Driven:
              case SkillAnimationType.Active:
              case SkillAnimationType.Motility:
              case SkillAnimationType.Alteration:
              case SkillAnimationType.LowMotility:
                flag = other.InRecover();
                break;
            }
            break;
        }
        break;
      case SkillAnimationType.Particular:
        if (other._priority == SkillAnimationType.Secondary)
        {
          flag = true;
          break;
        }
        break;
      case SkillAnimationType.HighActive:
        switch (other._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
          default:
            switch (other._priority)
            {
              case SkillAnimationType.Driven:
              case SkillAnimationType.Active:
              case SkillAnimationType.Motility:
              case SkillAnimationType.Alteration:
              case SkillAnimationType.LowMotility:
                flag = other.InRecover();
                break;
            }
            break;
        }
        break;
      case SkillAnimationType.Motility:
        if (other._priority == SkillAnimationType.Particular)
        {
          flag = true;
          break;
        }
        switch (other._priority)
        {
          case SkillAnimationType.Driven:
          case SkillAnimationType.Active:
          case SkillAnimationType.HighActive:
          case SkillAnimationType.Alteration:
            flag = other.InRecover();
            break;
        }
        break;
      case SkillAnimationType.Alteration:
        switch (other._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
          default:
            switch (other._priority)
            {
              case SkillAnimationType.Driven:
              case SkillAnimationType.Active:
              case SkillAnimationType.HighActive:
              case SkillAnimationType.Motility:
              case SkillAnimationType.HighMotility:
              case SkillAnimationType.LowMotility:
                flag = other.InRecover();
                break;
            }
            break;
        }
        break;
      case SkillAnimationType.HighMotility:
        flag = false;
        break;
      case SkillAnimationType.LowMotility:
        switch (other._priority)
        {
          case SkillAnimationType.Secondary:
          case SkillAnimationType.Particular:
            flag = true;
            break;
          default:
            switch (other._priority)
            {
              case SkillAnimationType.Driven:
              case SkillAnimationType.Active:
              case SkillAnimationType.HighActive:
              case SkillAnimationType.Alteration:
                flag = other.InRecover();
                break;
            }
            break;
        }
        break;
    }
    return flag;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    switch (activeAbility)
    {
      case DashRun _:
        return true;
      case SkillAbility skillAbility:
        return this.m_SkillUnit != null ? this.m_SkillUnit.ShouldStopActiveAbility(skillAbility) : this.StopSkillAbility(skillAbility);
      default:
        return false;
    }
  }

  public override bool ShouldBeInterruptedByActiveAbility(Ability ability)
  {
    if (!(ability is SkillAbility skillAbility) || this.m_SkillUnit == null)
      return false;
    int num = this.m_SkillUnit.ShouldBeInterruptedByActiveAbility(skillAbility) ? 1 : 0;
    if (num == 0)
      return num != 0;
    SkillDebugLogger.LogInterrupted(skillAbility, this.m_SkillUnit, nameof (ShouldBeInterruptedByActiveAbility));
    return num != 0;
  }

  public override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  private bool AssertSkill()
  {
    if (this.m_SkillId == 0)
    {
      LogManager.LogError("@策划: 技能ID为0");
      return false;
    }
    if (!((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null))
      return true;
    LogManager.LogError("角色加载失败");
    return false;
  }

  public bool HasFlag(SkillFlag flag)
  {
    return this.m_SkillUnit != null && (this.m_SkillUnit.Flag & flag) != 0;
  }

  public void SetFlag(SkillFlag flag)
  {
    if (this.m_SkillUnit == null)
      return;
    this.m_SkillUnit.Flag = flag;
  }

  public void AddFlag(SkillFlag flag)
  {
    if (this.m_SkillUnit == null)
      return;
    this.m_SkillUnit.Flag |= flag;
  }

  public void RemoveFlag(SkillFlag flag)
  {
    if (this.m_SkillUnit == null)
      return;
    this.m_SkillUnit.Flag &= ~flag;
  }

  public bool ButtonUp()
  {
    return !((UnityEngine.Object) this.m_SkillButtonUI == (UnityEngine.Object) null) && this.m_PlayerInput.GetButtonUp(this.m_InputNames[0]);
  }

  public bool ButtonBeingPressed()
  {
    return !((UnityEngine.Object) this.m_SkillButtonUI == (UnityEngine.Object) null) && this.m_PlayerInput.GetButton(this.m_InputNames[0]);
  }

  private void OnRefreshBindBtn()
  {
    SkillConfig.CustomKeyboardType keyboardType;
    if (!SkillConfig.CustomKeyboardTypeDic.TryGetValue(this.m_SkillIndex, out keyboardType))
      return;
    this.RefreshBindBtn(keyboardType);
  }

  public override void CheckInput(PlayerInput playerInput)
  {
    if (this.m_SkillIndex == SkillIndex.Skill_T1 || this.m_SkillIndex == SkillIndex.Skill_T2)
      return;
    base.CheckInput(playerInput);
  }
}
