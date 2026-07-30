// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AlliedUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Pathfinding;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AlliedUnit : BeAIUnit, ILinkUnitOwner
{
  private bool m_IsShowCalled;

  public AlliedObject beObject
  {
    get => (AlliedObject) base.beObject;
    set => base.beObject = (BeAIObject) value;
  }

  public override ThreatType threatType
  {
    get
    {
      AlliedLevelSht alliedLevelSht = this.AlliedLevelSht;
      return alliedLevelSht == null ? ThreatType.Allied1 : alliedLevelSht.ThreatType;
    }
  }

  public bool Visible { get; set; } = true;

  public AlliedSht AlliedSht { get; private set; }

  public AlliedLevelSht AlliedLevelSht { get; set; }

  public int AlliedLevelID { get; set; }

  public int AlliedLevel { get; set; }

  public override bool isFly => this.AlliedLevelSht.Fly > 0;

  public override float HeightOffset
  {
    get
    {
      AlliedLevelSht alliedLevelSht = this.AlliedLevelSht;
      return alliedLevelSht == null ? 0.0f : alliedLevelSht.GroundHeight;
    }
  }

  public override float SpawnerTime { get; set; } = 2f;

  public CampType AlliedType { get; protected set; }

  public bool fromSvr { get; set; }

  public override bool GetIgnoreAnimatorTimeScale() => this.HasTag(BuffTag.ignoreAnimatorTimeScale);

  public override void OnInit()
  {
    this.m_BeUnitCamp = BeUnitCamp.Character1;
    this.AlliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(this.ExcelID);
    this.AlliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(this.AlliedLevelID);
    if (this.isFly)
      this.AddFlag(AIFlag.CanFly);
    this.AlliedType = this.AlliedSht.AlliedType;
    base.OnInit();
  }

  public override void OnCreate()
  {
    base.OnCreate();
    this.ExecuteCreateEvent();
  }

  private void ExecuteCreateEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AlliedUnit>("OnAlliedUnitCreate", this);
    QuestEvent.AlliedCreateFinish(this.ExcelID, (int) this.AlliedSht.CampType);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnUnitBornAfter");
  }

  protected override void AddGameEventIfNeed()
  {
    this.AddSkillBuff(this.AlliedLevelSht.SkillPs);
    this.AddGameEventMoveOrTeleport();
    GameEventManager.AddGameEvent<GameEventDroneUpgrade>((BaseUnit) this);
    GameEventManager.AddGameEvent<GameEventAlliedRecord>((BaseUnit) this);
    if (this.AlliedLevelSht.HpUI)
      GameEventManager.AddGameEvent<GameEventAlliedUnitHpSliderHUD>((BaseUnit) this);
    if (!this.AlliedSht.AttachPoints.IntArrayIsEmpty())
      GameEventManager.AddGameEvent<GameEventAlliedAttachPointGroup>((BaseUnit) this);
    if (this.AlliedSht.AlliedType == CampType.CharBuilding && this.OriginalCreator != null)
      GameEventManager.AddGameEvent<GameEventRelateAttr>((BaseUnit) this);
    if (this.AlliedLevelSht != null && (double) this.AlliedLevelSht.BattleSupDuration > 0.0 && !this.fromSvr)
      GameEventManager.AddGameEvent<GameEventSupportDuration>((BaseUnit) this);
    if (LevelManager.InCity)
      return;
    Singleton<ShieldManager>.instance.InitSelfShield((BeUnit) this);
    GameEventManager.AddGameEvent<GameEventRecoverEnergy>((BaseUnit) this);
  }

  public void AddGameEventAITree()
  {
    if (GameTagManager.GetUnitTag((BeUnit) this, "Tag_RemoveAITree") != null || this.AlliedLevelSht == null || this.AlliedLevelSht.BehaviorID <= 0 || this.aiData != null)
      return;
    this.aiData = new GameEventEnemyAITree();
    GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) this.aiData);
  }

  public void SetBeUnitRoomState(bool visible)
  {
    if (this.IsDead)
      return;
    this.beObject.Visible = visible;
  }

  public override void OnShowCallBack(BeObject bindBeObject)
  {
    base.OnShowCallBack(bindBeObject);
    this.m_IsShowCalled = true;
    this.CheckAndAddGameEventAITree();
  }

  public override void AfterLoadClip()
  {
    base.AfterLoadClip();
    if (!(bool) (Object) this.beObject)
      return;
    this.CheckAndAddGameEventAITree();
  }

  private void CheckAndAddGameEventAITree()
  {
    if (!this.m_IsShowCalled || !((Object) this.beObject != (Object) null) || !this.beObject.IsClipLoaded)
      return;
    this.AddGameEventAITree();
  }

  protected override void InitStateMachine()
  {
    this.StateMachine = (StateMachineBase) new AlliedStateMachine((BeUnit) this);
    this.StateMachine?.InitSpawnerTime(this.SpawnerTime);
    this.StateMachine?.Init();
  }

  protected override void Dying()
  {
    AlliedAsset objectAsset = (bool) (Object) this.beObject ? this.beObject.objectAsset as AlliedAsset : (AlliedAsset) null;
    if ((bool) (Object) objectAsset)
    {
      switch (objectAsset.deadAnimationType)
      {
        case EnemyAsset.DeadAnimationType.Boom:
          this.CreatDeadEffect(objectAsset);
          break;
        case EnemyAsset.DeadAnimationType.Fall:
          this.OnDeadFallAnimation(objectAsset.fallTime / 1000f);
          break;
      }
      if (objectAsset.deadMaterialValueType != null)
        EffectTools.ChangeMaterial((BeObject) this.beObject, objectAsset.deadMaterialValueType);
    }
    base.Dying();
  }

  private void CreatDeadEffect(AlliedAsset alliedAsset)
  {
    if ((Object) alliedAsset == (Object) null || alliedAsset.boomEffectID <= 0)
      return;
    int boomEffectId = alliedAsset.boomEffectID;
    TPSData.PointType boomEffectPointType = alliedAsset.boomEffectPointType;
    float num1 = (double) alliedAsset.boomLiftTime > 0.0 ? alliedAsset.boomLiftTime : 2000f;
    float num2 = (double) alliedAsset.boomEffectScale > 0.0 ? alliedAsset.boomEffectScale : 1f;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = boomEffectId,
      Position = this.beObject.GetPointPos(boomEffectPointType),
      Rotation = this.beObject.transform.rotation,
      Scale = new Vector3(num2, num2, num2),
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = num1 / 1000f,
      OriginalCreator = (BeUnit) this
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public override void OnDestroy()
  {
    this.StopAudio();
    this.AlliedSht = (AlliedSht) null;
    this.AlliedLevelSht = (AlliedLevelSht) null;
    this.fromSvr = false;
    base.OnDestroy();
  }

  protected override void StopAudio()
  {
    if (!((Object) this.beObject != (Object) null))
      return;
    GameObject pointGameObject = this.beObject.GetPointGameObject(TPSData.PointType.chest);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250449, this.excelID, this.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250449, this.excelID, pointGameObject);
  }

  public override void InitAttr() => this.InitAttr<AlliedAttr>();

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    if (attr == 30 && this.AlliedSht.AlliedType == CampType.AfkTower)
      this.SetAttrValue(AttributeType.CDReduce, (double) finalValue == 0.0 ? 1000f : (1f - finalValue) / finalValue);
    base.OnAttrValueChange(attr, finalValue, changedValue);
  }

  protected override StateFlag SetBuffStateToObjectState(StateType type)
  {
    StateFlag objectState = StateFlag.NUll;
    switch (type)
    {
      case StateType.Stun:
        objectState = StateFlag.BlockSkill | StateFlag.StopAITree | StateFlag.InterruptSkills | StateFlag.Stun;
        break;
      case StateType.Root:
        objectState = StateFlag.StopAITree | StateFlag.InterruptSkills | StateFlag.FalterFall;
        break;
      case StateType.Silence:
        objectState = StateFlag.BlockSkill | StateFlag.InterruptSkills;
        break;
      case StateType.Invincible:
        objectState = StateFlag.Invincible;
        break;
      case StateType.Invisible:
        objectState = StateFlag.BInvisible;
        break;
      case StateType.UnArm:
        objectState = StateFlag.UnArm;
        break;
      case StateType.Ghost:
        objectState = StateFlag.Ghost;
        break;
    }
    return objectState;
  }

  protected override void InitCamp()
  {
    base.InitCamp();
    this.Camp = this.AlliedSht.CampType;
  }

  protected override void InitSkill()
  {
    base.InitSkill();
    LinqExtensions.AddRange<int>(this.AllSkill, (IEnumerable<int>) this.AlliedSht.Skills);
    foreach (int skill in this.AlliedSht.Skills)
    {
      if (skill != 0)
        Singleton<SkillManager>.GetInstance().Create<NormalSkill>(skill, (BeUnit) this);
    }
  }

  public override float GetSkillRange(int skillIndex) => 100f;

  public override float GetSkillCoolDown(int skillIndex)
  {
    FormulaCalculate.attackSpd.ExAtkSpd = (double) this.GetAttrValue(AttributeType.EnmAttackSpd, AttributeStateType.Final, false);
    FormulaCalculate.attackSpd.BuffAtkSpdFix = (double) this.GetAttrValue(AttributeType.AtkSpdFix, AttributeStateType.Final, false);
    return (float) FormulaCalculate.attackSpd.GetValue();
  }

  public override float GetSkillCoolDownByID(int skillID)
  {
    int[] skills = this.AlliedSht.Skills;
    int index1 = 0;
    for (int index2 = 0; index2 < skills.Length; ++index2)
    {
      if (skills[index2] == skillID)
      {
        index1 = index2;
        break;
      }
    }
    float[] skillCd = this.AlliedSht.SkillCD;
    if (skillCd == null)
      return 0.0f;
    if (index1 < skillCd.Length && index1 >= 0)
      return skillCd[index1];
    LogManager.LogError($"@策划 [AlliedSht] 伴随物{this.ExcelID} SkillCD 配置错误, ,配置的序号: {index1} 技能数组长度：{skillCd.Length}");
    return 0.0f;
  }

  public override int[] GetSKills() => this.AlliedSht?.Skills;

  public override SkillUnitBase GetSkillUnit(int index)
  {
    if (this.IsDead || this.isDestroyed)
      return (SkillUnitBase) null;
    int[] skills = this.GetSKills();
    if (skills == null || index >= skills.Length || index < 0)
    {
      LogManager.LogError($"@策划 [AlliedSht] {this.GetBehaviourID()}友军技能序号配置错误, 友军ID: {this.ExcelID}, Skill数量: {skills.Length}, 配置的序号: {index}");
      return (SkillUnitBase) null;
    }
    SkillUnitBase outSkillUnit;
    Singleton<SkillManager>.GetInstance().TryGetSkill(skills[index], (BeUnit) this, out outSkillUnit);
    return outSkillUnit;
  }

  public virtual bool IsSkillInCd(int index)
  {
    int[] skills = this.GetSKills();
    if (index <= skills.Length)
      return (double) this.SkillAttr.GetValue(skills[index], SkillAttr.AttrType.CurCd) > 0.0;
    LogManager.LogError("[EnemySkillInCD] index > Skills.Length！");
    return false;
  }

  public override float GetRunSpd(int skillIndex)
  {
    return this.GetAttrValue(AttributeType.EnmRunSpd, AttributeStateType.Final, false);
  }

  public override float GetDestroyTimer()
  {
    return (bool) (Object) this.beObject && this.beObject.objectAsset is AlliedAsset objectAsset && !objectAsset.bDestoryImmediate ? objectAsset.destortTimer / 1000f : base.GetDestroyTimer();
  }

  protected override LuaBattleTargetEnum GetLuaEnumByType() => LuaBattleTargetEnum.Drone;

  protected override void HitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
    base.HitAttachPoint(damageProcessInfo);
    if (!((Object) damageProcessInfo.hurtBox != (Object) null))
      return;
    damageProcessInfo.hurtBox.DamageProcess(damageProcessInfo);
  }

  public override void PerformanceHitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
    base.PerformanceHitAttachPoint(damageProcessInfo);
    if (!((Object) damageProcessInfo.hurtBox != (Object) null))
      return;
    damageProcessInfo.hurtBox.DamagePerformanceProcess(damageProcessInfo);
  }

  public bool CanLink() => this.aiData?.aiConfig?.canLink ?? true;

  public float GetJumpHeight() => this.aiData?.aiConfig?.jumpHeight ?? default;

  public void PassLinkNode(bool canTraverse, Vector3 linkStartPos, Vector3 linkEndPos)
  {
    this.beObject.LinkNodeTraverse(canTraverse, linkStartPos, linkEndPos);
  }

  public bool BInvalid => this.Invalid();

  public override int GetBehaviourID() => this.AlliedLevelSht.BehaviorID;

  public override float GetThreatSwitch() => (float) this.AlliedSht.ThreatSwitch;
}
