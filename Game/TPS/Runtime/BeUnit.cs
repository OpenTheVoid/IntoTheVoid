// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Guirao.UltimateTextDamage;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;



#nullable disable
namespace TPS.RunTime;

public class BeUnit : BaseUnit, IBuffTarget, IAttrHolder, IBeUnitState
{
  private BeObject m_beObject;
  private Dictionary<int, AllSkillSht> _skillShtCache;
  private BeUnitEventManager _eventManager;
  private ActionRef<EntityMetaInfo, EntityComposer> _onBeforeCreateEntityModifier;
  private Action<BuffUnit> _onBeforeAddBuffModifier;
  private Action<DamageProcessInfo> _onBeforeCalculateDamageModifier;
  private Action<DamageProcessInfo> _onBeforeBeCalculateDamageModifier;
  private Action<DamageProcessInfo> _onAfterCalculateDamageModifier;
  private Action<DamageProcessInfo> _onAfterBeCalculateDamageModifier;
  protected BeUnitCamp m_BeUnitCamp;
  private List<float> _damageKeeper;
  protected LuaDirty m_LuaDirty;
  protected bool clientMarkDead;
  private static readonly HashSet<BeUnit> _activeUnits = new HashSet<BeUnit>();
  private static bool _globalEventsRegistered = false;
  private bool _isRegistered;
  private Dictionary<BuffTag, int> _buffTagDic;
  private Dictionary<BuffTag, int> _immuneTagDic;
  private static readonly HashSet<SkillAttr.AttrType> _specialAttrTypes = new HashSet<SkillAttr.AttrType>()
  {
    SkillAttr.AttrType.Range,
    SkillAttr.AttrType.Duration,
    SkillAttr.AttrType.Dmg,
    SkillAttr.AttrType.IntervalTime,
    SkillAttr.AttrType.SkillCrit,
    SkillAttr.AttrType.SkillCritMult,
    SkillAttr.AttrType.SkillTriggerRate
  };

  public float ComMult { get; set; } = 1f;

  public float SkillMult { get; set; } = 1f;

  public BeObject beObject
  {
    get
    {
      if (!(this is TeamUnit))
        return this.m_beObject;
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      return teamUnit == null ? (BeObject) null : (BeObject) teamUnit.beObject;
    }
    set => this.m_beObject = value;
  }

  protected HashSet<int> AllSkill { get; set; }

  protected SkillAttr SkillAttr { get; set; }

  private AllSkillSht GetCachedSkillSht(int skillID)
  {
    if (this._skillShtCache == null)
      this._skillShtCache = new Dictionary<int, AllSkillSht>(8);
    AllSkillSht cachedSkillSht;
    if (this._skillShtCache.TryGetValue(skillID, out cachedSkillSht))
      return cachedSkillSht;
    cachedSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID);
    this._skillShtCache[skillID] = cachedSkillSht;
    return cachedSkillSht;
  }

  public CreateBeObjectSuccessCallback SuccessCallBack { get; set; }

  public CreateBeObjectSuccessCallback SuccessLoadObjectCallBack { get; set; }

  public DamageProcessInfo LastDamageInfo
  {
    get => Singleton<DamageInfoManager>.GetInstance().GetLastDamageInfo(this);
  }

  public virtual bool CanBeHurt
  {
    get => this._canBeHurt;
    set => this._canBeHurt = value;
  }

  protected bool _canBeHurt { get; set; } = true;

  public void AddBeforeCreateEntityModifier(ActionRef<EntityMetaInfo, EntityComposer> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<EntityMetaInfo, EntityComposer>(ref this._onBeforeCreateEntityModifier, handler);
  }

  public void AddBeforeAddBuffModifier(Action<BuffUnit> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<BuffUnit>(ref this._onBeforeAddBuffModifier, handler);
  }

  public void AddBeforeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<DamageProcessInfo>(ref this._onBeforeCalculateDamageModifier, handler);
  }

  public void AddAfterCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<DamageProcessInfo>(ref this._onAfterCalculateDamageModifier, handler);
  }

  public void AddAfterBeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<DamageProcessInfo>(ref this._onAfterBeCalculateDamageModifier, handler);
  }

  public void AddBeforeBeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.RegisterModifier<DamageProcessInfo>(ref this._onBeforeBeCalculateDamageModifier, handler);
  }

  public void RemoveBeforeCreateEntityModifier(ActionRef<EntityMetaInfo, EntityComposer> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<EntityMetaInfo, EntityComposer>(ref this._onBeforeCreateEntityModifier, handler);
  }

  public void RemoveBeforeAddBuffModifier(Action<BuffUnit> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<BuffUnit>(ref this._onBeforeAddBuffModifier, handler);
  }

  public void RemoveBeforeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<DamageProcessInfo>(ref this._onBeforeCalculateDamageModifier, handler);
  }

  public void RemoveBeforeBeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<DamageProcessInfo>(ref this._onBeforeBeCalculateDamageModifier, handler);
  }

  public void RemoveAfterCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<DamageProcessInfo>(ref this._onAfterCalculateDamageModifier, handler);
  }

  public void RemoveAfterBeCalculateDamageModifier(Action<DamageProcessInfo> handler)
  {
    this.InitEventManager();
    this._eventManager?.UnregisterModifier<DamageProcessInfo>(ref this._onAfterBeCalculateDamageModifier, handler);
  }

  public CampType Camp { get; protected set; }

  public BeUnitCamp BeUnitCamp
  {
    get
    {
      BeUnitCamp camp;
      return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && Singleton<RoomManagerDemo>.instance.TryGetCamp(this, out camp) ? camp : this.m_BeUnitCamp;
    }
    private set => this.m_BeUnitCamp = value;
  }

  public virtual ThreatType threatType => ThreatType.Null;

  public bool EntityReleased => this.isDestroyed && !GameEntry.Entity.HasEntity(this.UID);

  protected StateMachineBase StateMachine { get; set; }

  public bool EffectVisible => (UnityEngine.Object) this.beObject != (UnityEngine.Object) null && this.beObject.Visible;

  public virtual float TimeScale
  {
    get
    {
      return this.LocalTimeScale * (this.IgnoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale);
    }
  }

  public HashSet<ISkillFlag> SkillFlagGroup { get; set; }

  public PerformFlag PFlag { get; set; }

  public StateFlag LFlag { get; set; }

  public StateFlag BFlag { get; set; }

  public Dictionary<StateFlag, int> BTagFlag { get; set; }

  public StateFlag SystemFlag { get; set; }

  public bool ServerMarkDead { set; get; }

  public bool ServerMarkDemiDead { get; set; }

  public bool IsDead
  {
    get
    {
      return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? this.ServerMarkDemiDead || this.ServerMarkDead : this.IsDemiDead || this.clientMarkDead;
    }
    protected set
    {
      this.clientMarkDead = value;
      if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        return;
      BeUnit beUnit = this;
      if (beUnit is AlliedUnit || beUnit is SummonedUnit)
      {
        this.ServerMarkDead = value;
      }
      else
      {
        if (!(this is InteractiveUnit interactiveUnit) || interactiveUnit.isNetworkedInteractiveUnit)
          return;
        this.ServerMarkDead = value;
      }
    }
  }

  public bool IsDemiDead { get; protected set; }

  public void SetBeUnitCamp(BeUnitCamp beUnitCamp) => this.BeUnitCamp = beUnitCamp;

  public void SetBeUnitCampNotNormal(BeUnitCamp beUnitCamp)
  {
    if (this.BeUnitCamp != BeUnitCamp.None)
      return;
    this.SetBeUnitCamp(beUnitCamp);
  }

  public virtual void OnShowCallBack(BeObject bindBeObject)
  {
    CreateBeObjectSuccessCallback successCallBack = this.SuccessCallBack;
    if (successCallBack != null)
      successCallBack(bindBeObject);
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeObject>((object) this.beObject, "LoadBeObjectSucc", bindBeObject);
  }

  public override void OnInit()
  {
    base.OnInit();
    this.IsDead = false;
    this.IsDemiDead = false;
    this.ServerMarkDemiDead = false;
    this.InitShied();
    this.InitCamp();
    this.InitAttr();
    this.RegisterEvent();
  }

  private void InitEventManager() => this._eventManager = new BeUnitEventManager(this);

  protected virtual void RegisterEvent()
  {
    if (!this._isRegistered)
    {
      BeUnit._activeUnits.Add(this);
      this._isRegistered = true;
      if (!BeUnit._globalEventsRegistered)
      {
        Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(BeUnit.OnGlobalTimeScale));
        Opsive.Shared.Events.EventHandler.RegisterEvent("StopBeUnitAudio", new Action(BeUnit.OnGlobalStopAudio));
        BeUnit._globalEventsRegistered = true;
      }
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this, "DamageProcess", new Action<int>(this.DamageProcess));
  }

  protected virtual void UnRegisterEvent()
  {
    if (this._isRegistered)
    {
      BeUnit._activeUnits.Remove(this);
      this._isRegistered = false;
      if (BeUnit._activeUnits.Count == 0 && BeUnit._globalEventsRegistered)
      {
        Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(BeUnit.OnGlobalTimeScale));
        Opsive.Shared.Events.EventHandler.UnregisterEvent("StopBeUnitAudio", new Action(BeUnit.OnGlobalStopAudio));
        BeUnit._globalEventsRegistered = false;
      }
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this, "DamageProcess", new Action<int>(this.DamageProcess));
  }

  private static void OnGlobalTimeScale()
  {
    foreach (BeUnit activeUnit in BeUnit._activeUnits)
    {
      if (activeUnit != null && !activeUnit.Invalid())
        activeUnit.OnGameGlobalTimeScale();
    }
  }

  private static void OnGlobalStopAudio()
  {
    foreach (BeUnit activeUnit in BeUnit._activeUnits)
    {
      if (activeUnit != null && !activeUnit.Invalid())
        activeUnit.StopAudio();
    }
  }

  public virtual void AfterLoadClip() => this.beObject?.AfterLoadClip();

  public override void OnCreate()
  {
    base.OnCreate();
    this.InitStateMachine();
  }

  public bool Invalid()
  {
    return this.UnReady || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || this.IsDead || this.isDestroyed;
  }

  public void ModifyState()
  {
    if (this.UnReady || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || this.IsDead && !this.IsDemiDead && !this.ServerMarkDemiDead || this.isDestroyed)
      return;
    this.beObject.ModifyState();
  }

  protected virtual void InitShied() => this._damageKeeper = new List<float>();

  protected virtual void InitCamp() => this.Camp = CampType.Char;

  protected void DisposeEvent()
  {
    this._eventManager?.Dispose();
    this._eventManager = (BeUnitEventManager) null;
    this._onBeforeCreateEntityModifier = (ActionRef<EntityMetaInfo, EntityComposer>) null;
    this._onBeforeAddBuffModifier = (Action<BuffUnit>) null;
    this._onBeforeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
    this._onBeforeBeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
    this._onAfterCalculateDamageModifier = (Action<DamageProcessInfo>) null;
    this._onAfterBeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
  }

  public override void OnDestroy()
  {
    this.DisposeEvent();
    base.OnDestroy();
    this.ExecuteDestroyEvent();
    this.UnRegisterEvent();
    this.RecycleBeObject();
    this.RemoveBuffAndGameEvent();
    this.DestroyAttr();
    this.DestroySkillAttr();
    this.SuccessCallBack = (CreateBeObjectSuccessCallback) null;
    this.SuccessLoadObjectCallBack = (CreateBeObjectSuccessCallback) null;
    this.StateMachine = (StateMachineBase) null;
    if (this._buffTagDic != null)
    {
      IDictionaryPool<BuffTag, int>.Release(this._buffTagDic);
      this._buffTagDic = (Dictionary<BuffTag, int>) null;
    }
    if (this._immuneTagDic != null)
    {
      IDictionaryPool<BuffTag, int>.Release(this._immuneTagDic);
      this._immuneTagDic = (Dictionary<BuffTag, int>) null;
    }
    this.ImmuneFlag.Clear();
  }

  protected void RemoveBuffAndGameEvent()
  {
    Singleton<GameEventManager>.GetInstance().RemoveAll((BaseUnit) this);
    Singleton<BuffManager>.instance.RemoveAllBuff((IBuffTarget) this);
    Singleton<ShieldManager>.instance.RemoveAllShield(this);
  }

  private void RecycleBeObject()
  {
    if ((bool) (UnityEngine.Object) this.beObject)
    {
      if (this.beObject.Available)
        this.beObject.Visible = false;
      this.beObject.OnObjectRecycle();
    }
    else
      EntityExtension.HideEntityWithLoading(this.UID);
  }

  private void DestroySnapShot()
  {
    Singleton<DamageInfoManager>.GetInstance().RemoveLastDamageInfo(this);
    this._damageKeeper?.Clear();
    this._damageKeeper = (List<float>) null;
    if (this.SkillFlagGroup != null)
    {
      IHashSetPool<ISkillFlag>.Release(this.SkillFlagGroup);
      this.SkillFlagGroup = (HashSet<ISkillFlag>) null;
    }
    this.LFlag = StateFlag.NUll;
    this.BFlag = StateFlag.NUll;
    IDictionaryPool<StateFlag, int>.Release(this.BTagFlag);
    this.BTagFlag = (Dictionary<StateFlag, int>) null;
    this._buffTagDic?.Clear();
    this._immuneTagDic?.Clear();
    DynamicParamsPool.ReleaseEntityParams(this.UID);
  }

  private void ExecuteDestroyEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnBeUnitDestroy");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>("OnBeUnitDestroy", this);
  }

  protected virtual void DestroySkillAttr()
  {
    SkillAttr skillAttr = this.SkillAttr;
    if (skillAttr != null)
      ((IReference) skillAttr).Release();
    this.SkillAttr = (SkillAttr) null;
    this.AllSkill?.Clear();
    this.AllSkill = (HashSet<int>) null;
    this._skillShtCache?.Clear();
    this._skillShtCache = (Dictionary<int, AllSkillSht>) null;
  }

  protected void DestroyAttr()
  {
    IBeUnitAttr attr = this.Attr;
    if (attr != null)
      ((IReference) attr).Release();
    this.Attr = (IBeUnitAttr) null;
  }

  public virtual GameObject SnapTargetShot()
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return (GameObject) null;
    if (Singleton<LevelManager>.instance.battleModeType <= (BattleModeType) 0)
      return (GameObject) null;
    if (LevelManager.InCity)
      return (GameObject) null;
    BeUnit attackTarget = this.beObject.GetAttackTarget();
    if (attackTarget == null)
      return (GameObject) null;
    if ((UnityEngine.Object) attackTarget.beObject == (UnityEngine.Object) null)
      return (GameObject) null;
    return (UnityEngine.Object) attackTarget.beObject.gameObject == (UnityEngine.Object) null ? (GameObject) null : attackTarget.beObject.gameObject;
  }

  public void SetAimSwitchTime(float aimSwitchMoveTime)
  {
    if (!(this.StateMachine is CharacterStateMachine stateMachine))
      return;
    stateMachine.SetAimSwitchTime(aimSwitchMoveTime);
  }

  public void SetStateMachine(string name, bool forceInstantly = false)
  {
    this.StateMachine?.SetState(name, forceInstantly);
  }

  public string GetState() => this.StateMachine?.GetState();

  public bool IsActiveState(string name)
  {
    StateMachineBase stateMachine = this.StateMachine;
    return stateMachine != null && stateMachine.StateEqual(name);
  }

  public void InvokeOnBeforeAddBuffModifier(BuffUnit buffUnit)
  {
    if (this._onBeforeAddBuffModifier != null)
    {
      foreach (Delegate invocation in this._onBeforeAddBuffModifier.GetInvocationList())
      {
        try
        {
          ((Action<BuffUnit>) invocation)(buffUnit);
        }
        catch (Exception ex)
        {
          LogManager.LogError($"执行Buff修改器时出错: {ex.Message}\n{ex.StackTrace}");
        }
      }
      this._onBeforeAddBuffModifier = (Action<BuffUnit>) null;
    }
    this.ApplyBuffDurationModifiers(buffUnit);
  }

  private void ApplyBuffDurationModifiers(BuffUnit buffUnit)
  {
    float attrValue1 = this.GetAttrValue(AttributeType.SpellTime, AttributeStateType.Final, false);
    if ((double) attrValue1 > 0.0 && buffUnit.BuffType == BuffType.Buff)
      buffUnit.TotalDurationTime += (int) ((double) buffUnit.TotalDurationTime * (double) attrValue1);
    float attrValue2 = this.GetAttrValue(AttributeType.SelfDebuffTime, AttributeStateType.Final, false);
    if ((double) attrValue2 <= 0.0 || buffUnit.BuffType != BuffType.Buff)
      return;
    buffUnit.TotalDurationTime += (int) ((double) buffUnit.TotalDurationTime * (double) attrValue2);
  }

  public void InvokeOnBeforeCreateEntityModifier(EntityMetaInfo metaInfo, EntityComposer composer)
  {
    if (this._onBeforeCreateEntityModifier == null)
      return;
    foreach (Delegate invocation in this._onBeforeCreateEntityModifier.GetInvocationList())
    {
      try
      {
        ((ActionRef<EntityMetaInfo, EntityComposer>) invocation)(ref metaInfo, ref composer);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"执行实体创建前修改器时出错: {ex.Message}\n{ex.StackTrace}");
      }
    }
    this._onBeforeCreateEntityModifier = (ActionRef<EntityMetaInfo, EntityComposer>) null;
  }

  public void InvokeOnBeforeCalculateDamageModifier(DamageProcessInfo damageProcessInfo)
  {
    if (this._onBeforeCalculateDamageModifier == null)
      return;
    foreach (Delegate invocation in this._onBeforeCalculateDamageModifier.GetInvocationList())
    {
      try
      {
        ((Action<DamageProcessInfo>) invocation)(damageProcessInfo);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"执行伤害计算前修改器时出错: {ex.Message}\n{ex.StackTrace}");
      }
    }
    this._onBeforeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
  }

  public void InvokeOnBeforeBeCalculateDamageModifier(DamageProcessInfo damageProcessInfo)
  {
    if (this._onBeforeBeCalculateDamageModifier == null)
      return;
    foreach (Delegate invocation in this._onBeforeBeCalculateDamageModifier.GetInvocationList())
    {
      try
      {
        ((Action<DamageProcessInfo>) invocation)(damageProcessInfo);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"执行受击者伤害计算前修改器时出错: {ex.Message}\n{ex.StackTrace}");
      }
    }
    this._onBeforeBeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
  }

  public void InvokeOnAfterCalculateDamageModifier(DamageProcessInfo damageProcessInfo)
  {
    if (this._onAfterCalculateDamageModifier == null)
      return;
    foreach (Delegate invocation in this._onAfterCalculateDamageModifier.GetInvocationList())
    {
      try
      {
        ((Action<DamageProcessInfo>) invocation)(damageProcessInfo);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"执行伤害计算后修改器时出错: {ex.Message}\n{ex.StackTrace}");
      }
    }
    this._onAfterCalculateDamageModifier = (Action<DamageProcessInfo>) null;
  }

  public void InvokeOnAfterBeCalculateDamageModifier(DamageProcessInfo damageProcessInfo)
  {
    if (this._onAfterBeCalculateDamageModifier == null)
      return;
    foreach (Delegate invocation in this._onAfterBeCalculateDamageModifier.GetInvocationList())
    {
      try
      {
        ((Action<DamageProcessInfo>) invocation)(damageProcessInfo);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"执行受击者伤害计算后修改器时出错: {ex.Message}\n{ex.StackTrace}");
      }
    }
    this._onAfterBeCalculateDamageModifier = (Action<DamageProcessInfo>) null;
  }

  public virtual void InternalSetVisible(bool invisible)
  {
    if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
      this.beObject.Visible = invisible;
    else
      this.SuccessCallBack += (CreateBeObjectSuccessCallback) (temp => temp.Visible = invisible);
  }

  public virtual float GetDestroyTimer() => 1f;

  public virtual void AddLuaDirty(LuaDirty luaDirty) => this.m_LuaDirty |= luaDirty;

  protected virtual void OnHpValueChange(float changedValue, float finalValue)
  {
    this.AddLuaDirty(LuaDirty.Hp);
    if ((double) changedValue == 0.0 || (double) finalValue > 0.0)
      return;
    this.SetDead();
  }

  public bool CanAutoFire() => !this.HasState(StateFlag.DontAutoFire);

  public virtual bool CanBeAutoFire() => true;

  public virtual float GetThreatSwitch() => this.HasTag(BuffTag.HatredFadesAway) ? 0.0f : 1f;

  public virtual bool IgnoreAnimatorTimeScale => this.GetIgnoreAnimatorTimeScale();

  public virtual bool GetIgnoreAnimatorTimeScale() => false;

  private void DamageProcess(int damageInfoUid)
  {
    DamageProcessInfo byUid = Singleton<DamageInfoManager>.instance.GetByUid(damageInfoUid);
    this.CalculateDamage(byUid);
    this.HitAttachPoint(byUid);
    if (!this.CanTakeDamage(byUid))
    {
      Singleton<DamagePerformanceManager>.instance.Add(byUid);
    }
    else
    {
      Singleton<DamageInfoManager>.instance.AddLastDamageInfo(this, byUid);
      this.TakeDamageBeforeEvent(byUid);
      int num1 = this.HitShield(byUid) ? 1 : 0;
      this.TakeDamageOnHitEvent(byUid);
      int num2 = this.TakeDamage(byUid) ? 1 : 0;
      if ((num1 | num2) != 0)
      {
        this.GiveElementDebuff(byUid);
        this.TakeDamageAfter(byUid);
        this.TakeDamageAfterEvent(byUid);
      }
      Singleton<DamagePerformanceManager>.instance.Add(byUid);
    }
  }

  protected virtual void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
  }

  public virtual void BeHit(DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo.AddFlag(DamagePerformanceFlag.BeHitEffect | DamagePerformanceFlag.Decal);
    this.PlayAudio(damageProcessInfo);
  }

  protected virtual bool CanTakeDamage(DamageProcessInfo damageProcessInfo)
  {
    if (this.IsDead || this.isDestroyed || !this.CanBeHurt)
      return false;
    if (!this.HasState(StateFlag.Invincible))
      return true;
    float num = 0.0f;
    foreach (OneElement element in (IEnumerable<OneElement>) damageProcessInfo.elementInfo.Elements)
      num += element.Damage.RemainingDamage;
    if ((double) num > 0.0)
      this.DamageText(damageProcessInfo, "invincible", 0.0f);
    return false;
  }

  protected virtual void HitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
  }

  public virtual void PerformanceHitAttachPoint(DamageProcessInfo damageProcessInfo)
  {
  }

  private bool HitShield(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.PenetrateShield))
      return false;
    float shieldFix = damageProcessInfo.HasFlag(DamageFlag.FixedDmg) ? 1f : this.GetShieldFix(damageProcessInfo);
    if ((double) shieldFix == 0.0 || (double) damageProcessInfo.Receiver.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false) <= 0.0)
      return false;
    this._damageKeeper.Clear();
    ElementInfo.OnElementHitShield(damageProcessInfo, shieldFix, this._damageKeeper);
    float num1 = 0.0f;
    foreach (float num2 in this._damageKeeper)
    {
      if ((double) num1 < 2147483648.0 - (double) num2)
      {
        num1 += num2;
      }
      else
      {
        num1 = (float) int.MaxValue;
        break;
      }
    }
    if ((double) num1 <= 0.99)
      return false;
    damageProcessInfo.damage = (float) DamageCalculator.LimitDmg(damageProcessInfo.damage + num1);
    damageProcessInfo.lossType |= LossType.LossTheShield;
    string damageTextKey = UITextDamageCanvasBase.GetDamageTextKey(damageProcessInfo);
    this.DamageText(damageProcessInfo, damageTextKey, num1);
    return true;
  }

  private float GetShieldFix(DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.ShieldAttackFix shieldAttackFix;
    return !DamageCalculator.TryGetShieldAttackFix(damageProcessInfo, out shieldAttackFix) ? 1f : (float) shieldAttackFix.GetValue();
  }

  protected virtual bool TakeDamage(DamageProcessInfo damageProcessInfo)
  {
    float hpFix = damageProcessInfo.HasFlag(DamageFlag.FixedDmg) ? 1f : this.GetHpFix(damageProcessInfo);
    if ((double) hpFix == 0.0)
      return false;
    this._damageKeeper.Clear();
    ElementInfo.OnElementHitHp(damageProcessInfo, hpFix, this._damageKeeper, this.Attr);
    float num1 = 0.0f;
    foreach (float num2 in this._damageKeeper)
    {
      if ((double) num1 < 2147483648.0 - (double) num2)
      {
        num1 += num2;
      }
      else
      {
        num1 = (float) int.MaxValue;
        break;
      }
    }
    if ((double) num1 <= 0.99)
      return false;
    damageProcessInfo.damage = (float) DamageCalculator.LimitDmg(damageProcessInfo.damage + num1);
    damageProcessInfo.hpDamage = (float) DamageCalculator.LimitDmg(damageProcessInfo.hpDamage + num1);
    damageProcessInfo.lossType |= LossType.LossTheHp;
    string damageTextKey = UITextDamageCanvasBase.GetDamageTextKey(damageProcessInfo);
    this.DamageText(damageProcessInfo, damageTextKey, num1);
    return true;
  }

  private float GetHpFix(DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.HpAttackFix hpAttackFix;
    return !DamageCalculator.TryGetHpAttackFix(damageProcessInfo, out hpAttackFix) ? 1f : (float) hpAttackFix.GetValue();
  }

  private void TakeDamageBeforeEvent(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.DontTriggerOnHit) || damageProcessInfo.Attacker == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) damageProcessInfo.Attacker, "OnHitOtherBefore", damageProcessInfo);
  }

  private void TakeDamageAfter(DamageProcessInfo damageProcessInfo)
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    this.beObject.TakeDamageAfter(damageProcessInfo);
  }

  private void TakeDamageOnHitEvent(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.DontTriggerOnHit))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) this, "OnHit", damageProcessInfo);
    if (damageProcessInfo.Attacker == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) damageProcessInfo.Attacker, "OnHitOther", damageProcessInfo);
  }

  private void GiveElementDebuff(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.damageType == DamageType.DotBuffDamageFormula || damageProcessInfo.damageType == DamageType.FrameDotBuffDamageFormula)
      return;
    BaseUnit originalSkillOrBuff = damageProcessInfo.originalSkillOrBuff;
    if (originalSkillOrBuff != null && damageProcessInfo.isNoWeaponSkill && originalSkillOrBuff is SkillUnitBase skillUnitBase)
      damageProcessInfo.elementInfo.ElementTriggerRate += skillUnitBase.GetSkillAttrValue(SkillAttr.AttrType.SkillTriggerRate);
    float f = damageProcessInfo.elementInfo.ElementTriggerRate + damageProcessInfo.elementInfo.ElementTriggerRateFix + damageProcessInfo.GetAttackAttrValue(AttributeType.BaseTriggerRateAdd);
    if ((double) f <= 0.0)
      return;
    IReadOnlyList<OneElement> elements = damageProcessInfo.elementInfo.Elements;
    if (elements == null)
      return;
    List<OneElement> oneElementList = IPool<OneElement>.Get();
    foreach (OneElement oneElement in (IEnumerable<OneElement>) elements)
    {
      if (oneElement.ElementFlag != ElementFlag.ELMT0)
        oneElementList.Add(oneElement);
    }
    if (oneElementList.Count == 0)
      return;
    BeUnit receiver = damageProcessInfo.Receiver;
    if (receiver == null)
      return;
    float num1 = Mathf.Floor(f);
    for (int index = 0; (double) index < (double) num1; ++index)
    {
      ElementFlag once = this.GetOnce(oneElementList);
      if (once == ElementFlag.Null)
      {
        if (damageProcessInfo.originalSkillOrBuff != null)
          LogManager.LogError($"@策划 添加元素异常返回了ElementFlag.Null,需要检查来源{damageProcessInfo.originalSkillOrBuff.ExcelID}");
      }
      else
      {
        Singleton<BuffManager>.instance.AddDebuffByElement(damageProcessInfo, receiver, once);
        damageProcessInfo.triggerDot |= once;
      }
    }
    float num2 = f - num1;
    if ((double) num2 > 0.0 && (double) UnityEngine.Random.Range(0.0f, 1f) < (double) num2)
    {
      ElementFlag once = this.GetOnce(oneElementList);
      if (once == ElementFlag.Null)
      {
        if (damageProcessInfo.originalSkillOrBuff != null)
          LogManager.LogError($"@策划 添加元素异常返回了ElementFlag.Null,需要检查来源{damageProcessInfo.originalSkillOrBuff.ExcelID}");
      }
      else
      {
        Singleton<BuffManager>.instance.AddDebuffByElement(damageProcessInfo, receiver, once);
        damageProcessInfo.triggerDot |= once;
      }
    }
    IPool<OneElement>.Release(oneElementList);
  }

  private ElementFlag GetOnce(List<OneElement> elementInfos)
  {
    float maxInclusive = 0.0f;
    foreach (OneElement elementInfo in elementInfos)
      maxInclusive += elementInfo.Damage.OriginDamage;
    float num1 = UnityEngine.Random.Range(0.0f, maxInclusive);
    float num2 = 0.0f;
    foreach (OneElement elementInfo in elementInfos)
    {
      num2 += elementInfo.Damage.OriginDamage;
      if ((double) num2 >= (double) num1)
        return elementInfo.ElementFlag;
    }
    return ElementFlag.Null;
  }

  protected virtual void TakeDamageAfterEvent(DamageProcessInfo damageProcessInfo)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) this, "OnHitAfter", damageProcessInfo);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>("OnHitAfter", damageProcessInfo);
    if (damageProcessInfo.Attacker != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) damageProcessInfo.Attacker, "OnHitOtherAfter", damageProcessInfo);
    if (!(damageProcessInfo.sourceInfo is EntitySource sourceInfo) || !((UnityEngine.Object) sourceInfo.entityUnit?.beObject != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) sourceInfo.entityUnit.beObject.gameObject, "OnHitOtherAfter", damageProcessInfo);
  }

  private void DamageText(DamageProcessInfo damageProcessInfo, string key, float value)
  {
    Vector3 textPos;
    if (!this.CanShowDamageText() || !this.TryGetTextPos(damageProcessInfo, out textPos))
      return;
    UltimateTextDamageManager.TakeDamage(textPos, value, key, damageProcessInfo);
  }

  protected virtual bool CanShowDamageText() => true;

  protected virtual bool TryGetTextPos(DamageProcessInfo damageProcessInfo, out Vector3 textPos)
  {
    textPos = Vector3.zero;
    int num = damageProcessInfo.hurtBox.ShowOrHideDamageText() ? 1 : 0;
    if (num == 0)
      return num != 0;
    textPos = damageProcessInfo.hurtBox.GetHitPosition() + new Vector3(0.0f, 0.8f, 0.0f);
    return num != 0;
  }

  public bool CheckCamp(EntityUnit originalEntity, BeUnitCampRelation beUnitCampRelation)
  {
    return originalEntity == null || this.CheckCamp(originalEntity.OriginalCreator, beUnitCampRelation);
  }

  public bool CheckCamp(BeUnit originalCreator, BeUnitCampRelation beUnitCampRelation)
  {
    if (beUnitCampRelation == BeUnitCampRelation.DontCheck)
      return true;
    return !BeUnitCampUtility.CheckSelf(beUnitCampRelation) ? this != originalCreator && (!BeUnitCampUtility.CheckTeam(beUnitCampRelation) || this != originalCreator) && BeUnitCampUtility.CheckRelation(beUnitCampRelation, originalCreator.BeUnitCamp, this.BeUnitCamp) : this == originalCreator || BeUnitCampUtility.CheckRelation(beUnitCampRelation, originalCreator.BeUnitCamp, this.BeUnitCamp);
  }

  private void PlayAudio(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.DontPlayHitAudio))
      return;
    PerformanceInfo performanceInfo = damageProcessInfo.performanceInfo;
    int audioId = performanceInfo.HitAudioInfo.AudioID;
    if (audioId == 0)
      return;
    AudioInfo hitAudioInfo = performanceInfo.HitAudioInfo;
    int num;
    if (hitAudioInfo.UnitIndex != 0)
    {
      hitAudioInfo = performanceInfo.HitAudioInfo;
      num = hitAudioInfo.UnitIndex;
    }
    else
    {
      BeUnit attacker = damageProcessInfo.Attacker;
      num = attacker != null ? attacker.ExcelID : 0;
    }
    int beUnitID = num;
    hitAudioInfo = performanceInfo.HitAudioInfo;
    int index = hitAudioInfo.Index;
    Singleton<AudioManager>.instance.PlayBeUnitVoiceLimited(audioId, beUnitID, this.beObject.gameObject, index);
  }

  public virtual bool Resurrect()
  {
    if (this.clientMarkDead || !this.IsDemiDead)
      return false;
    this.IsDemiDead = false;
    this.AddAttrValue(AttributeType.ResurrectCount, -1f);
    this.SetAttrValue(AttributeType.CurHp, this.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false));
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnResurrect");
    if ((bool) (UnityEngine.Object) this.beObject)
      this.beObject.Resurrect();
    return true;
  }

  public virtual void SetDemiDead()
  {
    if (this.IsDemiDead)
      return;
    this.RemoveBuffIfNeed();
    this.IsDemiDead = true;
    this.OnBeginDeadEvent();
    if ((bool) (UnityEngine.Object) this.beObject)
      this.beObject.OnDemiDead();
    this.OnDyingEvent();
  }

  public virtual void SetDead(bool needDemiDead = true)
  {
    if (this.UnReady || this.IsDead)
      return;
    this.IsDead = true;
  }

  public virtual void DeadProgress()
  {
    this.OnBeginDeadEvent();
    this.Dying();
  }

  protected virtual void OnBeginDeadEvent()
  {
    DamageProcessInfo lastDamageInfo = this.LastDamageInfo;
    BeUnit attacker;
    if (Singleton<RoomManagerDemo>.instance.TryGetLastAttacker(this, out attacker))
    {
      if (lastDamageInfo == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) attacker, "OnKillOtherBefore", lastDamageInfo);
    }
    else
    {
      if (lastDamageInfo == null || lastDamageInfo.Attacker == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) lastDamageInfo.Attacker, "OnKillOtherBefore", lastDamageInfo);
    }
  }

  protected virtual void Dying()
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    this.beObject.OnDead();
    this.OnDyingEvent();
    this.RemoveBuffAndGameEvent();
    this.UpdateLuaEvent();
    this.DispatchDeadLuaEvent();
  }

  private void OnDyingEvent()
  {
    DamageProcessInfo lastDamageInfo = this.LastDamageInfo;
    BeUnit attacker1;
    if (Singleton<RoomManagerDemo>.instance.TryGetLastAttacker(this, out attacker1))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) attacker1, "OnKillOther", lastDamageInfo);
    }
    else
    {
      if (lastDamageInfo != null && lastDamageInfo.Attacker != null)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) lastDamageInfo.Attacker, "OnKillOther", lastDamageInfo);
        if (lastDamageInfo.Attacker is AlliedUnit attacker2 && attacker2.OriginalCreator is CharacterUnit originalCreator && (attacker2.AlliedType == CampType.CharBuilding || attacker2.AlliedType == CampType.Drone))
          Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) originalCreator, "OnKillOther", lastDamageInfo);
      }
      if (lastDamageInfo?.sourceInfo is EntitySource sourceInfo)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) sourceInfo.entityUnit, "OnKillOther", lastDamageInfo);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnDeath");
  }

  public bool TryGetShieldMaterialType(out MaterialType materialType)
  {
    materialType = Singleton<ShieldManager>.instance.GetMaterialType(this);
    return materialType != 0;
  }

  protected DamageProcessInfo FixedDamage(DamageProcessInfo damageProcessInfo)
  {
    CampType? camp = damageProcessInfo.Attacker?.Camp;
    bool flag;
    if (camp.HasValue)
    {
      switch (camp ?? default)
      {
        case CampType.Char:
        case CampType.Drone:
        case CampType.CharBuilding:
          flag = true;
          goto label_4;
      }
    }
    flag = false;
label_4:
    if (!flag)
      return damageProcessInfo;
    if (GlobalConfig.instance.bOneShootMan || damageProcessInfo.HasFlag(DamageFlag.Seckill))
    {
      damageProcessInfo.ReCalculateByFixedDamage((float) ((double) this.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) + (double) this.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false) + 1.0));
      damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
      return damageProcessInfo;
    }
    if (damageProcessInfo.HasFlag(DamageFlag.FixedDmg) || !GlobalConfig.instance.bFixedDamage)
      return damageProcessInfo;
    damageProcessInfo.ReCalculateByFixedDamage((float) GlobalConfig.instance.shootDamage);
    damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
    return damageProcessInfo;
  }

  public virtual void DispatchUpdateLuaEvent(LuaDirty luaDirty, BuffDataUtil buffDataUtil = null)
  {
    LuaBattleTargetEnum luaTargetEnum = this.GetLuaTargetEnum();
    if (luaTargetEnum == LuaBattleTargetEnum.Null)
      return;
    LuaCSharpBridgeUtil.UpdateUtil(luaTargetEnum, luaDirty, LuaCSharpBridgeUtil.ResetBattleUtilData(this, buffDataUtil));
  }

  public virtual void DispatchDeadLuaEvent()
  {
    LuaBattleTargetEnum luaTargetEnum = this.GetLuaTargetEnum();
    if (luaTargetEnum == LuaBattleTargetEnum.Null)
      return;
    LuaCSharpBridgeUtil.RemoveUtil(luaTargetEnum, LuaCSharpBridgeUtil.ResetBattleUtilData(this));
  }

  public virtual void DispatchInitialLuaEvent(BattleUtilInitialData initialData)
  {
    LuaBattleTargetEnum luaTargetEnum = this.GetLuaTargetEnum();
    if (luaTargetEnum == LuaBattleTargetEnum.Null)
      return;
    LuaCSharpBridgeUtil.AddUtil(luaTargetEnum, initialData);
  }

  public LuaBattleTargetEnum GetLuaTargetEnum()
  {
    return this.isDestroyed ? LuaBattleTargetEnum.Null : this.GetLuaEnumByType();
  }

  protected virtual LuaBattleTargetEnum GetLuaEnumByType() => LuaBattleTargetEnum.Null;

  IBuffTargetView IBuffTarget.BuffTargetView => (IBuffTargetView) this.beObject;

  BeUnit IBuffTarget.GetBeUnit() => this;

  BeObject IBuffTarget.GetBeObject() => this.beObject;

  string IBuffTarget.GetName()
  {
    return !((UnityEngine.Object) this.beObject == (UnityEngine.Object) null) ? this.beObject.name : "";
  }

  public InfinityFlags<BuffFlag> ImmuneFlag { get; set; }

  public Dictionary<BuffTag, int> BuffTagDic
  {
    get
    {
      if (this._buffTagDic == null)
        this._buffTagDic = IDictionaryPool<BuffTag, int>.Get();
      return this._buffTagDic;
    }
    private set => this._buffTagDic = value;
  }

  public Dictionary<BuffTag, int> ImmuneTagDic
  {
    get
    {
      if (this._immuneTagDic == null)
        this._immuneTagDic = IDictionaryPool<BuffTag, int>.Get();
      return this._immuneTagDic;
    }
    set => this._immuneTagDic = value;
  }

  protected virtual void BuffStateToBeUnitState()
  {
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) this);
    List<BuffUnit> list = IPool<BuffUnit>.Get();
    if (buffs == null)
      return;
    foreach (BuffUnit buffUnit in buffs.Values)
      list.Add(buffUnit);
    list.Sort((Comparison<BuffUnit>) ((a, b) => a.TagLevel.CompareTo(b.TagLevel)));
    this.ClearBuffState();
    foreach (BuffUnit buffUnit in list)
      this.AddBuffState(this.SetBuffStateToObjectState(buffUnit.BuffState));
    IPool<BuffUnit>.Release(list);
    this.ModifyState();
  }

  public void AddStateFlagByStateType(StateType type)
  {
    this.AddState(this.SetBuffStateToObjectState(type));
  }

  public void RemoveStateFlagByStateType(StateType type)
  {
    this.RemoveState(this.SetBuffStateToObjectState(type));
  }

  protected virtual StateFlag SetBuffStateToObjectState(StateType type) => StateFlag.NUll;

  public virtual void BuffModifyState()
  {
    if (this.IsDead && !this.IsDemiDead && !this.ServerMarkDemiDead)
      return;
    this.BuffStateToBeUnitState();
  }

  public void AddTag(BuffTag buffTag)
  {
    int num1;
    if (this.BuffTagDic.TryGetValue(buffTag, out num1))
    {
      int num2 = num1 + 1;
      this.BuffTagDic[buffTag] = num2;
    }
    else
      this.BuffTagDic.Add(buffTag, 1);
  }

  public bool HasTag(BuffTag buffTag)
  {
    int num;
    return this.BuffTagDic.TryGetValue(buffTag, out num) && num > 0;
  }

  public void RemoveTag(BuffTag buffTag)
  {
    int num1;
    if (!this.BuffTagDic.TryGetValue(buffTag, out num1) || num1 <= 0)
      return;
    int num2 = num1 - 1;
    this.BuffTagDic[buffTag] = num2;
  }

  public virtual IBeUnitAttr Attr { get; protected set; }

  protected virtual void InitAttr<T>() where T : class, IBeUnitAttr, new()
  {
    if (this.Attr == null)
    {
      IBeUnitAttr beUnitAttr;
      this.Attr = beUnitAttr = (IBeUnitAttr) ReferencePool.Acquire<T>();
    }
    this._InitAttr();
  }

  public virtual void InitAttr() => this._InitAttr();

  private void _InitAttr()
  {
    this.InitSkillID();
    this.Attr?.Initial(this);
    this.InitSkill();
  }

  protected virtual void InitSkillID()
  {
  }

  protected virtual void InitSkill()
  {
    this.SkillAttr = ReferencePool.Acquire<SkillAttr>();
    this.SkillAttr.Init(this);
    this.AllSkill = new HashSet<int>();
  }

  public HashSet<int> GetAllSkillID() => this.AllSkill;

  public bool CheckSkillID(int skillID) => this.AllSkill == null || this.AllSkill.Contains(skillID);

  public virtual bool CheckFrameID(int skillID) => true;

  protected virtual void InitStateMachine()
  {
  }

  public override void Update(float timer)
  {
    this.StateMachine?.Update();
    this.UpdateLuaEvent();
  }

  public override void LateUpdate(float timer)
  {
    if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
      this.beObject.UpdateAnim(timer);
    base.LateUpdate(timer);
  }

  private void UpdateLuaEvent()
  {
    if (this.m_LuaDirty == LuaDirty.None)
      return;
    this.DispatchUpdateLuaEvent(this.m_LuaDirty);
    this.m_LuaDirty = LuaDirty.None;
  }

  public void BlockAttr(AttributeType attr, AttributeStateType type, int value)
  {
    this.Attr.BlockAttr((int) attr, type, value);
  }

  public void RemoveBlockAttr(AttributeType attr, AttributeStateType type)
  {
    this.Attr.RemoveBlockAttr((int) attr, type);
  }

  public float GetAttrValue(AttributeType type, AttributeStateType stateType = AttributeStateType.Final, bool ignoreBlock = false)
  {
    IBeUnitAttr attr = this.Attr;
    return attr == null ? 0.0f : attr.GetValue((int) type, stateType, ignoreBlock);
  }

  public float GetRawValue(AttributeType type)
  {
    IBeUnitAttr attr = this.Attr;
    return attr == null ? 0.0f : attr.GetUnitRawValue((int) type);
  }

  public void AddAttrValue(AttributeType type, float value)
  {
    this.Attr?.AddValue((int) type, value);
  }

  public void SetAttrValue(AttributeType type, float value)
  {
    this.Attr?.SetValue((int) type, value);
  }

  public void SetAttrBaseValue(AttributeType type, float value)
  {
    this.Attr?.SetBaseValue((int) type, value);
  }

  public void MultAttrValue(AttributeType type, float value)
  {
    this.Attr?.MultAddValue((int) type, value);
  }

  public void MultMultAttrValue(AttributeType type, float value)
  {
    this.Attr?.MultMultValue((int) type, value);
  }

  public void RestoreDefaultValue(AttributeType type) => this.Attr?.RestoreDefaultValue((int) type);

  public void BuffMultValue(AttributeType attr, float value, bool isRemoveBuff)
  {
    this.Attr?.BuffMultValue((int) attr, value, isRemoveBuff);
  }

  public void BuffMultAddValue(AttributeType attr, float value, bool isRemoveBuff)
  {
    this.Attr?.BuffMultAddValue((int) attr, value, isRemoveBuff);
  }

  public void BuffMultMultValue(AttributeType attr, float value, bool isRemoveBuff)
  {
    this.Attr?.BuffMultMultValue((int) attr, value, isRemoveBuff);
  }

  protected virtual void OnGameGlobalTimeScale()
  {
  }

  protected virtual void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        this.OnHpValueChange(changedValue, finalValue);
        break;
      case AttributeType.MaxShd:
      case AttributeType.CurShd:
        this.AddLuaDirty(LuaDirty.Shield);
        break;
      case AttributeType.MoveSpd:
        this.beObject.UpdateMoveSpd(finalValue);
        break;
      case AttributeType.RunScale:
        this.beObject.UpdateRunScale(finalValue);
        break;
      case AttributeType.MaxEnergy:
      case AttributeType.CurEnergy:
        this.AddLuaDirty(LuaDirty.Mp);
        break;
      case AttributeType.ShdReg:
      case AttributeType.ShieldChargingDelay:
      case AttributeType.SelfMaxShdFix:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, float, float>("OnShieldAttrChange", this.UID, attr, finalValue, changedValue);
        break;
      case AttributeType.CollisionSize:
        this.beObject.SetColliderSize(finalValue);
        break;
      case AttributeType.MaxFalter:
      case AttributeType.CurFalter:
        this.AddLuaDirty(LuaDirty.Falter);
        break;
    }
  }

  public virtual void BeginRootMotion(SkillRootMotion rootMotion)
  {
  }

  public virtual void ResetRootMotion(SkillRootMotion rootMotion)
  {
  }

  public virtual void EndRootMotion(SkillRootMotion rootMotion)
  {
  }

  public virtual void Move(ref SkillRootMotion rootMotion)
  {
  }

  public virtual bool CheckCollision(SkillRootMotion rootMotion) => true;

  public virtual float GetSkillCoolDown(int skillIndex) => 0.0f;

  public virtual float GetSkillRange(int skillIndex) => 0.0f;

  public virtual float GetSkillCoolDownByID(int skillID) => 0.0f;

  public virtual int GetWeaponSkillExcelID() => 0;

  public virtual SkillUnitBase GetSkillUnit(int index) => (SkillUnitBase) null;

  public Dictionary<int, ISkillAttr> GetAllSkillAttr() => this.SkillAttr?.GetAllSkillAttr();

  public void AddSkillAttr(int skillID)
  {
    if (skillID == 0)
      return;
    this.SkillAttr?.AddSkillAttr(skillID);
  }

  public void AddFireAttr(int skillID)
  {
    if (skillID == 0)
      return;
    this.SkillAttr?.AddFireAttr(skillID);
  }

  public bool HasSkillGraph(int skillID) => this.beObject.AnimatorMonitor.HasSkill(skillID);

  public void AddSkillGraph(int skillID)
  {
    this.beObject.AnimatorMonitor.ExpandSkill(skillID);
    this.beObject.AnimStateController.ExpandSkillAnimationClip(skillID);
  }

  public virtual float GetRunSpd(int skillIndex) => 0.0f;

  public bool HasSkill(int skillID)
  {
    SkillAttr skillAttr = this.SkillAttr;
    return skillAttr != null && skillAttr.HasSkillID(skillID);
  }

  public bool GetSkillAttrsArray(int skillID, SkillAttr.AttrType[] attrTypes, float[] results)
  {
    if (attrTypes == null || results == null || attrTypes.Length != results.Length)
      return false;
    AllSkillSht cachedSkillSht = this.GetCachedSkillSht(skillID);
    if (cachedSkillSht == null)
      return false;
    Span<SkillAttr.AttrType> span = MemoryExtensions.AsSpan<SkillAttr.AttrType>(attrTypes);
    for (int index1 = 0; index1 < span.Length; ++index1)
    {
      SkillAttr.AttrType attrType = attrTypes[index1];
      if (BeUnit._specialAttrTypes.Contains(attrType))
      {
        float[] numArray = results;
        int index2 = index1;
        SkillAttr skillAttr = this.SkillAttr;
        double num = skillAttr != null ? (double) skillAttr.CalSpecialAttr(cachedSkillSht, attrType) : 0.0;
        numArray[index2] = (float) num;
      }
      else
      {
        float[] numArray = results;
        int index3 = index1;
        SkillAttr skillAttr = this.SkillAttr;
        double num = skillAttr != null ? (double) skillAttr.GetValue(skillID, attrType) : 0.0;
        numArray[index3] = (float) num;
      }
    }
    return true;
  }

  private float CalculateCostValue(AllSkillSht skillSht, int skillID)
  {
    SkillAttr skillAttr = this.SkillAttr;
    float costValue = skillAttr != null ? skillAttr.GetValue(skillID, SkillAttr.AttrType.CostValue) : 0.0f;
    if (skillSht.CostType != SkillCost.Energy)
      return costValue;
    FormulaUtilities.SkillRCost skillRcost = FormulaCalculate.SkillRCost;
    skillRcost.BaseSkillRCost = (double) costValue;
    skillRcost.AttributeRCost = (double) this.GetAttrValue(AttributeType.SkillRCost, AttributeStateType.Final, false);
    switch (skillSht.SkillTag)
    {
      case SkillTag.SkillA:
        skillRcost.AttributeRCost += (double) this.GetAttrValue(AttributeType.SkillRCostA, AttributeStateType.Final, false);
        skillRcost.AttributeRCost = (double) Mathf.Max((float) skillRcost.AttributeRCost, 0.25f);
        break;
      case SkillTag.SkillR:
        skillRcost.AttributeRCost += (double) this.GetAttrValue(AttributeType.SkillRCostR, AttributeStateType.Final, false);
        skillRcost.AttributeRCost = (double) Mathf.Max((float) skillRcost.AttributeRCost, 0.25f);
        break;
    }
    return (float) skillRcost.GetValue();
  }

  public float GetSkillAttr(int skillID, SkillAttr.AttrType attrType)
  {
    switch (attrType)
    {
      case SkillAttr.AttrType.Range:
      case SkillAttr.AttrType.Duration:
      case SkillAttr.AttrType.Dmg:
      case SkillAttr.AttrType.IntervalTime:
      case SkillAttr.AttrType.SkillCrit:
      case SkillAttr.AttrType.SkillCritMult:
      case SkillAttr.AttrType.SkillTriggerRate:
        AllSkillSht cachedSkillSht1 = this.GetCachedSkillSht(skillID);
        if (cachedSkillSht1 == null)
          return 0.0f;
        SkillAttr skillAttr1 = this.SkillAttr;
        return skillAttr1 == null ? 0.0f : skillAttr1.CalSpecialAttr(cachedSkillSht1, attrType);
      case SkillAttr.AttrType.CostValue:
        AllSkillSht cachedSkillSht2 = this.GetCachedSkillSht(skillID);
        return cachedSkillSht2 == null ? 0.0f : this.CalculateCostValue(cachedSkillSht2, skillID);
      default:
        SkillAttr skillAttr2 = this.SkillAttr;
        return skillAttr2 == null ? 0.0f : skillAttr2.GetValue(skillID, attrType);
    }
  }

  public float GetSkillAttrBase(int skillID, SkillAttr.AttrType attrType)
  {
    SkillAttr skillAttr = this.SkillAttr;
    return skillAttr == null ? 0.0f : skillAttr.GetBaseValue(skillID, attrType);
  }

  public float GetSkillBaseAttr(int skillID, SkillAttr.AttrType attrType)
  {
    AllSkillSht cachedSkillSht = this.GetCachedSkillSht(skillID);
    if (cachedSkillSht == null)
      return 0.0f;
    SkillAttr skillAttr = this.SkillAttr;
    return skillAttr == null ? 0.0f : skillAttr.GetCalSpecialBaseAttr(cachedSkillSht, attrType);
  }

  public void AddSkillAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    this.SkillAttr?.AddAttrValue(skillID, attrType, value);
  }

  public void SetSkillAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    this.SkillAttr?.SetAttrValue(skillID, attrType, value);
  }

  public void BuffAddSkillAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    if ((double) value == 0.0)
      return;
    this.SkillAttr?.BuffAddValue(skillID, attrType, value);
  }

  public void BuffMultSkillAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    this.SkillAttr?.BuffMultValue(skillID, attrType, value);
  }

  public virtual void SelfRelease() => this.DestroySnapShot();

  public virtual void AddSkillBuff(int[] skillPS)
  {
    if (skillPS == null)
      return;
    foreach (int num in skillPS)
    {
      if (num > 0)
      {
        BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(num, typeof (BuffSht));
        if (buffSht != null && !((IEnumerable<BuffTag>) buffSht.BuffTag).Contains<BuffTag>(BuffTag.Immediate))
          Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this, num, lastUnit: (BaseUnit) this, originalCreator: this);
      }
    }
  }

  public virtual void RemoveSkillBuff(int[] skillPS)
  {
    if (skillPS == null)
      return;
    foreach (int buffID in skillPS)
    {
      if (buffID > 0)
        Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) this, buffID, 1);
    }
  }

  public bool IsCharacterCamp()
  {
    BeUnitCamp beUnitCamp = this.BeUnitCamp;
    return beUnitCamp >= BeUnitCamp.Character1 && beUnitCamp < BeUnitCamp.Enemy1;
  }

  public virtual void UISkillUpdateCoolDown(int skillID, int curCd, int maxCd)
  {
  }

  protected virtual void StopAudio()
  {
  }

  private void RemoveBuffIfNeed()
  {
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) this);
    if (buffs == null)
      return;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs)
    {
      int num;
      BuffUnit buffUnit1;
      keyValuePair.Deconstruct(out num, out buffUnit1);
      BuffUnit buffUnit2 = buffUnit1;
      if (buffUnit2 != null && !((buffUnit2.BuffFlag & (InfinityFlags<BuffFlag>) BuffFlag.TransformationState) == 0))
        intList.Add(buffUnit2.ExcelID);
    }
    for (int index = 0; index < intList.Count; ++index)
      Singleton<BuffManager>.instance.BuffBeRemoved((IBuffTarget) this, intList[index]);
  }
}
