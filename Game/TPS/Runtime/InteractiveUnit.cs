// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractiveUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InteractiveUnit : BeAIUnit, ISpawnableTarget, IAttachPointGroup, IUnitEnterOrExitRoom
{
  public bool isNetworkedInteractiveUnit;
  private GameEventInteractiveAttachPointGroup gameEventInteractiveAttachPointGroup;

  public InteractiveObject beObject
  {
    get => (InteractiveObject) base.beObject;
    set => base.beObject = (BeAIObject) value;
  }

  public override ThreatType threatType
  {
    get
    {
      InteractionLevelSht interactionLevelSht = this.InteractionLevelSht;
      return interactionLevelSht == null ? ThreatType.CharacterBuild1 : interactionLevelSht.ThreatType;
    }
  }

  public ICounter SpawnerObjCounter { get; set; }

  public int LevelID { get; set; }

  public RoomBase RoomBase { get; set; }

  public object Userdata { get; set; }

  public int Id4BindNetworkedUnit { get; set; }

  public SharedParams[] LinkEntityDestParamsArray { get; set; }

  public InteractionSht InteractionSht { get; private set; }

  public InteractionLevelSht InteractionLevelSht { get; private set; }

  public override bool isFly => this.InteractionLevelSht.IsFlightEnabled;

  public override float LocalTimeScale { get; set; } = 1f;

  public override void OnInit()
  {
    this.InteractionSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionSht>(this.ExcelID);
    this.InteractionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(this.LevelID);
    this.CanBeHurt = this.InteractionLevelSht.MaxHp > 0;
    this.m_BeUnitCamp = (BeUnitCamp) Enum.Parse(typeof (BeUnitCamp), this.InteractionLevelSht.Camp);
    base.OnInit();
  }

  public override void InitAttr() => this.InitAttr<InteractiveUnitAttr>();

  protected override void InitStateMachine()
  {
    this.StateMachine = (StateMachineBase) new AlliedStateMachine((BeUnit) this);
    this.SpawnerTime = this.InteractionSht.AnimatorInitialTime / 1000f;
    this.StateMachine?.InitSpawnerTime(this.SpawnerTime);
    this.StateMachine?.Init();
  }

  protected override void Dying()
  {
    InteractionAsset objectConfig = (bool) (UnityEngine.Object) this.beObject ? this.beObject.ObjectConfig : (InteractionAsset) null;
    if ((bool) (UnityEngine.Object) objectConfig)
    {
      this.PlayDeadEffect(objectConfig);
      EffectTools.ChangeMaterial((BeObject) this.beObject, objectConfig.deadMaterialValueType);
    }
    QuestEvent.DestroyInteraction(this.LevelID);
    RoomManagerDemo.SendActionSubMsg<CS_QuestMonitorEvent>(new CS_QuestMonitorEvent()
    {
      MonitorNameEnum = 171,
      Val1 = this.LevelID
    });
    base.Dying();
  }

  private void PlayDeadEffect(InteractionAsset interactionAsset)
  {
    int boomEffectId = (bool) (UnityEngine.Object) interactionAsset ? interactionAsset.boomEffectID : 0;
    if (boomEffectId <= 0)
      return;
    TPSData.PointType pointType = (bool) (UnityEngine.Object) interactionAsset ? interactionAsset.boomEffectPointType : TPSData.PointType.chest;
    Vector3 vector3 = interactionAsset.effectScale;
    if (interactionAsset.scaleFollowObj)
    {
      Vector3 localScale = this.beObject.CachedTransform.localScale;
      vector3 = new Vector3(vector3.x * localScale.x, vector3.y * localScale.y, vector3.z * localScale.z);
    }
    float num = boomEffectId == 61233333 ? 1.67f : 2f;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = boomEffectId,
      Position = this.beObject.GetPointPos(pointType),
      Rotation = this.beObject.transform.rotation,
      Scale = vector3,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = interactionAsset.offsetPos,
      DurationTime = num,
      OriginalCreator = (BeUnit) this
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public override void OnDestroy()
  {
    if (this.isDestroyed)
      return;
    if (Singleton<RoomManagerDemo>.instance.IsInTown)
      Singleton<RoomManagerDemo>.instance.TownInteractDelete((BeUnit) this);
    this.StopAudio();
    this.SpawnerObjCounter?.DelSpawnerUnit((BaseUnit) this);
    base.OnDestroy();
    this.InteractionSht = (InteractionSht) null;
    this.LinkEntityDestParamsArray = (SharedParams[]) null;
    this.InteractionLevelSht = (InteractionLevelSht) null;
    this.gameEventInteractiveAttachPointGroup = (GameEventInteractiveAttachPointGroup) null;
    this.Userdata = (object) null;
    this.RoomBase = (RoomBase) null;
    this.SpawnerObjCounter = (ICounter) null;
  }

  protected override void StopAudio()
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    GameObject pointGameObject = this.beObject.GetPointGameObject(TPSData.PointType.chest);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250236, this.excelID, this.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250236, this.excelID, pointGameObject);
  }

  protected override void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = this.FixedDamage(damageProcessInfo);
  }

  protected override void TakeDamageAfterEvent(DamageProcessInfo damageProcessInfo)
  {
    base.TakeDamageAfterEvent(damageProcessInfo);
    this.TakeDamagePerformanceNextFrame(damageProcessInfo);
    if (this.beObject.GetLinkEntity() == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) this.beObject.GetLinkEntity(), "OnHitAfter", damageProcessInfo);
  }

  public override void BeHit(DamageProcessInfo damageProcessInfo)
  {
    base.BeHit(damageProcessInfo);
    this.PlayAudio(damageProcessInfo);
  }

  protected override void HitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
    base.HitAttachPoint(damageProcessInfo);
    if (!((UnityEngine.Object) damageProcessInfo.hurtBox != (UnityEngine.Object) null))
      return;
    damageProcessInfo.hurtBox.DamageProcess(damageProcessInfo);
  }

  public override void PerformanceHitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
    base.PerformanceHitAttachPoint(damageProcessInfo);
    if (!((UnityEngine.Object) damageProcessInfo.hurtBox != (UnityEngine.Object) null))
      return;
    damageProcessInfo.hurtBox.DamagePerformanceProcess(damageProcessInfo);
  }

  private void PlayAudio(DamageProcessInfo damageProcessInfo)
  {
    if (!(damageProcessInfo.originalSkillOrBuff is SkillUnitBase) || !damageProcessInfo.hitWeakness || damageProcessInfo.HasFlag(DamageFlag.DontPlayWeaknessEffects))
      return;
    if (!Singleton<AudioManager>.instance.disEnableWeakVoice)
      Singleton<AudioManager>.instance.PlayBeUnitVoice(61250110, this.excelID, this.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayHitWeaknessVoice(61250251, gameObject: this.beObject.gameObject);
  }

  public override void Update(float timer)
  {
    base.Update(timer);
    this.UpdateMaterialRestore(timer);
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
        objectState = StateFlag.StopAITree | StateFlag.FalterFall;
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

  protected override void InitCamp() => this.Camp = this.InteractionSht.CampType;

  protected override void InitSkill()
  {
    base.InitSkill();
    LinqExtensions.AddRange<int>(this.AllSkill, (IEnumerable<int>) this.InteractionSht.Skills);
    foreach (int skill in this.InteractionSht.Skills)
    {
      if (skill != 0)
      {
        Singleton<SkillManager>.GetInstance().Create<NormalSkill>(skill, (BeUnit) this);
        this.AllSkill.Add(skill);
      }
    }
  }

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
      case AttributeType.MaxShd:
      case AttributeType.CurShd:
        QuestEvent.DispatchInteractHpChange(this.LevelID, (int) this.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false), (int) this.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false), (int) this.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false), (int) this.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false));
        break;
      case AttributeType.TimeStretch:
        this.LocalTimeScale = finalValue;
        if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null)
        {
          this.beObject.AI.localTimeScale = finalValue * GameGlobalManager.GlobalTimeScale;
          break;
        }
        break;
    }
    base.OnAttrValueChange(attr, finalValue, changedValue);
  }

  public override float GetSkillRange(int skillIndex) => 0.0f;

  public override float GetDestroyTimer()
  {
    if (!(bool) (UnityEngine.Object) this.beObject || !(bool) (UnityEngine.Object) this.beObject.ObjectConfig)
      return base.GetDestroyTimer();
    return this.beObject.ObjectConfig.bDestoryImmediate ? 0.0f : this.beObject.ObjectConfig.destortTimer / 1000f;
  }

  public override float GetSkillCoolDown(int skillIndex)
  {
    FormulaCalculate.attackSpd.ExAtkSpd = (double) this.GetAttrValue(AttributeType.EnmAttackSpd, AttributeStateType.Final, false);
    FormulaCalculate.attackSpd.BuffAtkSpdFix = (double) this.GetAttrValue(AttributeType.AtkSpdFix, AttributeStateType.Final, false);
    return (float) FormulaCalculate.attackSpd.GetValue();
  }

  public override float GetSkillCoolDownByID(int skillID)
  {
    int[] skills = this.InteractionSht.Skills;
    int index1 = 0;
    for (int index2 = 0; index2 < skills.Length; ++index2)
    {
      if (skills[index2] == skillID)
      {
        index1 = index2;
        break;
      }
    }
    float[] skillCd = this.InteractionSht.SkillCD;
    if (skillCd == null)
      return 0.0f;
    if (index1 < skillCd.Length && index1 >= 0)
      return skillCd[index1];
    LogManager.LogError($"@策划 [InteractiveSht] 伴随物{this.ExcelID} SkillCD 配置错误, ,配置的序号: {index1} 技能数组长度：{skillCd.Length}");
    return 0.0f;
  }

  public override int[] GetSKills() => this.InteractionSht.Skills;

  public override SkillUnitBase GetSkillUnit(int index)
  {
    if (this.IsDead || this.isDestroyed)
      return (SkillUnitBase) null;
    int[] skills = this.GetSKills();
    if (index >= skills.Length || index < 0)
    {
      LogManager.LogError($"@策划 [InteractionSht] 交互物技能序号配置错误, 交互物ID: {this.ExcelID}, Skill数量: {skills.Length}, 配置的序号: {index}");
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

  public bool BSupportMultPoint() => this.gameEventInteractiveAttachPointGroup != null;

  public Vector3? GetTargetAimPos()
  {
    return this.gameEventInteractiveAttachPointGroup?.GetTargetPoint()?.GetPosition();
  }

  public void SetTargetPoint(BeAttachPointUnit attachPointUnit)
  {
    this.gameEventInteractiveAttachPointGroup?.SetTargetPoint(attachPointUnit);
  }

  public BeAttachPointUnit[] GetAttachPoints()
  {
    return this.gameEventInteractiveAttachPointGroup?.GetHurtBoxes();
  }

  public BeAttachPointUnit GetAttachPoint(TPSData.PointType pointType)
  {
    return this.gameEventInteractiveAttachPointGroup?.GetHurtBox(pointType);
  }

  protected override void AddGameEventIfNeed()
  {
    if (GameTagManager.GetUnitTag((BeUnit) this, "Tag_RemoveAITree") == null && this.InteractionLevelSht.BehaviorID != 0)
    {
      this.aiData = new GameEventEnemyAITree();
      GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) this.aiData);
    }
    if (this.InteractionSht.HpUI)
      GameEventManager.AddGameEvent<GameEventInteractionHpSliderHUD>((BaseUnit) this);
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InSimplerBattle)
      this.AddFightEvent();
    this.AddGameEventMoveOrTeleport();
    if (this.InteractionSht.HasQuestBubble && !(GameEntry.Procedure.CurrentProcedure is ProcedureBattleTest))
      GameEventManager.AddGameEvent<GameEventInteractBubble>((BaseUnit) this);
    if (this.InteractionLevelSht.LinkGuildRoom != 0)
      GameEventManager.AddGameEvent<GameEventInteractGuildRepair>((BaseUnit) this);
    if (this.InteractionSht.InteractorType == InteractorType.InfoDisplay)
      GameEventManager.AddGameEvent<GameEventInteractionInfoUI>((BaseUnit) this);
    if (LevelManager.InCity)
      return;
    Singleton<ShieldManager>.instance.InitSelfShield((BeUnit) this);
  }

  private void AddFightEvent()
  {
    if (!this.InteractionSht.AttachPoints.IntArrayIsEmpty())
      GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) (this.gameEventInteractiveAttachPointGroup = new GameEventInteractiveAttachPointGroup()));
    GameEventManager.AddGameEvent<GameEventOnBeAimLock>((BaseUnit) this);
    if (this.InteractionLevelSht.IsLoot)
      GameEventManager.AddGameEvent<GameEventInteractionDropAward>((BaseUnit) this);
    if (!this.InteractionLevelSht.HasLevelFixHp && !this.InteractionLevelSht.HasLevelFixAttack || !(Singleton<MapManager>.instance.activeRoom is EndlessRoom))
      return;
    GameEventManager.AddGameEvent<GameEventInteractiveEndlessWaveListener>((BaseUnit) this);
  }

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    if (this.RoomBase != null)
      visible = visible && this.RoomBase == room;
    this.beObject.Visible = visible;
    if (this.InteractionLevelSht.IsRequiredBehaviour != 1)
      this.beObject.ChangeAIState(false);
    else
      this.beObject.ChangeAIState(visible);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnUnitBornAfter");
  }

  public override bool CanBeAutoFire()
  {
    int num1 = base.CanBeAutoFire() ? 1 : 0;
    bool interactionAutoFire = Singleton<GameSettingManager>.GetInstance().GetControlSetting().InteractionAutoFire;
    bool isAutoAttackable = this.InteractionLevelSht.IsAutoAttackable;
    int num2 = interactionAutoFire ? 1 : 0;
    return (num1 & num2 & (isAutoAttackable ? 1 : 0)) != 0;
  }

  public override int GetBehaviourID() => this.InteractionLevelSht.BehaviorID;

  public override int GetBehaviourConfigID() => this.InteractionLevelSht.BHConfigID;

  public override float GetThreatSwitch() => (float) this.InteractionSht.ThreatSwitch;

  public void BeatBack(Vector3 force)
  {
    if (!((UnityEngine.Object) this.beObject.Rigidbody != (UnityEngine.Object) null))
      return;
    this.beObject.Rigidbody.MovePosition(force);
  }
}
