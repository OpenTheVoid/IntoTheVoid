// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillUnitBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.Tools;
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public abstract class SkillUnitBase : DataUnit, ISkillFlag, ISnapShootUnit
{
  private const int CantMoveBuff = 13180059;
  protected int _curCd;
  protected int _maxCd;
  private SkillStatus _status;
  protected float curFrameFloat;
  protected float lastFrameFloat = -1f;
  protected int logicEndFrame;
  protected int restartFrame;
  protected bool ignoreSkillSpeed;
  protected bool useChargeTimeForAnimation;
  protected string inputName;
  private DSkillData newDataGroup;
  protected bool restartSkill;
  protected SkillRootMotion _rootMotion;
  private SkillControlDefinition skillControlDef;
  private SkillMotionDefinition[] skillMotionDefArray;
  protected AllSkillSht skillSht;
  protected float skillSpeed;
  protected float SpeedMult = 1f;
  protected float SpeedOnAftershockMult = 1f;
  protected SkillFrameSnapshot frameSnapshot;
  protected int totalFrames;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("SkillUnitBaseLogicUpdate");
  protected SkillEventTriggerBase EventTriggerBase;

  public SkillIndex RuntimeType { get; set; } = SkillIndex.Null;

  public bool InRecover { get; set; }

  public SkillAnimationType Priority => this.skillSht.SkillAnimationType;

  public string Name => this.skillSht.Name;

  protected SkillState skillState { get; set; }

  public float SkillSpeed => this.skillSpeed;

  public bool OnAftershock => this.curFrame - this.logicEndFrame > 0;

  public bool SkillRunning
  {
    get
    {
      SkillState skillState = this.skillState;
      return (skillState == SkillState.SkillStart ? 0 : (skillState != SkillState.SkillRunning ? 1 : 0)) == 0;
    }
  }

  public bool LogicEnd => this.SkillRunning && this.curFrame >= this.logicEndFrame;

  public int LogicEndFrame => this.logicEndFrame;

  public int TotalFrames => this.totalFrames;

  private bool firstEnterRecover => this.curFrame > this.logicEndFrame && !this.InRecover;

  protected int curFrame => Mathf.Min(this.totalFrames, Mathf.RoundToInt(this.curFrameFloat));

  protected int lastFrame => Mathf.RoundToInt(this.lastFrameFloat);

  private bool SkillCompleted => (double) this.lastFrameFloat >= (double) this.totalFrames;

  public int skillGroupIndex { get; set; }

  public SkillTag SkillTag => this.skillSht.SkillTag;

  public PlayerInput mPlayerInput { get; set; }

  public SkillButtonUIBase SkillButtonUI { get; set; }

  public string InputName => this.inputName;

  public virtual float AddEnergy => this.skillSht.AddEnergy;

  public virtual float TriggerFix => this.skillSht.TriggerFix;

  public virtual float HitRecoveryPower => this.skillSht.HitRecoveryPower;

  public virtual float mSkillMult => this.skillSht.SkillMult;

  public virtual int mCombatState => this.skillSht.CombatState;

  public virtual SkillCost CostType => this.skillSht.CostType;

  public AnimationType AnimationType => this.skillSht.AnimationType;

  protected virtual bool HasVisual => this.skillSht.AnimationType != AnimationType.No;

  protected virtual float ProtectCD => (float) this.skillSht.ProtectCD;

  public override float LocalTimeScale { get; set; } = 1f;

  public SkillFlag Flag { get; set; }

  public BeUnit OriginCreate => this.OriginalCreator;

  public static bool TryGetCharacterSkillUnit(
    int skillID,
    CharacterUnit beUnit,
    SkillIndex skillIndex,
    out SkillUnitBase skillUnit)
  {
    AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID);
    if (allSkillSht == null)
    {
      LogManager.LogError($"Error:[TryGetCharacterSkillUnit] id 非法 。beUnit{(beUnit != null ? beUnit.ExcelID : 0)} id:{skillID} index:{skillIndex}");
      skillUnit = (SkillUnitBase) null;
      return false;
    }
    if (allSkillSht.CostType != SkillCost.CustomEnergy)
    {
      switch (skillIndex)
      {
        case SkillIndex.Skill_Team_QTE1:
        case SkillIndex.Skill_Team_QTE2:
        case SkillIndex.Skill_T1:
        case SkillIndex.Skill_T2:
        case SkillIndex.Skill_R1:
        case SkillIndex.Skill_R2:
        case SkillIndex.Skill_T3:
        case SkillIndex.Skill_R3:
          beUnit = (CharacterUnit) Singleton<TeamManager>.GetInstance().TeamUnit;
          break;
      }
    }
    if (beUnit == null)
    {
      skillUnit = (SkillUnitBase) null;
      return false;
    }
    if (!Singleton<SkillManager>.GetInstance().TryGetSkill(skillID, (BeUnit) beUnit, out skillUnit))
      return false;
    skillUnit.RuntimeType = skillIndex;
    return true;
  }

  public void CacheInputs(PlayerInput mInput, string input)
  {
    this.mPlayerInput = mInput;
    this.inputName = input;
  }

  public SkillState GetState() => this.skillState;

  public abstract bool CanStartSkill();

  public virtual bool CanStartOnActive() => true;

  private void UpdateValues(float timer)
  {
    if (!this.CheckCD())
      return;
    this.UpdateCoolDown(timer);
  }

  protected virtual void UpdateCoolDown(float timer)
  {
    this._curCd -= (int) ((double) timer * 1000.0);
    if (this._curCd <= 0)
      this.OnCoolDownComplete();
    else
      this.SetSkillAttrValue(SkillAttr.AttrType.CurCd, (float) this._curCd);
  }

  protected virtual void OnCoolDownComplete()
  {
    this.RemoveStatus(SkillStatus.InCooling);
    this.SetSkillAttrValue(SkillAttr.AttrType.CurCd, 0.0f);
    if (this.CostType == SkillCost.None)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int>("UISkillCompleteCoolDown", this.OriginalCreator, this.excelID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillEndCoolDown", this);
  }

  protected virtual void ExecuteEventsAfterUpdateValues()
  {
    if (!this.CheckCD() || this.CostType != SkillCost.None)
      return;
    this.OriginalCreator?.UISkillUpdateCoolDown(this.excelID, this._curCd, this._maxCd);
  }

  protected virtual void DynamicReduceCoolDown()
  {
    if (!this.OriginalCreator.HasSkill(this.excelID))
      return;
    float skillAttrValue1 = this.GetSkillAttrValue(SkillAttr.AttrType.SubtractCoolDownPercent);
    if ((double) skillAttrValue1 != 0.0)
    {
      this._curCd = (int) this.ReduceCurCooling((float) this._curCd, skillAttrValue1, true);
      this.SetSkillAttrValue(SkillAttr.AttrType.SubtractCoolDownPercent, 0.0f);
    }
    float skillAttrValue2 = this.GetSkillAttrValue(SkillAttr.AttrType.SubtractCoolDown);
    if ((double) skillAttrValue2 == 0.0)
      return;
    this._curCd = (int) this.ReduceCurCooling((float) this._curCd, skillAttrValue2 * 1000f);
    this.SetSkillAttrValue(SkillAttr.AttrType.SubtractCoolDown, 0.0f);
  }

  private float ReduceCurCooling(float curCd, float subtractCdValue, bool mult = false)
  {
    if ((double) curCd < 250.0)
      return curCd;
    return !mult ? Mathf.Max(this.ProtectCD, curCd + subtractCdValue) : Mathf.Max(this.ProtectCD, Mathf.Min(curCd - this.ProtectCD, curCd * subtractCdValue));
  }

  protected void SetSkillAttrValue(SkillAttr.AttrType attrType, float value)
  {
    this.OriginalCreator.SetSkillAttrValue(this.excelID, attrType, value);
  }

  protected float GetCreatorAttrValue(
    AttributeType type,
    AttributeStateType stateType = AttributeStateType.Final,
    bool ignoreBlock = false)
  {
    return this.OriginalCreator.GetAttrValue(type, stateType, ignoreBlock);
  }

  public float GetSkillAttrValue(SkillAttr.AttrType attrType)
  {
    return this.OriginalCreator.GetSkillAttr(this.excelID, attrType);
  }

  public float GetSkillAttrBaseValue(SkillAttr.AttrType attrType)
  {
    return this.OriginalCreator.GetSkillBaseAttr(this.excelID, attrType);
  }

  protected void AddSkillAttrValue(SkillAttr.AttrType attrType, float value)
  {
    this.OriginalCreator.AddSkillAttrValue(this.excelID, attrType, value);
  }

  public void StartCoolDown()
  {
    if (this.CheckCD() || !IInputProxyBase.IsActive)
      return;
    int skillAttrValue1 = (int) this.GetSkillAttrValue(SkillAttr.AttrType.CurCd);
    int skillAttrValue2 = (int) this.GetSkillAttrValue(SkillAttr.AttrType.MaxCd);
    if (skillAttrValue2 <= 0)
      return;
    int num = skillAttrValue1 + skillAttrValue2;
    this.SetSkillAttrValue(SkillAttr.AttrType.CurCd, (float) num);
    this.AddStatus(SkillStatus.InCooling);
    this._maxCd = skillAttrValue2;
    this._curCd = num;
    this.ExecuteOnSkillStartCoolDownEvent(skillAttrValue2);
    if (!(GlobalConfig.instance.NoSkillCoolDown | Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) this.OriginalCreator, BuffFlag.InfiniteCD)) && (!this.OriginalCreator.HasState(StateFlag.SkillA4Cd0) || this.RuntimeType != SkillIndex.Skill_A4) || !(this.OriginalCreator is CharacterUnit))
      return;
    this.SetSkillAttrValue(SkillAttr.AttrType.SubtractCoolDown, -100f);
  }

  protected virtual void ExecuteOnSkillStartCoolDownEvent(int maxCd)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int>("UISkillStartCoolDown", this.OriginalCreator, this.excelID, maxCd);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillStartCoolDown", this);
  }

  protected abstract void CalculateSkillSpeed(bool restartSkill);

  private void LoadTableData()
  {
    this.skillSht = (AllSkillSht) Singleton<ExcelDataLoader>.GetInstance().Get(this.excelID, typeof (AllSkillSht));
    if (this.skillSht != null)
      return;
    LogManager.LogError($"@策划 <color={ColorTool.red}>[AllSkillSht]</color> 技能表找不到skill[{this.excelID}]");
  }

  public override void LogicUpdate(float timer)
  {
    using (SkillUnitBase.s_PreparePerfMarker.Auto())
    {
      if (this.CheckCD())
        this.DynamicReduceCoolDown();
      this.ExecuteEventsAfterUpdateValues();
      if (this.SkillRunning)
      {
        BeUnit originalCreator1 = this.OriginalCreator;
        if ((originalCreator1 != null ? (!originalCreator1.Invalid() ? 1 : 0) : 0) != 0)
        {
          double num1 = (double) timer;
          BeUnit originalCreator2 = this.OriginalCreator;
          double num2 = originalCreator2 != null ? (double) originalCreator2.TimeScale : 1.0;
          timer = (float) (num1 * num2);
          if ((double) timer != 0.0)
          {
            if (this.HasState())
              this.SkillInterrupt();
            else
              this.RunSkill(timer);
          }
        }
        else
          this.StopSkill();
      }
      this.UpdateValues(timer);
    }
  }

  public override void LateUpdateEnd(float timer)
  {
    if (!this.SkillCompleted)
      return;
    this.StopSkill();
  }

  protected virtual bool HasState()
  {
    return this.OriginalCreator.HasState(StateFlag.InterruptSkills | StateFlag.Frozen | StateFlag.Stun);
  }

  public override void OnDestroy()
  {
    if (this.skillState != SkillState.SkillStop)
      this.EventTriggerBase?.OnDestroyEvent();
    this.EventTriggerBase?.Release();
    this.EventTriggerBase = (SkillEventTriggerBase) null;
    DynamicParamsPool.ReleaseEntityParams(this.UID);
    Singleton<ContextManager>.GetInstance().ReleaseContextData((BaseUnit) this);
    base.OnDestroy();
  }

  public void StartSkillSwitchGroupIndex(int index)
  {
    this.SetSkillGroupIndex(index, true);
    this.StartSkill();
  }

  public virtual void StartSkill(SkillAbility skillAbility = null)
  {
    if (this.frameSnapshot == null)
      this.frameSnapshot = new SkillFrameSnapshot();
    this.frameSnapshot?.Reset();
    this.restartSkill = false;
    this.SpeedOnAftershockMult = 1f;
    if (this.skillSht.Reentry)
    {
      if (this.RuntimeType != SkillIndex.Skill_N && this.SkillRunning)
      {
        if (!this.InRecover)
          return;
        this.restartSkill = true;
        this.StopSkill();
        return;
      }
    }
    else if (this.SkillRunning)
    {
      if (!this.InRecover)
        return;
      this.restartSkill = true;
      this.StopSkill();
      return;
    }
    this.InRecover = false;
    this.skillState = SkillState.SkillStartBefore;
    this.ignoreSkillSpeed = false;
    this.HasVisualGetSkillControlDef();
    if (this.skillSht.SendOnSkillStart)
      this.OnSkillStartEvent();
    this.CalculateSkillSpeed(this.restartSkill);
    this.lastFrameFloat = this.restartSkill ? (float) (this.restartFrame - 1) : -1f;
    this.curFrameFloat = this.restartSkill ? (float) this.restartFrame : 0.0f;
    this.ShouldStartCoolDown();
    this.TrySpendCost(SkillState.SkillStartBefore);
    if (!this.HasVisual)
    {
      this.EventTriggerBase.TriggerAllFrame(this);
      this.StopSkill();
    }
    else
    {
      if (this.OriginalCreator != null && (bool) (UnityEngine.Object) this.OriginalCreator.beObject)
        this.OriginalCreator.beObject.StartSkillAnim(this.excelID, this.RuntimeType, SkillFrameData.Crete((int) this.curFrameFloat, this.curFrameFloat, this.lastFrame, this.lastFrameFloat, this.skillSpeed * this.GetSkillAttrValue(SkillAttr.AttrType.SkillSpeedFix)));
      this.skillState = SkillState.SkillStart;
      this.PlayBeUnitVoice();
    }
  }

  protected virtual void PlayBeUnitVoice()
  {
  }

  protected void OnSkillStartEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillStart", this);
    if (this.RuntimeType != SkillIndex.Skill_N2)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillN2Start", this);
  }

  protected void ShouldStartCoolDown()
  {
    if (this.skillSht.TimeEnterCD != TimeEnterCD.Clicked)
      return;
    this.StartCoolDown();
  }

  protected virtual void TrySpendCost(SkillState state)
  {
    switch (state)
    {
      case SkillState.SkillStartBefore:
        if (this.skillSht.TimeCostEnergy != TimeCostEnergy.Clicked)
          break;
        this.SpendCost();
        break;
      case SkillState.SkillStop:
        if (this.skillSht.TimeCostEnergy != TimeCostEnergy.Completed)
          break;
        this.SpendCost();
        break;
    }
  }

  public virtual void SpendCost(bool isOverride = false, float costValue = 0.0f)
  {
  }

  public virtual void IgnoreAtkSpeed() => this.ignoreSkillSpeed = true;

  public virtual void RevertIgnoreAtkSpeed() => this.ignoreSkillSpeed = false;

  public virtual void UseChargeTimeForAnimation() => this.useChargeTimeForAnimation = true;

  public virtual void UnUseChargeTimeForAnimation() => this.useChargeTimeForAnimation = false;

  protected virtual void EnterSkillRecoverTime()
  {
  }

  protected virtual void RunSkill(float timer)
  {
    this.skillState = SkillState.SkillRunning;
    if (this.firstEnterRecover)
    {
      this.InRecover = true;
      this.EnterSkillRecoverTime();
    }
    if ((UnityEngine.Object) this.mPlayerInput != (UnityEngine.Object) null)
      this.RecordInput(this.inputName);
    if (this.skillMotionDefArray != null && this.curFrame != this.lastFrame)
    {
      this._rootMotion.Reset(this.excelID);
      this._rootMotion.UpdateSkillToWorldMatrix(this.OriginalCreator.beObject);
    }
    bool skillStopped = false;
    for (int frame = (double) this.lastFrame >= 0.0 ? this.lastFrame + 1 : 0; frame <= this.curFrame; ++frame)
    {
      this.TryTriggerSkillControl(frame, ref skillStopped);
      if (!skillStopped && this.SkillRunning)
        this.RootMotionOnSkill(frame);
    }
    if (skillStopped)
      return;
    if (this.lastFrame == this.curFrame)
    {
      this.TryTriggerSkillControl(this.curFrame, ref skillStopped, true);
      if (skillStopped)
        return;
    }
    if (this._rootMotion.CanMove && !this.OriginCreate.HasState(StateFlag.BlockSeek) && !this.OriginCreate.HasState(StateFlag.Stun) && !this.OriginCreate.HasState(StateFlag.Stun))
      this._rootMotion.Move(this.OriginalCreator, this.curFrameFloat, this.lastFrameFloat);
    this.UpdateSkillAnim(this.excelID, this.skillGroupIndex, SkillFrameData.Crete(this.curFrame, this.curFrameFloat, this.lastFrame, this.lastFrameFloat, this.skillSpeed * this.GetSkillAttrValue(SkillAttr.AttrType.SkillSpeedFix)));
    for (int index = 0; index < this.frameSnapshot.triggeredSkillEvents.Count; ++index)
      this.TriggerSkillEventByFrameTagId(this.frameSnapshot.triggeredSkillEvents[index]);
    if (this.OriginalCreator is EnemyUnit && this.OnAftershock)
    {
      float attrValue = this.OriginalCreator.GetAttrValue(AttributeType.PostCastDelaySpeed, AttributeStateType.Final, false);
      this.OriginalCreator.SetAttrValue(AttributeType.PostCastDelaySpeed, 0.0f);
      if ((double) attrValue != 0.0)
        this.SpeedOnAftershockMult = attrValue;
    }
    this.CalSkillSpeedByTime(timer);
    this.DrawTrajectory();
    if (this.frameSnapshot.targetFrame >= 0)
      this.SetFrame(this.frameSnapshot.targetFrame);
    if (this.frameSnapshot.Index >= 0)
      this.SetSkillGroupIndex(this.frameSnapshot.Index, this.frameSnapshot.DontRevertRecover, this.frameSnapshot.DontResetFlag);
    this.frameSnapshot.Reset();
    this.ExecuteSkillN2Event();
    if (this.OriginalCreator == null || (UnityEngine.Object) this.OriginalCreator.beObject == (UnityEngine.Object) null)
    {
      LogManager.LogError($"SetSkillGroupIndex 空指针: OriginalCreator 或 beObject 为空 - SkillID:{this.excelID}");
      this.StopSkill();
    }
    else
      this.OriginalCreator.beObject.AnimatorMonitor.SetInBrake(false);
  }

  private void SkillLOG(string log) => LogManager.LogError(log);

  private void CalSkillSpeedByTime(float timer)
  {
    float num;
    if (this.useChargeTimeForAnimation)
    {
      this.skillSpeed = (float) ((double) this.totalFrames / 30.0 / ((double) this.OriginalCreator.GetAttrValue(AttributeType.ChargeTime, AttributeStateType.Final, false) / 1000.0));
      num = this.skillSpeed;
    }
    else
      num = !this.ignoreSkillSpeed ? this.CalSkillSpeed(timer, this.skillSpeed) : this.CalSkillSpeed(timer, 1f);
    this.lastFrameFloat = this.curFrameFloat;
    this.curFrameFloat += num;
    this.curFrameFloat = Mathf.Min(this.curFrameFloat, (float) this.totalFrames);
    if (!this.restartSkill || (double) this.curFrameFloat <= (double) this.logicEndFrame)
      return;
    this.restartSkill = false;
    this.curFrameFloat = (float) this.logicEndFrame;
  }

  protected virtual float CalSkillSpeed(float timer, float skillSelfSpeed)
  {
    skillSelfSpeed *= Mathf.Clamp(30f * timer, 0.125f, 2f);
    skillSelfSpeed *= this.SpeedMult;
    if (this.OnAftershock)
      skillSelfSpeed *= this.SpeedOnAftershockMult;
    return skillSelfSpeed;
  }

  public void SetSpeed(float speedMult) => this.SpeedMult = speedMult;

  protected void RootMotionOnSkill(int frame)
  {
    if (this.RootMotionCanStart(frame))
    {
      int startFrame;
      int duration;
      this.GetFrame(frame, out startFrame, out duration);
      this._rootMotion.SetFrame(startFrame, duration);
      if (this.IsStartFrame(frame))
      {
        this._rootMotion.Reset(this.excelID);
        this._rootMotion.ClearFrameData();
        Dictionary<int, Vector3> frameData = this._rootMotion.FrameData;
        if (this.CalDynamicWorldPos(this.excelID, this.uid, frame, this.OriginalCreator.beObject.transform.position, ref frameData))
          this._rootMotion.FrameData = frameData;
        if (this.CalStaticWorldPos(frame, this.OriginalCreator.beObject.transform.position, this._rootMotion.SkillToWorldMatrix, ref frameData))
          this._rootMotion.FrameData = frameData;
        if (this.skillMotionDefArray != null)
        {
          RayCastCheck checkCond = this.skillMotionDefArray.SelectSkillMotionDefinition(frame).GetCheckCond();
          if (checkCond == null)
          {
            this._rootMotion.CanMove = true;
          }
          else
          {
            this._rootMotion.SetLayMask(checkCond.MoveCheckLayer, checkCond.MoveStopLayer);
            if (checkCond.MoveCheckLayer.value == 0)
            {
              this._rootMotion.CanMove = true;
            }
            else
            {
              this._rootMotion.CanMove = !this._rootMotion.CheckCollision(this.OriginalCreator);
              if (!this._rootMotion.CanMove)
                Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this.OriginalCreator, 13180059);
            }
          }
        }
        this._rootMotion.UpdateFrame(this.curFrameFloat, this.lastFrameFloat);
        this._rootMotion.BeginRootMotion(this.OriginalCreator);
      }
      if (this.IsEndFrame(frame))
        this._rootMotion.EndRootMotion(this.OriginalCreator);
      if (!this._rootMotion.CanMove)
      {
        this._rootMotion.ResetRootMotion(this.OriginalCreator);
      }
      else
      {
        if (this.skillMotionDefArray == null)
          return;
        this._rootMotion.UseAstarPath = this.skillMotionDefArray.GetUseAstar(frame);
      }
    }
    else
    {
      this._rootMotion.ResetRootMotion(this.OriginalCreator);
      this._rootMotion.CanMove = false;
    }
  }

  private void ExecuteSkillN2Event()
  {
    if (this.RuntimeType != SkillIndex.Skill_N2)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillN2Update", this);
  }

  protected virtual void UpdateSkillAnim(int skillId, int groupIndex, SkillFrameData frameData)
  {
    this.OriginalCreator?.beObject.UpdateSkillAnim(skillId, groupIndex, frameData);
  }

  protected virtual void RecordInput(string input)
  {
    if (this.mPlayerInput.GetButtonDown(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonDownEvent;
    else if (this.mPlayerInput.GetButtonUp(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpEvent;
    if (this.mPlayerInput.GetButton(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonDownState;
    else
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpState;
  }

  private void SetFrame(int targetFrame)
  {
    this.lastFrameFloat = (float) (targetFrame - 1);
    this.curFrameFloat = (float) targetFrame;
  }

  private void SetSkillGroupIndex(int index, bool dontRevertRecover, bool dontResetFlag = false)
  {
    if (this.skillGroupIndex != index && !dontRevertRecover)
      this.InRecover = false;
    this.skillGroupIndex = index;
    if (!dontResetFlag)
      this.ResetFlag();
    if (this.OriginalCreator == null || (UnityEngine.Object) this.OriginalCreator.beObject == (UnityEngine.Object) null)
    {
      LogManager.LogError($"SetSkillGroupIndex 空指针: OriginalCreator 或 beObject 为空 - SkillID:{this.excelID}");
    }
    else
    {
      this.skillControlDef = this.GetSkillControlDef(this.ExcelID, this.skillGroupIndex, out this.totalFrames, out this.logicEndFrame, out this.restartFrame, out this.skillMotionDefArray);
      this.CalculateSkillSpeed(this.restartSkill);
    }
  }

  private void ResetFlag()
  {
    this.RemoveFlag(SkillFlag.SkillBlockInputMove);
    this.RemoveFlag(SkillFlag.SkillBlockInputRotate);
    this.RemoveFlag(SkillFlag.SkillBlockInputCamera);
    this.RemoveFlag(SkillFlag.SkillBlockJump);
  }

  private SkillControlDefinition GetSkillControlDef(
    int id,
    int index,
    out int duration,
    out int endFrame,
    out int reFrame,
    out SkillMotionDefinition[] definition)
  {
    return this.OriginalCreator.beObject.GetSkillControlDef(id, index, out duration, out endFrame, out reFrame, out definition);
  }

  public void TryTriggerSkillControl(int frame, ref bool skillStopped, bool reEnter = false)
  {
    SkillControlComponent[] controlComponentArray;
    if (this.isDestroyed || this.skillControlDef == null || !this.skillControlDef.SkillCompsUpdate.TryGetValue(frame, out controlComponentArray))
      return;
    foreach (SkillControlComponent controlComponent in controlComponentArray)
      controlComponent?.Update(this, frame, this.frameSnapshot, ref skillStopped, reEnter);
  }

  public void ExecuteStopSkillClipEvent(int frame)
  {
    if (this.isDestroyed || this.OriginalCreator == null || (UnityEngine.Object) this.OriginalCreator.beObject == (UnityEngine.Object) null)
      return;
    this.OriginalCreator.beObject.StopSkill(this.excelID, this, frame);
  }

  public void TriggerSkillEventByFrameTagId(int tagId)
  {
    this.EventTriggerBase.TriggerSkillEventByFrameTagId(tagId, this);
  }

  public void SkillInterrupt()
  {
    this.Stop();
    this.InterruptSkillAnimGraph();
    SkillDebugLogger.LogRuntimeInterrupt(this, "SkillInterrupt() invoked");
  }

  public virtual void StopSkill()
  {
    switch (this.skillState)
    {
      case SkillState.None:
        break;
      case SkillState.SkillStop:
        break;
      default:
        this.Stop();
        this.StopSkillAnimGraph();
        break;
    }
  }

  private void Stop()
  {
    switch (this.skillState)
    {
      case SkillState.None:
        break;
      case SkillState.SkillStop:
        break;
      default:
        this._rootMotion.ResetRootMotion(this.OriginalCreator);
        this.skillState = SkillState.SkillStop;
        this.ExecuteStopSkillClipEvent(this.curFrame);
        this.ExecuteSkillCompleteEvent();
        this.ExecuteStopLogicEvent();
        this.StopSkillState();
        this.StopSkillResetData();
        break;
    }
  }

  private void StopSkillResetData()
  {
    this.SnapShot?.Recycle();
    this.SnapShot = (BeUnitSnapShot) null;
    this.skillGroupIndex = 0;
    this.lastFrameFloat = -1f;
    if (!((UnityEngine.Object) this.newDataGroup != (UnityEngine.Object) null))
      return;
    this.newDataGroup.Release();
    this.newDataGroup = (DSkillData) null;
  }

  private void StopSkillState()
  {
    if (this.skillSht.TimeEnterCD == TimeEnterCD.Completed)
      this.StartCoolDown();
    this.TrySpendCost(SkillState.SkillStop);
  }

  private void StopSkillAnimGraph()
  {
    if (!((UnityEngine.Object) this.OriginalCreator.beObject != (UnityEngine.Object) null))
      return;
    this.OriginalCreator.beObject.StopSkill(this.excelID);
  }

  private void InterruptSkillAnimGraph()
  {
    if (!((UnityEngine.Object) this.OriginalCreator.beObject != (UnityEngine.Object) null))
      return;
    this.OriginalCreator.beObject.StopSkill(this.excelID, 0.2f);
  }

  private void ExecuteStopLogicEvent()
  {
    this.TriggerSkillEventByFrameTagId(SkillConfig.StopTag);
    this.EventTriggerBase?.OnDestroyEvent();
  }

  private void ExecuteSkillCompleteEvent()
  {
    if (this.RuntimeType == SkillIndex.Skill_N2)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillN2Stop", this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) this.OriginalCreator, "OnSkillComplete", this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("OnSkillComplete", this.RuntimeType);
  }

  private void InitEditorData()
  {
    if (this.EventTriggerBase != null)
      return;
    this.EventTriggerBase = SkillEventTriggerBase.Acquire();
  }

  private Action<int> GenInputChangeValueFunc(SkillInputChangeValueComponent com)
  {
    return (Action<int>) (frame =>
    {
      if (frame * 1000 / Application.targetFrameRate > com.TimeOut.Value)
        return;
      switch (com.inputChangeValueType)
      {
        case InputChangeValueType.置为:
          com.R_Value.Value = com.ValueModifier.Value;
          break;
        case InputChangeValueType.累加:
          com.R_Value.Value += com.ValueModifier.Value;
          break;
        case InputChangeValueType.累乘:
          com.R_Value.Value *= com.ValueModifier.Value;
          break;
      }
    });
  }

  public override void OnInit()
  {
    this.LoadTableData();
    base.OnInit();
  }

  public override void OnCreate()
  {
    if (this.excelID == 0 || (UnityEngine.Object) this.newDataGroup != (UnityEngine.Object) null)
      return;
    this.InitEditorData();
    base.OnCreate();
  }

  protected bool HasAmmo()
  {
    float creatorAttrValue = this.GetCreatorAttrValue(AttributeType.CurAmmo);
    return (double) this.GetCreatorAttrValue(AttributeType.MaxAmmo) <= 0.0 || (double) creatorAttrValue >= 1.0;
  }

  protected bool NoAmmo()
  {
    float creatorAttrValue = this.GetCreatorAttrValue(AttributeType.CurAmmo);
    return (double) this.GetCreatorAttrValue(AttributeType.MaxAmmo) <= 0.0 || (double) creatorAttrValue <= 0.0;
  }

  protected bool FullAmmo()
  {
    int creatorAttrValue1 = (int) this.GetCreatorAttrValue(AttributeType.CurAmmo);
    int creatorAttrValue2 = (int) this.GetCreatorAttrValue(AttributeType.MaxAmmo);
    return (creatorAttrValue2 <= 0 || creatorAttrValue1 == creatorAttrValue2) && this.skillSht.SkillAnimationType == SkillAnimationType.Particular;
  }

  protected bool CheckState()
  {
    return !this.OriginalCreator.HasState(StateFlag.BlockSkill) && !this.OriginalCreator.HasState(StateFlag.BlockInputSkill) && !this.OriginalCreator.HasState(StateFlag.InterruptSkills);
  }

  public virtual bool CheckCD() => this.HasStatus(SkillStatus.InCooling);

  protected bool CheckCharacterValid(int characterID)
  {
    return Singleton<TeamManager>.instance.CheckCharacter(characterID);
  }

  protected virtual bool CheckCostAttr(bool showTips = true)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      BeUnit originalCreator = this.OriginalCreator;
      if ((originalCreator != null ? (originalCreator.IsNetworkedPlayer() ? 1 : 0) : 0) != 0)
        showTips = false;
    }
    AttributeType costAttr = SkillTools.GetCostAttr(this.CostType);
    if (costAttr == AttributeType.Null)
      return true;
    float creatorAttrValue = this.GetCreatorAttrValue(costAttr);
    float skillAttrValue = this.GetSkillAttrValue(SkillAttr.AttrType.CostValue);
    bool flag = (double) creatorAttrValue >= (double) skillAttrValue;
    string message = "";
    switch (this.CostType)
    {
      case SkillCost.Hp:
        flag = (double) creatorAttrValue > (double) skillAttrValue;
        message = "血量不足";
        break;
      case SkillCost.Energy:
        message = "能量不足";
        break;
    }
    if (message != "" & showTips && !flag && (this.mPlayerInput.GetButtonDown(this.inputName) || this.mPlayerInput.GetPerLongPress(this.inputName, 3f)))
    {
      LuaCSharpBridgeUtil.ShowTips(message, LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
      Singleton<AudioManager>.instance.PlayVoice(61255010);
    }
    return flag;
  }

  protected virtual void HasVisualGetSkillControlDef()
  {
    if (!this.HasVisual || this.OriginalCreator == null || (UnityEngine.Object) this.OriginalCreator.beObject == (UnityEngine.Object) null)
      return;
    this.skillControlDef = this.GetSkillControlDef(this.ExcelID, this.skillGroupIndex, out this.totalFrames, out this.logicEndFrame, out this.restartFrame, out this.skillMotionDefArray);
  }

  public bool RootMotionCanStart(int frame)
  {
    return !this.isDestroyed && this.skillMotionDefArray != null && this.skillMotionDefArray.RootMotionCanStart(frame);
  }

  public bool IsStartFrame(int frame)
  {
    return !this.isDestroyed && this.skillMotionDefArray != null && this.skillMotionDefArray.IsStartFrame(frame);
  }

  public void GetFrame(int frame, out int startFrame, out int duration)
  {
    startFrame = 0;
    duration = 0;
    if (this.isDestroyed || this.skillMotionDefArray == null)
      return;
    this.skillMotionDefArray.GetFrame(frame, out startFrame, out duration);
  }

  public bool IsEndFrame(int frame)
  {
    return !this.isDestroyed && this.skillMotionDefArray != null && this.skillMotionDefArray.IsEndFrame(frame);
  }

  public bool CalDynamicWorldPos(
    int excelID,
    int uid,
    int frame,
    Vector3 rootPos,
    ref Dictionary<int, Vector3> frameData)
  {
    return !this.isDestroyed && this.skillMotionDefArray != null && this.skillMotionDefArray.CalDynamicWorldPos(excelID, uid, frame, rootPos, ref frameData);
  }

  public bool CalStaticWorldPos(
    int frame,
    Vector3 rootPos,
    Matrix4x4 worldMatrix,
    ref Dictionary<int, Vector3> frameData)
  {
    return !this.isDestroyed && this.skillMotionDefArray != null && this.skillMotionDefArray.CalStaticWorldPos(frame, rootPos, worldMatrix, ref frameData);
  }

  protected void AddStatus(SkillStatus status) => this._status |= status;

  protected void RemoveStatus(SkillStatus status) => this._status &= ~status;

  public bool HasStatus(SkillStatus status) => (this._status & status) != 0;

  public virtual void WillTryStopAbility()
  {
  }

  protected void CostEnergy()
  {
    this.OriginalCreator.AddSkillAttrValue(this.excelID, SkillAttr.AttrType.CurEnergy, -this.OriginalCreator.GetSkillAttr(this.excelID, SkillAttr.AttrType.TriggerEnergy));
  }

  protected bool CheckEnergy()
  {
    return (double) this.OriginalCreator.GetSkillAttr(this.excelID, SkillAttr.AttrType.CurEnergy) >= (double) this.OriginalCreator.GetSkillAttr(this.excelID, SkillAttr.AttrType.TriggerEnergy);
  }

  public bool ShouldBlockAbilityStart(SkillAbility startingAbility)
  {
    SkillControlComponent[] controlComponentArray;
    if (this.isDestroyed || this.skillControlDef == null || !this.skillControlDef.SkillCompsUpdate.TryGetValue(this.curFrame, out controlComponentArray))
      return false;
    bool flag = false;
    foreach (SkillControlComponent controlComponent in controlComponentArray)
    {
      if (controlComponent != null && controlComponent.ShouldBlockAbilityStart(startingAbility))
        flag = true;
    }
    return flag;
  }

  public bool ShouldBeInterruptedByActiveAbility(SkillAbility activeAbility)
  {
    SkillControlComponent[] controlComponentArray;
    if (this.isDestroyed || this.skillControlDef == null || !this.skillControlDef.SkillCompsUpdate.TryGetValue(this.curFrame, out controlComponentArray))
      return false;
    bool flag = false;
    foreach (SkillControlComponent controlComponent in controlComponentArray)
    {
      if (controlComponent != null && controlComponent.ShouldBeInterruptedByActiveAbility(activeAbility))
        flag = true;
    }
    return flag;
  }

  public bool ShouldStopActiveAbility(SkillAbility activeAbility)
  {
    SkillControlComponent[] controlComponentArray;
    if (this.isDestroyed || this.skillControlDef == null || !this.skillControlDef.SkillCompsUpdate.TryGetValue(this.curFrame, out controlComponentArray))
      return false;
    bool flag = false;
    foreach (SkillControlComponent controlComponent in controlComponentArray)
    {
      if (controlComponent != null && controlComponent.ShouldStopActiveAbility(activeAbility))
        flag = true;
    }
    return flag;
  }

  public void SaveTpsData() => this.EventTriggerBase?.RefreshCache();

  public void ForcePress()
  {
    if (!((UnityEngine.Object) this.SkillButtonUI != (UnityEngine.Object) null))
      return;
    this.SkillButtonUI.ForcePress();
  }

  public BeUnitSnapShot SnapShot { get; set; }

  public BeUnit GetOwner => this.OriginalCreator;

  public int GetExcelID => this.excelID;

  [Flags]
  public enum IndicatorType
  {
    None = 0,
    Dome = 1,
    Curve = 2,
    Parabola = 4,
  }
}
