// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Pathfinding;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UniRx.Async;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyUnit : 
  BeAIUnit,
  ISpawnableTarget,
  ILinkUnitOwner,
  IAttachPointGroup,
  IUnitEnterOrExitRoom
{
  private const string EffectMeshShape = "DieShape";
  private int _destroyTimer = -1;
  private Vector3? _DynamicHitPos;
  private GameEventEnemyAttachPointGroup gameEventEnemyAttachPointGroup;
  private int m_EmyLv;
  private Dictionary<System.Type, IEnemyComponent> emyComps;
  public Action MultiplayerAddBuff;
  public int PlayDeadAudioIndex = -1;
  private MaterialType _hpMaterial;
  private MaterialType _shdMaterial;
  private EnemyUnit.DeadType deadType;
  private Dictionary<EnemyUnit.DeadType, EnemyAsset.DeadEffect> _dynamicDeadEffects;
  private int _deadMaterialDelayTime = -1;

  public override float HeightOffset
  {
    get
    {
      EnemyLevelSht enemyLevelSht = this.EnemyLevelSht;
      return enemyLevelSht == null ? 0.0f : enemyLevelSht.GroundHeight;
    }
  }

  private float RoomTimeScale { get; set; } = 1f;

  public override float LocalTimeScale => base.LocalTimeScale * this.RoomTimeScale;

  public bool IsInitialized { get; private set; }

  public EnemyObject beObject
  {
    get => (EnemyObject) base.beObject;
    set => base.beObject = (BeAIObject) value;
  }

  public override ThreatType threatType
  {
    get
    {
      if (this.HasState(StateFlag.ThreatTaunted))
        return ThreatType.Taunted1;
      if (this.HasState(StateFlag.ThreatConfusion))
        return ThreatType.Confusion1;
      EnemyLevelSht enemyLevelSht = this.EnemyLevelSht;
      return enemyLevelSht == null ? ThreatType.Enemy1 : enemyLevelSht.ThreatType;
    }
  }

  public EnemyLevelSht EnemyLevelSht { get; private set; }

  public EnemySht EnemySht { get; private set; }

  public BehaviorConfigSht BehaviorConfigSht { get; private set; }

  public int EmyLv
  {
    get => this.m_EmyLv;
    set
    {
      this.m_EmyLv = math.clamp(value, 0, 999);
      this.Attr?.SetValue(25, (float) this.m_EmyLv);
    }
  }

  public int EnemyLevelID { get; set; }

  public int BehaviorConfigID { get; set; }

  public override bool isFly => this.EnemyLevelSht.Fly == 1;

  public bool isEnterRoom { private set; get; }

  public int DestroyTimer
  {
    get
    {
      if (this._destroyTimer == -1)
      {
        if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.objectAsset == (UnityEngine.Object) null)
          return 0;
        EnemyAsset.DeadEffect normalDeadEffect = ((EnemyAsset) this.beObject.objectAsset).normalDeadEffect;
        this._destroyTimer = normalDeadEffect != null ? normalDeadEffect.destortTimer : 0;
      }
      return this._destroyTimer;
    }
    set => this._destroyTimer = value;
  }

  public MaterialType HpMaterial
  {
    get => this._hpMaterial;
    set
    {
      if (this._hpMaterial == value)
        return;
      this._hpMaterial = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this, "OnChangeMaterialType", 1);
    }
  }

  public MaterialType ShdMaterial
  {
    get => this._shdMaterial;
    set
    {
      if (this._shdMaterial == value)
        return;
      this._shdMaterial = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this, "OnChangeMaterialType", 2);
    }
  }

  public bool BSupportMultPoint() => this.gameEventEnemyAttachPointGroup != null;

  public Vector3? GetTargetAimPos()
  {
    return this.gameEventEnemyAttachPointGroup?.GetTargetPoint()?.GetPosition();
  }

  public void SetTargetPoint(BeAttachPointUnit attachPointUnit)
  {
    this.gameEventEnemyAttachPointGroup?.SetTargetPoint(attachPointUnit);
  }

  public void SetPlayDeadAudioIndex(int audioIndex) => this.PlayDeadAudioIndex = audioIndex;

  public void AddComp(IEnemyComponent emyComp)
  {
    if (this.emyComps == null)
      this.emyComps = new Dictionary<System.Type, IEnemyComponent>();
    System.Type type = emyComp.GetType();
    if (this.emyComps.TryAdd(type, emyComp))
      return;
    LogManager.LogError($"【{this.beObject.name}】已经存在组件{type}");
  }

  public bool GetComp<T>(out T result) where T : class, IEnemyComponent
  {
    result = default (T);
    IEnemyComponent enemyComponent;
    if (this.emyComps == null || !this.emyComps.TryGetValue(typeof (T), out enemyComponent))
      return false;
    result = enemyComponent as T;
    return (object) result != null;
  }

  public ICounter SpawnerObjCounter { get; set; }

  public RoomBase RoomBase { get; set; }

  public object Userdata { get; set; }

  public bool objectIsNull { get; private set; }

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      this.objectIsNull = visible;
    else if (this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
    {
      if (!visible)
        return;
      this.beObject.Visible = false;
    }
    else
    {
      visible = visible && this.RoomBase == room;
      if (visible == this.isEnterRoom && this.beObject.Visible == visible)
        return;
      this.isEnterRoom = visible;
      if (!this.IsDead && (UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
        this.beObject.Visible = visible;
      this.RoomTimeScale = visible ? 1f : 0.0f;
      if (!Singleton<GameEventManager>.instance._HasGameEvents((BaseUnit) this, "GameEventEnemyAITree") || !((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
        return;
      this.beObject.ChangeAIState(visible);
    }
  }

  public override void BeginRootMotion(SkillRootMotion rootMotion)
  {
    base.BeginRootMotion(rootMotion);
    this.beObject.CapsuleRadius = ((EnemyAsset) this.beObject.objectAsset).BeginRootMotionRadius;
    Vector3 delPos = rootMotion.GetDelPos();
    if (delPos == this.beObject.transform.position || delPos.IsNaN())
      return;
    Vector3 deltaPosition = delPos - this.beObject.transform.position;
    this._hitInfo = new RaycastHit();
    if (!this.CheckStopLayer(deltaPosition, rootMotion.GetMoveStopLayerMask(), ref this._hitInfo))
      return;
    rootMotion.CanMove = false;
    Quaternion rotation;
    this.beObject.transform.GetPositionAndRotation(out Vector3 _, out rotation);
    this.beObject.AI.FinalizeMovement(BeAIUnit.FixPosByAstarPath(delPos), rotation);
  }

  public override void Move(ref SkillRootMotion rootMotion)
  {
    this.beObject.CapsuleRadius = ((EnemyAsset) this.beObject.objectAsset).BeginRootMotionRadius;
    base.Move(ref rootMotion);
  }

  public override void EndRootMotion(SkillRootMotion rootMotion)
  {
    this.beObject.CapsuleRadius = this.beObject.AI.radius;
    base.EndRootMotion(rootMotion);
  }

  public void OnSpawning() => this.SetStateMachine("STATE_SPAWNING");

  public void OnBornAfter()
  {
    this.SetStateMachine("STATE_IDLE");
    this.AddGameEventAITree();
    if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
      this.beObject.ChangeAIState(true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnEnemyBornAfter");
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnUnitBornAfter");
  }

  public override void OnInit()
  {
    this.EnemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelID);
    this.EnemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(this.ExcelID);
    this.BehaviorConfigID = this.EnemyLevelSht.BHConfigID;
    this.BehaviorConfigSht = Singleton<ExcelDataLoader>.GetInstance().Get<BehaviorConfigSht>(this.BehaviorConfigID);
    this.m_BeUnitCamp = (BeUnitCamp) Enum.Parse(typeof (BeUnitCamp), this.EnemyLevelSht.Camp);
    this.HpMaterial = this.EnemyLevelSht.EnmMaterial == MaterialType.Null ? MaterialType.Flesh : this.EnemyLevelSht.EnmMaterial;
    this.ShdMaterial = this.EnemyLevelSht.ShdMaterial == MaterialType.Null ? MaterialType.Flesh : this.EnemyLevelSht.ShdMaterial;
    this.IsInitialized = false;
    base.OnInit();
  }

  protected override void DispatchInitialLuaEvent()
  {
  }

  protected override void AddGameEventIfNeed()
  {
    if (this.EnemyLevelID != EnvironmentManager.EnvironmentLevelID)
      this.OnCreateAsync().Forget();
    this.AddSkillBuffImmediate(this.EnemyLevelSht.SkillPs);
  }

  private void AddSkillBuffImmediate(int[] skillPS)
  {
    if (skillPS == null)
      return;
    foreach (int num in skillPS)
    {
      if (num > 0)
      {
        BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(num, typeof (BuffSht));
        if (buffSht != null && ((IEnumerable<BuffTag>) buffSht.BuffTag).Contains<BuffTag>(BuffTag.Immediate))
          Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this, num, lastUnit: (BaseUnit) this, originalCreator: (BeUnit) this);
      }
    }
  }

  private async UniTaskVoid OnCreateAsync()
  {
    EnemyUnit enemyUnit = this;
    int num1 = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    if (enemyUnit.Invalid())
      return;
    if (enemyUnit.EnemyLevelID != EnvironmentManager.EnvironmentLevelID)
      enemyUnit.AddNotEnvironmentEvent();
    int num2 = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    if (enemyUnit.Invalid())
      return;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      Action multiplayerAddBuff = enemyUnit.MultiplayerAddBuff;
      if (multiplayerAddBuff != null)
        multiplayerAddBuff();
      enemyUnit.MultiplayerAddBuff = (Action) null;
    }
    else
      enemyUnit.AddSkillBuff(enemyUnit.EnemyLevelSht.SkillPs);
    enemyUnit.IsInitialized = true;
  }

  private void AddNotEnvironmentEvent()
  {
    this.AddGameEventWeaknessGroup();
    this.AddGameEventAddFreezeBuff();
    this.AddGameEventRecord();
    this.AddGameEventMoveOrTeleport();
    this.AddGameEventEnemyAward();
    this.AddGameEventDropReward();
    this.AddGameEventEnemyAttacking();
    this.AddGameEventHpSliderHUD();
    this.AddGameEventBuffShd();
  }

  public void AddGameEventAITree()
  {
    if (this.EnemyLevelSht == null || this.aiData != null || this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID || this.EnemyLevelSht.BehaviorID == 0 || GameTagManager.GetUnitTag((BeUnit) this, "Tag_RemoveAITree") != null)
      return;
    this.aiData = new GameEventEnemyAITree();
    GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) this.aiData);
  }

  private void AddGameEventRecord()
  {
    GameEventManager.AddGameEvent<GameEventEnemyRecord>((BaseUnit) this);
  }

  private void AddGameEventHpSliderHUD()
  {
    if (this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
      return;
    if (this.IsCharacterCamp())
      GameEventManager.AddGameEvent<GameEventEnemyCharUnitHpSliderHUD>((BaseUnit) this);
    else if (this.EnemyLevelSht.EnmType == EnmType.Epic)
    {
      GameEventManager.AddGameEvent<GameEventBossHpSliderHUD>((BaseUnit) this);
    }
    else
    {
      GameEventManager.AddGameEvent<GameEventEnemyUnitHpSliderHUD>((BaseUnit) this);
      GameEventManager.AddGameEvent<GameEventEnemyUnitFalterSliderHUD>((BaseUnit) this);
    }
  }

  private void AddGameEventBuffShd()
  {
    if (LevelManager.InCity)
      return;
    Singleton<ShieldManager>.instance.InitSelfShield((BeUnit) this);
  }

  private void AddGameEventAddFreezeBuff()
  {
    GameEventManager.AddGameEvent<GameEventEnemyAddFalterBuff>((BaseUnit) this);
  }

  private void AddGameEventEnemyAward()
  {
    GameEventManager.AddGameEvent<GameEventEnemyDropAward>((BaseUnit) this);
  }

  private void AddGameEventDropReward()
  {
    if (Singleton<LevelManager>.instance.levelSht.LevelType != LevelType.Rogue && Singleton<LevelManager>.instance.levelSht.LevelType != LevelType.TowerDefence)
      return;
    GameEventManager.AddGameEvent<GameEventEnemyDeadReward>((BaseUnit) this);
  }

  private void AddGameEventWeaknessGroup()
  {
    if (this.EnemySht.AttachPoints == null || this.EnemySht.AttachPoints.Length == 0 || this.EnemySht.AttachPoints[0] == 0)
      return;
    GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) (this.gameEventEnemyAttachPointGroup = new GameEventEnemyAttachPointGroup()));
  }

  private void AddGameEventEnemyAttacking()
  {
    GameEventManager.AddGameEvent<GameEventEnemyAttacking>((BaseUnit) this);
  }

  public Vector3? GetDynamicHitPos() => this._DynamicHitPos;

  public void SetDynamicHitPos(Vector3 hitPos) => this._DynamicHitPos = new Vector3?(hitPos);

  public void SetDynamicHitPos(Vector3 firePos, Vector3 hitPos)
  {
    if (firePos == Vector3.zero && hitPos == Vector3.zero)
    {
      this._DynamicHitPos = new Vector3?();
    }
    else
    {
      Vector3 normalized = (firePos - hitPos).normalized;
      this._DynamicHitPos = new Vector3?(hitPos + normalized * this.beObject.HurtBox.GetCapsuleColliderRadius());
    }
  }

  public GameObject GetAimLockGameObject() => this.beObject.GetNormalPointGameObject();

  protected override void InitStateMachine()
  {
    this.StateMachine = (StateMachineBase) new EnemyStateMachine((BeUnit) this);
    this.StateMachine?.Init();
  }

  public override void Update(float timer)
  {
    if (this.isDestroyed || this.IsDead || this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.gameObject == (UnityEngine.Object) null)
      return;
    base.Update(timer);
    this.UpdateMaterialRestore(timer);
  }

  public override void InitAttr()
  {
    this.InitAttr<EnemyAttr>();
    IBeUnitAttr attr = this.Attr;
    this.LocalTimeScale = attr != null ? attr.GetValue(148) : 1f;
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    this.beObject.UpdateTimeScale(base.LocalTimeScale * (this.IgnoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale));
  }

  public override void OnDestroy()
  {
    this.DestroyVFX();
    this.StopAudio();
    this.EnemySht = (EnemySht) null;
    base.OnDestroy();
    if (this._dynamicDeadEffects != null)
    {
      this._dynamicDeadEffects.Clear();
      this._dynamicDeadEffects = (Dictionary<EnemyUnit.DeadType, EnemyAsset.DeadEffect>) null;
    }
    Dictionary<System.Type, IEnemyComponent> emyComps = this.emyComps;
    if (emyComps != null)
      LinqExtensions.ForEach<KeyValuePair<System.Type, IEnemyComponent>>((IEnumerable<KeyValuePair<System.Type, IEnemyComponent>>) emyComps, (Action<KeyValuePair<System.Type, IEnemyComponent>>) (x => x.Value?.Dispose()));
    this.emyComps?.Clear();
  }

  protected override void StopAudio()
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    GameObject pointGameObject = this.beObject.GetPointGameObject(TPSData.PointType.chest);
    if ((UnityEngine.Object) pointGameObject == (UnityEngine.Object) this.beObject.gameObject)
      Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250233, this.excelID, pointGameObject);
    else
      Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250233, this.excelID, this.beObject.gameObject);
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
        objectState = StateFlag.StopAITree | StateFlag.BlockSeek | StateFlag.FalterFall;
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
      case StateType.Falter:
        objectState = StateFlag.StopAITree | StateFlag.InterruptSkills | StateFlag.Falter;
        break;
      case StateType.LockedUp:
        objectState = StateFlag.BlockSeek;
        break;
    }
    return objectState;
  }

  protected override void InitCamp() => this.Camp = this.EnemySht.CampType;

  public override void AddLuaDirty(LuaDirty luaDirty)
  {
    if (luaDirty <= LuaDirty.Shield)
    {
      if (luaDirty != LuaDirty.Hp && luaDirty != LuaDirty.Shield)
        return;
    }
    else if (luaDirty != LuaDirty.Buff && luaDirty != LuaDirty.Falter)
      return;
    this.m_LuaDirty |= luaDirty;
  }

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    if (attr == 148)
    {
      this.LocalTimeScale = finalValue;
      this.beObject.UpdateTimeScale(finalValue * (this.IgnoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale));
    }
    base.OnAttrValueChange(attr, finalValue, changedValue);
  }

  protected override void OnGameGlobalTimeScale()
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) this.beObject.AI != (UnityEngine.Object) null))
      return;
    this.beObject.AI.localTimeScale = this.BeUnitTimeScale();
  }

  public override float GetSkillRange(int skillIndex) => 50f;

  public override float GetSkillCoolDown(int skillIndex)
  {
    float[] skillCd = this.EnemySht.SkillCD;
    if (skillCd == null)
    {
      LogManager.LogError("@策划 [EnemySht] SkillCD 配置错误{ExcelID}");
      return 0.0f;
    }
    if (skillIndex < skillCd.Length && skillIndex >= 0)
      return skillCd[skillIndex];
    LogManager.LogError($"@策划 [EnemySht] 怪物{this.ExcelID} SkillCD 配置错误, ,配置的序号: {skillIndex} 技能数组长度：{skillCd.Length}");
    return 0.0f;
  }

  public override float GetSkillCoolDownByID(int skillID)
  {
    int[] skills = this.GetSKills();
    int skillIndex = 0;
    for (int index = 0; index < skills.Length; ++index)
    {
      if (skills[index] == skillID)
      {
        skillIndex = index;
        break;
      }
    }
    return this.GetSkillCoolDown(skillIndex);
  }

  protected override void InitSkill()
  {
    base.InitSkill();
    LinqExtensions.AddRange<int>(this.AllSkill, (IEnumerable<int>) this.GetSKills());
    foreach (int id in this.AllSkill)
    {
      if (id != 0)
        Singleton<SkillManager>.GetInstance().Create<NormalSkill>(id, (BeUnit) this);
    }
  }

  public override SkillUnitBase GetSkillUnit(int index)
  {
    if (this.IsDead || this.isDestroyed)
      return (SkillUnitBase) null;
    int[] skills = this.GetSKills();
    if (skills == null)
    {
      LogManager.LogError($"GetSKills EnemySht == null 怪物ID: {this.ExcelID}");
      return (SkillUnitBase) null;
    }
    if (index >= skills.Length || index < 0)
    {
      LogManager.LogError($"@策划 [EnemySht] 怪物技能序号配置错误, 怪物ID: {this.ExcelID}, Skill数量: {skills.Length}, 配置的序号: {index}");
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

  private void StopAIMove()
  {
    if (!(bool) (UnityEngine.Object) this.beObject)
      return;
    this.beObject.StopAIMove();
  }

  public override float GetRunSpd(int index)
  {
    if (this.EnemyLevelSht.BHSpd.Length == 0)
    {
      LogManager.LogError($"{this.beObject.name} @{this.ExcelID} [GetRunSpd] EnmBHSpd.Length == 0");
      return 0.0f;
    }
    if (index >= this.EnemyLevelSht.BHSpd.Length)
      index = 0;
    return this.EnemyLevelSht.BHSpd[index];
  }

  public override void InternalSetVisible(bool invisible)
  {
    if (this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
    {
      if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
        return;
      this.beObject.Visible = false;
    }
    else
      base.InternalSetVisible(invisible);
  }

  public override int[] GetSKills()
  {
    if (this.EnemySht == null)
      this.EnemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(this.ExcelID);
    if (this.EnemySht == null)
      return (int[]) null;
    return this.EnemySht?.Skills;
  }

  public override float GetDestroyTimer()
  {
    return (bool) (UnityEngine.Object) this.beObject && this.beObject.objectAsset is EnemyAsset ? (float) this.DestroyTimer / 1000f : base.GetDestroyTimer();
  }

  public void SetEffectShape(Transform effect)
  {
    if (effect.childCount <= 0)
      return;
    foreach (Transform transform in effect.GetChild(0))
    {
      string name = transform.name;
      if (name.StartsWith("DieShape"))
      {
        ParticleSystem component1 = transform.GetComponent<ParticleSystem>();
        if (!(bool) (UnityEngine.Object) component1)
          break;
        int num = name.IndexOf("_", StringComparison.Ordinal);
        if (num < 0)
        {
          LogManager.LogError($"@策划 [泽昌]=>特效DieShape命名错误，没有找到‘_’分割符 特效:{effect.name} 子节点名字:{name}");
        }
        else
        {
          string pointName = name.Substring(num + 1);
          GameObject pointObjByName = this.beObject.GetPointObjByName(pointName, true);
          if (!(bool) (UnityEngine.Object) pointObjByName)
          {
            LogManager.LogError($"@策划 [泽昌]=>没有在怪物{this.beObject.name}的namePointConfig 中找到名字为{pointName}的节点，无法赋值给死亡特效{effect.name} 特效子节点名字:{name}");
          }
          else
          {
            SkinnedMeshRenderer component2 = pointObjByName.GetComponent<SkinnedMeshRenderer>();
            if (!(bool) (UnityEngine.Object) component2)
            {
              LogManager.LogError($"@策划 [泽昌]=>怪物{this.beObject.name}的子节点[partName]没有SkinnedMeshRenderer组件，无法赋值给死亡特效Mesh");
            }
            else
            {
              ParticleSystem.ShapeModule shape = component1.shape;
              (shape).skinnedMeshRenderer = component2;
            }
          }
        }
      }
    }
  }

  protected override LuaBattleTargetEnum GetLuaEnumByType()
  {
    return this.EnemySht != null && this.EnemyLevelSht.EnmType == EnmType.Epic ? LuaBattleTargetEnum.Boss : LuaBattleTargetEnum.Null;
  }

  public override int GetBehaviourID()
  {
    if (this.EnemyLevelSht == null)
      this.EnemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelID);
    return this.EnemyLevelSht.BehaviorID;
  }

  public override int GetBehaviourConfigID()
  {
    if (this.EnemyLevelSht == null)
      this.EnemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelID);
    return this.EnemyLevelSht.BHConfigID;
  }

  public BeAttachPointUnit[] GetAttachPoints()
  {
    return this.gameEventEnemyAttachPointGroup?.GetHurtBoxes();
  }

  public BeAttachPointUnit GetAttachPoint(TPSData.PointType pointType)
  {
    return this.gameEventEnemyAttachPointGroup?.GetHurtBox(pointType);
  }

  protected override void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = this.FixedDamage(damageProcessInfo);
  }

  public override void BeHit(DamageProcessInfo damageProcessInfo)
  {
    base.BeHit(damageProcessInfo);
    this.CreateCameraShake(damageProcessInfo);
    this.PlaySkillAudio(damageProcessInfo);
    this.PlayHitWeaknessAudio(damageProcessInfo);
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

  protected override bool TakeDamage(DamageProcessInfo damageProcessInfo)
  {
    int num = base.TakeDamage(damageProcessInfo) ? 1 : 0;
    if (num != 0)
      this.PlayIKAnimation(damageProcessInfo);
    if (!this.HasState(StateFlag.ImmuneFalter) && !this.HasState(StateFlag.InAir))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) this, "GameEventEnemyAddFalterBuff", damageProcessInfo);
    if (!damageProcessInfo.Attacker.IsLocalPlayer())
      return num != 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>("OnEnemyHitByCharacter", damageProcessInfo);
    return num != 0;
  }

  protected override void TakeDamageAfterEvent(DamageProcessInfo damageProcessInfo)
  {
    base.TakeDamageAfterEvent(damageProcessInfo);
    this.TakeDamagePerformanceNextFrame(damageProcessInfo);
  }

  private void PlayIKAnimation(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.hurtBox.hitNormal == Vector3.zero || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) this.beObject.hitReaction)
      return;
    this.beObject.hitReaction.Hit(damageProcessInfo.hurtBox.hurtCollider, damageProcessInfo.hurtBox.hitNormal, damageProcessInfo.hurtBox.hitPoint);
  }

  private void CreateCameraShake(DamageProcessInfo damageProcessInfo)
  {
    if (!damageProcessInfo.isShootSkill || !(damageProcessInfo.Attacker is CharacterUnit attacker) || !((UnityEngine.Object) attacker.beObject != (UnityEngine.Object) null) || attacker.IsNetworkedPlayer() || !((UnityEngine.Object) attacker.beObject.weaponObjectAsset != (UnityEngine.Object) null))
      return;
    int cameraShakeId = ((WeaponAsset) attacker.beObject.weaponObjectAsset).cameraShakeID;
    if (cameraShakeId == 0)
      return;
    CameraManager.CameraShake (GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/CameraShake/CameraShake{0}.asset", cameraShakeId));
  }

  private void PlaySkillAudio(DamageProcessInfo damageProcessInfo)
  {
    if (!damageProcessInfo.HasFlag(DamageFlag.DontPlayHitAudio) || !(damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff))
      return;
    int resID = 0;
    switch (originalSkillOrBuff.RuntimeType)
    {
      case SkillIndex.Skill_N:
        resID = 61250025;
        break;
      case SkillIndex.Skill_R:
        resID = 61250039;
        break;
      case SkillIndex.Skill_A1:
        resID = 61250303;
        break;
      case SkillIndex.Skill_A4:
        resID = 0;
        break;
      case SkillIndex.Skill_N2:
        resID = 61250047;
        break;
      case SkillIndex.Skill_AC:
        resID = 0;
        break;
      case SkillIndex.Skill_A5:
        resID = 61250441;
        break;
    }
    if (damageProcessInfo.Attacker == null || !((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, damageProcessInfo.Attacker.ExcelID, this.beObject.gameObject);
  }

  private void PlayHitWeaknessAudio(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo == null || damageProcessInfo.Attacker == null || !damageProcessInfo.hitWeakness || damageProcessInfo.HasFlag(DamageFlag.DontPlayWeaknessEffects))
      return;
    BeObject beObject = damageProcessInfo.Attacker.beObject;
    AudioManager instance = Singleton<AudioManager>.instance;
    if (damageProcessInfo.originalSkillOrBuff?.OriginalCreator is CharacterUnit originalCreator && (UnityEngine.Object) originalCreator.beObject != (UnityEngine.Object) null)
      instance.PlayHitWeaknessVoice(61250251, originalCreator.ExcelID, this.beObject.gameObject);
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    if (!instance.disEnableWeakVoice)
      instance.PlayBeUnitVoice(61250110, this.excelID, beObject.gameObject);
    instance.PlayEnemyBeHitVoice(61250004, this.excelID, beObject.gameObject);
  }

  protected override void OnHpValueChange(float changedValue, float finalValue)
  {
    if (this.GetLuaEnumByType() == LuaBattleTargetEnum.Boss)
      this.AddLuaDirty(LuaDirty.Hp);
    if ((double) changedValue == 0.0 || (double) finalValue > 0.0)
      return;
    if (this.LastDamageInfo?.Attacker is CharacterUnit attacker)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(this.LastDamageInfo.HasFlag(DamageFlag.InFocusState) ? "ADSKill" : "HipfireKill", attacker.WeaponItemID, 0, 0, 0, 0);
    this.SetDead(true);
  }

  public override void SetDead(bool needDemiDead = true)
  {
    if (this.UnReady || this.IsDead)
      return;
    base.SetDead(needDemiDead);
    QuestEvent.KillEnemyEarlier(this, this.LastDamageInfo);
  }

  protected override void Dying()
  {
    if (this.EnemySht == null)
      return;
    this.DeadVFX();
    this.RemoveFlag(AIFlag.Alpha);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnEnemyDieEvent");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EnemyUnit>("OnEnemyDieEvent", this);
    QuestEvent.KillEnemy(this, this.LastDamageInfo);
    GameEventManager.RemoveGameEvent<GameEventEnemyAITree>((BaseUnit) this);
    this.StopAIMove();
    base.Dying();
  }

  public int DeadFalter { get; private set; }

  public void RecordFalter(float curFalter) => this.DeadFalter = (int) curFalter;

  private void DestroyVFX()
  {
    EnemyAsset objectAsset = (bool) (UnityEngine.Object) this.beObject ? this.beObject.objectAsset as EnemyAsset : (EnemyAsset) null;
    if ((UnityEngine.Object) objectAsset == (UnityEngine.Object) null)
      return;
    int deadType = (int) this.GetDeadType(objectAsset);
    EnemyAsset.DeadEffect destroyEffect = this.GetDestroyEffect(this.deadType, objectAsset);
    if (destroyEffect == null)
      return;
    this.CreatDeadEffect(destroyEffect);
  }

  private EnemyUnit.DeadType GetDeadType(EnemyAsset enemyAsset)
  {
    EnemyUnit.DeadType deadType = EnemyUnit.DeadType.Normal;
    float num = 140f;
    if (this.EnemyLevelSht != null)
    {
      switch (this.EnemyLevelSht.EnmType)
      {
        case EnmType.Elite:
        case EnmType.Epic:
          num = 190f;
          break;
      }
    }
    if ((double) this.DeadFalter > (double) num && enemyAsset.FalterDeadEffect != null)
      deadType = EnemyUnit.DeadType.Falter;
    if (this.HasFlag(AIFlag.CanFly) && enemyAsset.FlyDeadEffect != null)
      deadType = EnemyUnit.DeadType.InFly;
    return deadType;
  }

  private void DeadVFX()
  {
    EnemyAsset objectAsset = (bool) (UnityEngine.Object) this.beObject ? this.beObject.objectAsset as EnemyAsset : (EnemyAsset) null;
    if ((UnityEngine.Object) objectAsset == (UnityEngine.Object) null)
      return;
    switch ((bool) (UnityEngine.Object) objectAsset ? objectAsset.deadAnimationType : EnemyAsset.DeadAnimationType.Fall)
    {
      case EnemyAsset.DeadAnimationType.Boom:
        this.deadType = this.GetDeadType(objectAsset);
        EnemyAsset.DeadEffect deadEffect = this.GetDeadEffect(this.deadType, objectAsset);
        if (deadEffect == null)
          break;
        this.SetDestroyTimer(deadEffect);
        this.CreatDeadEffect(this.deadType, objectAsset);
        this.PlayDeadAudioDelay(deadEffect);
        this.ChangeMaterial(deadEffect);
        this.DeadAddForce(deadEffect);
        this.DeadRimEffect(deadEffect);
        break;
      case EnemyAsset.DeadAnimationType.Fall:
        if (this.EnemyLevelSht.EnmType != EnmType.Ordinary || this.isFly)
          break;
        this.OnDeadFallAnimation(2f);
        break;
    }
  }

  private void DeadAddForce(EnemyAsset.DeadEffect effect)
  {
    if (effect != null && (double) effect.Dead_HitBackDistance > 0.0)
    {
      Vector3 v = (this.beObject.gameObject.transform.position - Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position).WithY(0.0f).normalized * effect.Dead_HitBackDistance;
      this.beObject.cRigidbody.drag = effect.Dead_RigiDrag;
      this.beObject.AddForce(v.WithY(effect.Dead_HitFlyForce));
    }
    if (!(this.beObject.objectAsset is EnemyAsset objectAsset) || !objectAsset.lookAt)
      return;
    this.beObject.transform.LookAt(Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position);
    this.beObject.transform.rotation = this.beObject.transform.rotation with
    {
      x = 0.0f,
      z = 0.0f
    };
  }

  public void NoTriggerDying()
  {
    if (this.Invalid() || this.EnemyLevelID == EnvironmentManager.EnvironmentLevelID)
      return;
    this.DeadVFX();
    this.OnRecycle();
  }

  private void PlayDeadAudio(EnemyAsset.DeadEffect effect)
  {
    int resID;
    if (effect == null || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || !AudioConfig.EnemyDeadAudioDic.TryGetValue(effect.DeadAudioEnum, out resID))
      return;
    int index = this.PlayDeadAudioIndex != -1 ? this.PlayDeadAudioIndex : effect.DeadAudioEnumIndex;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, this.excelID, this.beObject.gameObject, index);
  }

  private void CreatDeadEffect(EnemyUnit.DeadType deadType, EnemyAsset enemyAsset)
  {
    EnemyAsset.DeadEffect deadEffect = this.GetDeadEffect(deadType, enemyAsset);
    if (deadEffect == null)
      return;
    this.CreatDeadEffect(deadEffect);
  }

  private EnemyAsset.DeadEffect GetDeadEffect(EnemyUnit.DeadType deadType, EnemyAsset enemyAsset)
  {
    switch (deadType)
    {
      case EnemyUnit.DeadType.Normal:
        return this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.normalDeadEffect;
      case EnemyUnit.DeadType.Falter:
        return this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.FalterDeadEffect;
      case EnemyUnit.DeadType.InFly:
        return this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.FlyDeadEffect;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private EnemyAsset.DeadEffect GetDestroyEffect(EnemyUnit.DeadType deadType, EnemyAsset enemyAsset)
  {
    EnemyAsset.DeadEffect destroyEffect;
    switch (deadType)
    {
      case EnemyUnit.DeadType.Normal:
        destroyEffect = this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.NormalDestroyEffect;
        break;
      case EnemyUnit.DeadType.Falter:
        destroyEffect = this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.FalterDestroyEffect;
        break;
      case EnemyUnit.DeadType.InFly:
        destroyEffect = this.GetDynamicDeadEffectByType(deadType) ?? enemyAsset.FlyDestroyEffect;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return destroyEffect;
  }

  private void CreatDeadEffect(EnemyAsset.DeadEffect effect)
  {
    if (effect == null)
      return;
    if ((double) effect.boomEffectDelayTime > 0.0)
      Timing.CallDelayed(effect.boomEffectDelayTime / 1000f, (Action) (() => this.PlayDeadEffect(effect)));
    else
      this.PlayDeadEffect(effect);
  }

  private void DeadRimEffect(EnemyAsset.DeadEffect effect)
  {
    if (effect == null || effect.RimEffect == null)
      return;
    foreach (EnemyAsset.IDeadChangeMat deadChangeMat in effect.RimEffect)
      deadChangeMat.Invoke(this.beObject);
  }

  private void SetDestroyTimer(EnemyAsset.DeadEffect effect)
  {
    this.DeadMaterialDelayTime = effect.deadMaterialDelayTime;
    this.DestroyTimer = effect.destortTimer;
  }

  private void PlayDeadAudio()
  {
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250470, this.excelID);
  }

  private void PlayDeadAudioDelay(EnemyAsset.DeadEffect effect)
  {
    if (effect == null)
      return;
    if ((double) effect.boomAudioDelayTime > 0.0)
      Timing.CallDelayed(effect.boomAudioDelayTime / 1000f, (Action) (() => this.PlayDeadAudio(effect)));
    else
      this.PlayDeadAudio(effect);
  }

  public void SetDynamicDeadEffectByType(
    EnemyUnit.DeadType effectType,
    EnemyAsset.DeadEffect effect)
  {
    if (this._dynamicDeadEffects == null)
      this._dynamicDeadEffects = new Dictionary<EnemyUnit.DeadType, EnemyAsset.DeadEffect>();
    this._dynamicDeadEffects[effectType] = effect;
  }

  public EnemyAsset.DeadEffect GetDynamicDeadEffectByType(EnemyUnit.DeadType effectType)
  {
    Dictionary<EnemyUnit.DeadType, EnemyAsset.DeadEffect> dynamicDeadEffects = this._dynamicDeadEffects;
    return dynamicDeadEffects == null ? (EnemyAsset.DeadEffect) null : CollectionExtensions.GetValueOrDefault<EnemyUnit.DeadType, EnemyAsset.DeadEffect>((IReadOnlyDictionary<EnemyUnit.DeadType, EnemyAsset.DeadEffect>) dynamicDeadEffects, effectType, (EnemyAsset.DeadEffect) null);
  }

  private void PlayDeadEffect(EnemyAsset.DeadEffect effect1)
  {
    if (effect1 == null)
      return;
    int boomEffectId = effect1.boomEffectID;
    if (boomEffectId <= 0 || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.gameObject == (UnityEngine.Object) null)
      return;
    TPSData.PointType boomEffectPointType = effect1.boomEffectPointType;
    bool followPointRotation = effect1.followPointRotation;
    Vector3 localScale = this.beObject.gameObject.transform.localScale;
    Vector3 vector3_1 = effect1.deadEffectScale * localScale;
    GameObject pointObj = effect1.forceFollow ? this.beObject.GetPointObj(boomEffectPointType) : (GameObject) null;
    Vector3 vector3_2 = effect1.forceFollow ? effect1.offset * localScale.y : Vector3.zero;
    float num = effect1.boomEffectDuration / 1000f;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = boomEffectId,
      Position = this.beObject.GetPointPos(boomEffectPointType) + effect1.offset * localScale.y,
      FollowRotation = followPointRotation,
      Rotation = followPointRotation ? this.beObject.GetPointObj(boomEffectPointType).transform.rotation : this.beObject.transform.rotation,
      Scale = vector3_1,
      Independent = true,
      ForceFollow = effect1.forceFollow,
      Parent = (GameObject) null,
      ForceFollowObject = pointObj,
      PosOffset = vector3_2,
      DurationTime = num,
      OriginalCreator = (BeUnit) this
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (effect2 =>
    {
      if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
        return;
      this.SetEffectShape(effect2.transform);
    }));
  }

  public int DeadMaterialDelayTime
  {
    get
    {
      if (this._deadMaterialDelayTime == -1)
      {
        if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.objectAsset == (UnityEngine.Object) null)
          return 0;
        EnemyAsset.DeadEffect normalDeadEffect = ((EnemyAsset) this.beObject.objectAsset).normalDeadEffect;
        this._deadMaterialDelayTime = normalDeadEffect != null ? normalDeadEffect.deadMaterialDelayTime : 0;
      }
      return this._deadMaterialDelayTime;
    }
    set => this._deadMaterialDelayTime = value;
  }

  private void ChangeMaterial(EnemyAsset.DeadEffect effect)
  {
    if (effect == null)
      return;
    if (this.DeadMaterialDelayTime > 0)
      Timing.CallDelayed((float) this.DeadMaterialDelayTime / 1000f, (Action) (() =>
      {
        if (this.isDestroyed)
          return;
        EffectTools.ChangeMaterial((BeObject) this.beObject, effect.deadMaterialValueType);
      }));
    else
      EffectTools.ChangeMaterial((BeObject) this.beObject, effect.deadMaterialValueType);
  }

  public void OnRecycle()
  {
    this.RemoveFlag(AIFlag.Alpha);
    this.DispatchDeadLuaEvent();
    this.OnDestroy();
  }

  public bool CanLink() => this.aiData?.aiConfig?.canLink ?? true;

  public float GetJumpHeight() => this.aiData?.aiConfig?.jumpHeight ?? default;

  public void PassLinkNode(bool canTraverse, Vector3 linkStartPos, Vector3 linkEndPos)
  {
    this.beObject.LinkNodeTraverse(canTraverse, linkStartPos, linkEndPos);
  }

  public bool BInvalid => this.Invalid();

  public enum DeadType
  {
    Normal,
    Falter,
    InFly,
  }
}
