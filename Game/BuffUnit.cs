// Decompiled with JetBrains decompiler
// Type: BuffUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Mathematics;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class BuffUnit : DataUnit, IPassOnDynamicParams, ISnapShootUnit
{
  private bool hasRegisterEvents;
  private BuffEventArgsHelper m_EventArgs;
  private static readonly Dictionary<int, Action<BuffUnit>> _cachedEventActions = new Dictionary<int, Action<BuffUnit>>();
  private Dictionary<int, bool> dic;
  private BuffSht _buffSht;
  public SharedParams[] SaveData;
  private Dictionary<BuffTriggerEventType, Stack<IEventTriggerCache>> m_EventArgsStack;
  private BuffStatus m_BuffStatus;
  private IBuffTarget _targetValue;
  private int _buffLayer;
  private bool isLayerDirty;
  private BuffEventTriggerBase _eventTriggerBase;
  public BuffUnit.BuffRefreshFlag AttrDirty;
  private LazyValue<Dictionary<int, float>> m_BuffAddAttrConfig;
  private Dictionary<int, float> m_BuffAddAttr;
  private LazyValue<Dictionary<int, float>> m_BuffMultAttrConfig;
  private Dictionary<int, float> m_BuffMultAttr;
  private LazyValue<Dictionary<int, float>> m_BuffMulAddAttrConfig;
  private Dictionary<int, float> m_BuffMulAddAttr;
  private LazyValue<Dictionary<int, float>> m_BuffMulMulAttrConfig;
  private Dictionary<int, float> m_BuffMulMulAttr;
  private int _intervalTimer;
  public int EffectNumber = int.MaxValue;
  private int m_ElapsedTime;
  private int? _totalDurationTime;
  private int _maxStack = -1;
  private static Dictionary<TPSData.BuffFlag, StateFlag> CONST_BUFFFLAG_STATEFLAG = new Dictionary<TPSData.BuffFlag, StateFlag>()
  {
    {
      TPSData.BuffFlag.DontBeAdsorption,
      StateFlag.DontBeAdsorption
    },
    {
      TPSData.BuffFlag.DontBeBeatBack,
      StateFlag.DontBeBeatBack
    },
    {
      TPSData.BuffFlag.Resurgence,
      StateFlag.Resurgence
    },
    {
      TPSData.BuffFlag.Frozen,
      StateFlag.Frozen
    },
    {
      TPSData.BuffFlag.Invincible,
      StateFlag.Invincible
    },
    {
      TPSData.BuffFlag.DontAutoFire,
      StateFlag.DontAutoFire
    },
    {
      TPSData.BuffFlag.Glide,
      StateFlag.Glide
    },
    {
      TPSData.BuffFlag.InfiniteBullet,
      StateFlag.InfiniteBullet
    },
    {
      TPSData.BuffFlag.Invisible,
      StateFlag.BInvisible
    },
    {
      TPSData.BuffFlag.ImmuneFalt,
      StateFlag.ImmuneFalter
    },
    {
      TPSData.BuffFlag.Stun,
      StateFlag.Stun
    },
    {
      TPSData.BuffFlag.BlockAccuracy,
      StateFlag.BlockAccuracy
    },
    {
      TPSData.BuffFlag.InCar,
      StateFlag.InCar
    },
    {
      TPSData.BuffFlag.Confusion,
      StateFlag.ThreatConfusion
    },
    {
      TPSData.BuffFlag.SynchronousMove,
      StateFlag.SynchronousMove
    },
    {
      TPSData.BuffFlag.SynchronousRot,
      StateFlag.SynchronousRot
    },
    {
      TPSData.BuffFlag.IgnoreFuelAddition,
      StateFlag.IgnoreFuelAddition
    },
    {
      TPSData.BuffFlag.BlockInputCamera,
      StateFlag.BlockInputCamera
    },
    {
      TPSData.BuffFlag.HideHPBar,
      StateFlag.HideHpBar
    },
    {
      TPSData.BuffFlag.Taunted,
      StateFlag.ThreatTaunted
    },
    {
      TPSData.BuffFlag.GasElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.RadiElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.PoisonElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.MagneticElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.EtherElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.VirusElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.IceElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.ElcElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.FireElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.ToxinElem,
      StateFlag.ElemDot
    },
    {
      TPSData.BuffFlag.UnArm,
      StateFlag.UnArm
    },
    {
      TPSData.BuffFlag.SkillSilence,
      StateFlag.SkillSilence
    },
    {
      TPSData.BuffFlag.LockWeakPoint,
      StateFlag.LockWeakPoint
    },
    {
      TPSData.BuffFlag.SkillA4CD0,
      StateFlag.SkillA4Cd0
    },
    {
      TPSData.BuffFlag.Skill_Henshin,
      StateFlag.SkillTransform
    }
  };
  private bool isDot;
  private Dictionary<int, float> _cacheMultAttr;
  private Dictionary<int, float> _cacheAddAttr;
  private HashSet<int> updatedKeys;
  private float intervalTimer;
  private float removeTimer;
  private int intervalExpectRemainingTime;
  private bool isintervalTimer;
  private bool isremoveTimer;
  private static readonly Dictionary<BuffTriggerEventType, HashSet<BuffUnit>> _activeBuffsByEventType = new Dictionary<BuffTriggerEventType, HashSet<BuffUnit>>();
  private static readonly Dictionary<BuffTriggerEventType, bool> _globalEventsRegistered = new Dictionary<BuffTriggerEventType, bool>();
  private readonly HashSet<BuffTriggerEventType> _registeredGlobalEvents = new HashSet<BuffTriggerEventType>();
  private bool _pendingUnregister;
  private bool wasAdd;

  static BuffUnit()
  {
    for (int key = 0; key < BuffEventTriggerBase.SubTriggerCount; ++key)
    {
      int eventIndex = key;
      BuffUnit._cachedEventActions[key] = (Action<BuffUnit>) (buffUnit => buffUnit.TriggerEventListen(eventIndex));
    }
  }

  public BuffSht BuffSht
  {
    get => this._buffSht;
    set
    {
      if (this._buffSht != null)
        return;
      this._intervalTimer = value.IntervalTime < 33 ? 33 : value.IntervalTime;
      this._buffSht = value;
    }
  }

  private void InitEventArgsStack()
  {
    this.m_EventArgsStack = new Dictionary<BuffTriggerEventType, Stack<IEventTriggerCache>>();
  }

  public IBuffTarget Target
  {
    get
    {
      if (this._targetValue == null && !this.isDestroyed)
        LogManager.BCLogError($"BuffID: {this.excelID}, isDestroyed: {this.isDestroyed}, buffStatus: {this.m_BuffStatus}, BuffTarget 为null");
      return this._targetValue;
    }
    set => this._targetValue = value;
  }

  public int buffLayer
  {
    get => this._buffLayer;
    set
    {
      int num = Mathf.Clamp(value, 0, this.MaxStack);
      if (num == this._buffLayer)
        return;
      this._buffLayer = num;
      if (num <= 0 || this._targetValue == null)
        return;
      QuestEvent.BuffLayerChange(this);
      this.isLayerDirty = true;
    }
  }

  public BuffType BuffType
  {
    get
    {
      BuffSht buffSht = this.BuffSht;
      return buffSht == null ? BuffType.Null : buffSht.BuffType;
    }
  }

  public SharedParamsArray SharedDestParamsArray { get; set; }

  public void AddAttrFlag(BuffUnit.BuffRefreshFlag flag) => this.AttrDirty |= flag;

  public bool HasAttrFlag(BuffUnit.BuffRefreshFlag flag) => (this.AttrDirty & flag) != 0;

  public void RemoveAttrFlag(BuffUnit.BuffRefreshFlag flag) => this.AttrDirty &= ~flag;

  public InfinityFlags<TPSData.BuffFlag> BuffFlag { get; private set; }

  public InfinityFlags<TPSData.BuffFlag> BuffImmuneFlag { get; private set; }

  public InfinityFlags<TPSData.BuffFlag> BuffRemoveFlag { get; private set; }

  public TPSData.BuffTag[] BuffTag { get; private set; }

  public TPSData.BuffTag[] BuffImmuneTag { get; private set; }

  public int IntervalTimer
  {
    get => this._intervalTimer;
    set
    {
      int intervalTimer = this.IntervalTimer;
      this._intervalTimer = value < 33 ? 33 : value;
      if (this.IntervalTimer == intervalTimer)
        return;
      this.RefreshIntervalTimer();
    }
  }

  public void ResetIntervalTimer()
  {
    if (this.isDestroyed)
      return;
    this.IntervalTimer = this.BuffSht.IntervalTime;
  }

  public int TotalDurationTime
  {
    get
    {
      if (this._totalDurationTime.HasValue)
        return this._totalDurationTime.Value;
      if (this.BuffSht != null)
        return this.BuffSht.Duration;
      Debug.LogError((object) $"获取Buff持续时间为null: {this.excelID}");
      return 0;
    }
    set
    {
      int num1 = this.TotalDurationTime - this.m_ElapsedTime;
      if (this.TotalDurationTime == -1)
        num1 = -1;
      this._totalDurationTime = new int?(value < 0 ? -1 : value);
      int num2 = this.TotalDurationTime - this.m_ElapsedTime;
      if (this.TotalDurationTime == -1)
        num2 = -1;
      if (num2 != num1)
        this.ResetDelayRemoveTimer();
      BeUnit beUnit = this.Target.GetBeUnit();
      if (beUnit == null)
        return;
      Singleton<BuffManager>.instance.DispatchBuffEvent((IBuffTarget) beUnit, BuffFlagEnum.ResetTimerFlag, this);
    }
  }

  public float RemainDurationTime => this.removeTimer;

  public int TagLevel
  {
    get
    {
      BuffSht buffSht = this.BuffSht;
      return buffSht == null ? 0 : buffSht.TagLevel;
    }
  }

  public StateType BuffState
  {
    get
    {
      BuffSht buffSht = this.BuffSht;
      return buffSht == null ? StateType.Null : buffSht.ModifyState;
    }
  }

  public int MaxStack
  {
    get => this._maxStack == -1 ? this.BuffSht.MaxStack : this._maxStack;
    set => this._maxStack = value;
  }

  public bool CanStack => this.MaxStack > 0 && this.buffLayer < this.MaxStack;

  public override void OnInit()
  {
    foreach (TPSData.BuffFlag buffFlag in this.BuffSht.BuffFlag)
      this.BuffFlag |= (InfinityFlags<TPSData.BuffFlag>) buffFlag;
    foreach (TPSData.BuffFlag buffFlag in this.BuffSht.BuffImmuneFlag)
      this.BuffImmuneFlag |= (InfinityFlags<TPSData.BuffFlag>) buffFlag;
    this.BuffTag = this.BuffSht.BuffTag;
    this.BuffImmuneTag = this.BuffSht.BuffImmuneTag;
    if (this.Target.ImmuneBuff(this))
    {
      this.Target.BuffTargetView.ShowImmune(this.excelID);
    }
    else
    {
      this.Target.MergeImmuneFlag(this);
      this.Target.MergeImmuneTag(this);
      this.AddBuffFlagTag();
      this.isDot = false;
      foreach (TPSData.BuffFlag buffFlag in this.BuffSht.BuffRemoveFlag)
        this.BuffRemoveFlag |= (InfinityFlags<TPSData.BuffFlag>) buffFlag;
      if (this.BuffRemoveFlag != (InfinityFlags<TPSData.BuffFlag>) TPSData.BuffFlag.Null)
        this.Target.RemoveBuffByTag(this);
      for (int index = 0; index < GameConfigUtilities.ELMTBUFF.Length; ++index)
      {
        if (GameConfigUtilities.ELMTBUFF[index] == this.ExcelID)
        {
          this.isDot = true;
          break;
        }
      }
      for (int index = 0; index < GameConfigUtilities.AfkTowerELMTBUFF.Length; ++index)
      {
        if (GameConfigUtilities.AfkTowerELMTBUFF[index] == this.ExcelID)
        {
          this.isDot = true;
          break;
        }
      }
      base.OnInit();
    }
  }

  public override void OnCreate()
  {
    base.OnCreate();
    this.InitComponentData();
    this.m_BuffAddAttrConfig = new LazyValue<Dictionary<int, float>>(new LazyValue<Dictionary<int, float>>.InitializerDelegate(this.LoadBuffAddAttr));
    this.m_BuffMultAttrConfig = new LazyValue<Dictionary<int, float>>(new LazyValue<Dictionary<int, float>>.InitializerDelegate(this.LoadBuffMultAttr));
    if (this.m_BuffAddAttrConfig.Value.Count > 0)
      this.AddAttrFlag(BuffUnit.BuffRefreshFlag.加法);
    if (this.m_BuffMultAttrConfig.Value.Count <= 0)
      return;
    this.AddAttrFlag(BuffUnit.BuffRefreshFlag.加乘);
  }

  public void OnBuffCreate()
  {
    if (this.isDestroyed)
      return;
    this.AddStatus(BuffStatus.Create);
    this.TriggerEvent(BuffTriggerType.BuffCreat);
    this.RemoveStatus(BuffStatus.Create);
    if (this.isDestroyed)
      return;
    this.AddStatus(BuffStatus.Awake);
    this.TriggerEvent(BuffTriggerType.BuffAwake);
    this.RemoveStatus(BuffStatus.Awake);
  }

  public void OnBuffStart()
  {
    if (this.isDestroyed)
      return;
    this.AddStatus(BuffStatus.Start);
    this.TriggerEvent(BuffTriggerType.BuffStart);
    if (this.isDestroyed)
    {
      this.RemoveStatus(BuffStatus.Start);
    }
    else
    {
      this.RefreshIntervalTimer();
      this.ResetDelayRemoveTimer(true);
      this.RemoveStatus(BuffStatus.Start);
    }
  }

  public void OnBuffRefresh()
  {
    if (this.isDestroyed)
      return;
    this.TriggerEvent(BuffTriggerType.BuffRefresh);
    if (this.isDestroyed || !this.IsInStatus(BuffStatus.Refresh) || this._buffSht.AddNoTRefreshDuration)
      return;
    this.ResetIntervalExpectRemainingTime();
    this.ResetDelayRemoveTimer(true);
  }

  public override void OnDestroy()
  {
    if (this.isDestroyed)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BaseUnit, int, int>("OnDestroyEntityEffect", (BaseUnit) this, 0, int.MaxValue);
    this.RemoveBuffFlagTag();
    this._buffSht = (BuffSht) null;
    if (!this._pendingUnregister)
      this.DelayDestroy();
    this.SharedDestParamsArray?.Recycle();
    this.SharedDestParamsArray = (SharedParamsArray) null;
    Singleton<BuffManager>.GetInstance().Release(this._eventTriggerBase);
    Singleton<ContextManager>.GetInstance().ReleaseContextData((BaseUnit) this);
    this._eventTriggerBase = (BuffEventTriggerBase) null;
    IDictionaryPool<int, float>.Release(this.m_BuffAddAttr);
    this.m_BuffAddAttr = (Dictionary<int, float>) null;
    IDictionaryPool<int, float>.Release(this.m_BuffMultAttr);
    this.m_BuffMultAttr = (Dictionary<int, float>) null;
    IDictionaryPool<int, float>.Release(this.m_BuffMulAddAttr);
    this.m_BuffMulAddAttr = (Dictionary<int, float>) null;
    IDictionaryPool<int, float>.Release(this.m_BuffMulMulAttr);
    this.m_BuffMulMulAttr = (Dictionary<int, float>) null;
    this.OnRecycle();
    this.m_BuffAddAttrConfig = (LazyValue<Dictionary<int, float>>) null;
    this.m_BuffMultAttrConfig = (LazyValue<Dictionary<int, float>>) null;
    this.m_BuffMulAddAttrConfig = (LazyValue<Dictionary<int, float>>) null;
    this.m_BuffMulMulAttrConfig = (LazyValue<Dictionary<int, float>>) null;
    Singleton<BuffManager>.GetInstance().AddPendingReleaseParams(this.UID);
    if (this.m_EventArgsStack != null)
    {
      foreach (Stack<IEventTriggerCache> stack in this.m_EventArgsStack.Values)
      {
        if (stack != null)
          IStackPool<IEventTriggerCache>.Release(stack);
      }
      this.m_EventArgsStack.Clear();
    }
    base.OnDestroy();
  }

  private void DelayDestroy() => this.Target = (IBuffTarget) null;

  public bool IsInStatus(BuffStatus status) => (this.m_BuffStatus & status) != 0;

  public void AddStatus(BuffStatus status) => this.m_BuffStatus |= status;

  public void RemoveStatus(BuffStatus status) => this.m_BuffStatus &= ~status;

  private void InitComponentData()
  {
    this._eventTriggerBase = BuffEventTriggerBase.Acquire();
    this.UpdatePhysicFlag(this);
  }

  public void UpdatePhysicFlag(BuffUnit beUnit)
  {
    EventTriggerBase buffHelper = DataHelper.GetBuffHelper(beUnit.ExcelID);
    FastList<CondAndComp> fastList;
    if (buffHelper == null || buffHelper.TriggerDic == null || !buffHelper.TriggerDic.TryGetValue(8, out fastList) || fastList.Count == 0)
      return;
    this.SetUpdateFlag(beUnit, 8);
  }

  public void SetUpdateFlag(BuffUnit beUnit, int triggerType)
  {
    if (triggerType != 8)
      return;
    beUnit.AddStatus(BuffStatus.InterVal);
  }

  private Dictionary<int, float> LoadBuffMultAttr()
  {
    if (this._cacheMultAttr == null)
      this._cacheMultAttr = IDictionaryPool<int, float>.Get();
    else
      this._cacheMultAttr.Clear();
    BuffSht buffSht = this.BuffSht;
    if (buffSht != null)
      buffSht.GetBuffMultAttr(this._cacheMultAttr);
    return this._cacheMultAttr;
  }

  private Dictionary<int, float> LoadBuffAddAttr()
  {
    if (this._cacheAddAttr == null)
      this._cacheAddAttr = IDictionaryPool<int, float>.Get();
    else
      this._cacheAddAttr.Clear();
    BuffSht buffSht = this.BuffSht;
    if (buffSht != null)
      buffSht.GetBuffAddAttr(this._cacheAddAttr);
    return this._cacheAddAttr;
  }

  public void OnRecycle()
  {
    if (this._cacheMultAttr != null)
    {
      IDictionaryPool<int, float>.Release(this._cacheMultAttr);
      this._cacheMultAttr = (Dictionary<int, float>) null;
    }
    if (this._cacheAddAttr == null)
      return;
    IDictionaryPool<int, float>.Release(this._cacheAddAttr);
    this._cacheAddAttr = (Dictionary<int, float>) null;
  }

  public void ChangeBuffAttrConfig(
    AttributeType attr,
    BuffUnit.BuffAddAttrType buffAddAttrType,
    float value)
  {
    switch (buffAddAttrType)
    {
      case BuffUnit.BuffAddAttrType.加法:
        float num1;
        this.m_BuffAddAttrConfig.Value.TryGetValue((int) attr, out num1);
        this.m_BuffAddAttrConfig.Value[(int) attr] = value;
        if ((double) Math.Abs(num1 - value) <= 1.4012984643248171E-45)
          break;
        this.AddAttrFlag(BuffUnit.BuffRefreshFlag.加法);
        break;
      case BuffUnit.BuffAddAttrType.加乘:
        float num2;
        this.m_BuffMultAttrConfig.Value.TryGetValue((int) attr, out num2);
        this.m_BuffMultAttrConfig.Value[(int) attr] = value;
        if ((double) Math.Abs(num2 - value) <= 1.4012984643248171E-45)
          break;
        this.AddAttrFlag(BuffUnit.BuffRefreshFlag.加乘);
        break;
      case BuffUnit.BuffAddAttrType.乘区加法:
        if (this.m_BuffMulAddAttrConfig == null)
          this.m_BuffMulAddAttrConfig = new LazyValue<Dictionary<int, float>>((LazyValue<Dictionary<int, float>>.InitializerDelegate) null);
        float num3;
        this.m_BuffMulAddAttrConfig.Value.TryGetValue((int) attr, out num3);
        this.m_BuffMulAddAttrConfig.Value[(int) attr] = value;
        if ((double) Math.Abs(num3 - value) <= 1.4012984643248171E-45)
          break;
        this.AddAttrFlag(BuffUnit.BuffRefreshFlag.乘区加法);
        break;
      case BuffUnit.BuffAddAttrType.乘区乘法:
        if (this.m_BuffMulMulAttrConfig == null)
          this.m_BuffMulMulAttrConfig = new LazyValue<Dictionary<int, float>>((LazyValue<Dictionary<int, float>>.InitializerDelegate) null);
        float num4;
        this.m_BuffMulMulAttrConfig.Value.TryGetValue((int) attr, out num4);
        this.m_BuffMulMulAttrConfig.Value[(int) attr] = 1f + value;
        if ((double) Math.Abs(num4 - (1f + value)) <= 1.4012984643248171E-45)
          break;
        this.AddAttrFlag(BuffUnit.BuffRefreshFlag.乘区乘法);
        break;
    }
  }

  public void RefreshAttrToTarget(bool force = false, bool reverse = false)
  {
    if (force)
      this.AttrDirty = BuffUnit.BuffRefreshFlag.All;
    if (this.AttrDirty == BuffUnit.BuffRefreshFlag.None)
      return;
    this.UpdateBuffAddAttr();
    this.UpdateBuffMultAttr(reverse);
    this.UpdateBuffMultAddAttr(reverse);
    this.UpdateBuffMultMultAttr(reverse);
  }

  private void UpdateBuffMultAttr(bool reverse)
  {
    if (!this.HasAttrFlag(BuffUnit.BuffRefreshFlag.加乘))
      return;
    this.RemoveAttrFlag(BuffUnit.BuffRefreshFlag.加乘);
    if (this.m_BuffMultAttr == null)
      this.m_BuffMultAttr = IDictionaryPool<int, float>.Get();
    if (this.m_BuffMultAttr.Keys.Count == 0 && this.m_BuffMultAttrConfig.Value.Count == 0)
      return;
    this.updatedKeys = IHashSetPool<int>.Get(this.m_BuffMultAttr.Keys.Count);
    this.updatedKeys.UnionWith((IEnumerable<int>) this.m_BuffMultAttrConfig.Value.Keys);
    if (reverse && this.updatedKeys.Count > 1)
    {
      Stack<int> stack = IStackPool<int>.Get();
      foreach (int updatedKey in this.updatedKeys)
        stack.Push(updatedKey);
      this.updatedKeys.Clear();
      while (stack.Count > 0)
        this.updatedKeys.Add(stack.Pop());
      IStackPool<int>.Release(stack);
    }
    foreach (int updatedKey in this.updatedKeys)
    {
      float num1;
      if (!this.m_BuffMultAttr.TryGetValue(updatedKey, out num1))
        num1 = 0.0f;
      float num2;
      if (!this.m_BuffMultAttrConfig.Value.TryGetValue(updatedKey, out num2))
        num2 = 0.0f;
      else
        num2 *= (float) this.buffLayer;
      float num3 = num2 - num1;
      if ((double) num3 != 0.0)
        this.Target?.GetBeUnit().BuffMultValue((AttributeType) updatedKey, num3, false);
      this.m_BuffMultAttr[updatedKey] = num2;
    }
    IHashSetPool<int>.Release(this.updatedKeys);
    this.updatedKeys = (HashSet<int>) null;
  }

  private void UpdateBuffAddAttr()
  {
    if (!this.HasAttrFlag(BuffUnit.BuffRefreshFlag.加法))
      return;
    this.RemoveAttrFlag(BuffUnit.BuffRefreshFlag.加法);
    if (this.m_BuffAddAttr == null)
      this.m_BuffAddAttr = IDictionaryPool<int, float>.Get();
    if ((this.m_BuffAddAttr == null || this.m_BuffAddAttr.Keys.Count == 0) && this.m_BuffAddAttrConfig.Value.Keys.Count == 0)
      return;
    this.updatedKeys = IHashSetPool<int>.Get(this.m_BuffAddAttr.Keys.Count);
    this.updatedKeys.UnionWith((IEnumerable<int>) this.m_BuffAddAttrConfig.Value.Keys);
    foreach (int updatedKey in this.updatedKeys)
    {
      float num1;
      if (!this.m_BuffAddAttr.TryGetValue(updatedKey, out num1))
        num1 = 0.0f;
      float num2;
      if (!this.m_BuffAddAttrConfig.Value.TryGetValue(updatedKey, out num2))
        num2 = 0.0f;
      else
        num2 *= (float) this.buffLayer;
      float num3 = num2 - num1;
      if ((double) num3 != 0.0)
        this.Target?.GetBeUnit().Attr?.BuffAddValue(updatedKey, num3, false);
      this.m_BuffAddAttr[updatedKey] = num2;
    }
    IHashSetPool<int>.Release(this.updatedKeys);
    this.updatedKeys = (HashSet<int>) null;
  }

  private void UpdateBuffMultAddAttr(bool reverse)
  {
    if (!this.HasAttrFlag(BuffUnit.BuffRefreshFlag.乘区加法))
      return;
    this.RemoveAttrFlag(BuffUnit.BuffRefreshFlag.乘区加法);
    if (this.m_BuffMulAddAttrConfig == null)
      return;
    if (this.m_BuffMulAddAttr == null)
      this.m_BuffMulAddAttr = IDictionaryPool<int, float>.Get();
    if (this.m_BuffMulAddAttr.Keys.Count == 0 && this.m_BuffMulAddAttrConfig.Value.Count == 0)
      return;
    this.updatedKeys = IHashSetPool<int>.Get(this.m_BuffMulAddAttr.Keys.Count);
    this.updatedKeys.UnionWith((IEnumerable<int>) this.m_BuffMulAddAttrConfig.Value.Keys);
    if (reverse && this.updatedKeys.Count > 1)
    {
      Stack<int> stack = IStackPool<int>.Get();
      foreach (int updatedKey in this.updatedKeys)
        stack.Push(updatedKey);
      this.updatedKeys.Clear();
      while (stack.Count > 0)
        this.updatedKeys.Add(stack.Pop());
      IStackPool<int>.Release(stack);
    }
    foreach (int updatedKey in this.updatedKeys)
    {
      float num1;
      if (!this.m_BuffMulAddAttr.TryGetValue(updatedKey, out num1))
        num1 = 0.0f;
      float num2;
      if (!this.m_BuffMulAddAttrConfig.Value.TryGetValue(updatedKey, out num2))
        num2 = 0.0f;
      else
        num2 *= (float) this.buffLayer;
      float num3 = num2 - num1;
      if ((double) num3 != 0.0)
        this.Target?.GetBeUnit().BuffMultAddValue((AttributeType) updatedKey, num3, false);
      this.m_BuffMulAddAttr[updatedKey] = num2;
    }
    IHashSetPool<int>.Release(this.updatedKeys);
    this.updatedKeys = (HashSet<int>) null;
  }

  private void UpdateBuffMultMultAttr(bool reverse)
  {
    if (!this.HasAttrFlag(BuffUnit.BuffRefreshFlag.乘区乘法))
      return;
    this.RemoveAttrFlag(BuffUnit.BuffRefreshFlag.乘区乘法);
    if (this.m_BuffMulMulAttrConfig == null)
      return;
    if (this.m_BuffMulMulAttr == null)
      this.m_BuffMulMulAttr = IDictionaryPool<int, float>.Get();
    if (this.m_BuffMulMulAttr.Keys.Count == 0 && this.m_BuffMulMulAttrConfig.Value.Count == 0)
      return;
    this.updatedKeys = IHashSetPool<int>.Get(this.m_BuffMulMulAttr.Keys.Count);
    this.updatedKeys.UnionWith((IEnumerable<int>) this.m_BuffMulMulAttrConfig.Value.Keys);
    if (reverse && this.updatedKeys.Count > 1)
    {
      Stack<int> stack = IStackPool<int>.Get();
      foreach (int updatedKey in this.updatedKeys)
        stack.Push(updatedKey);
      this.updatedKeys.Clear();
      while (stack.Count > 0)
        this.updatedKeys.Add(stack.Pop());
      IStackPool<int>.Release(stack);
    }
    foreach (int updatedKey in this.updatedKeys)
    {
      float num1;
      if (!this.m_BuffMulMulAttr.TryGetValue(updatedKey, out num1))
        num1 = 0.0f;
      float x = this.m_BuffMulMulAttrConfig.Value.TryGetValue(updatedKey, out x) ? (this.buffLayer != 0 ? math.pow(x, (float) this._buffLayer) : 1f) : 1f;
      float num2 = (double) num1 == 0.0 ? x : x * (1f / num1);
      if ((double) num2 != 1.0)
        this.Target?.GetBeUnit().BuffMultMultValue((AttributeType) updatedKey, num2, false);
      this.m_BuffMulMulAttr[updatedKey] = x;
    }
    IHashSetPool<int>.Release(this.updatedKeys);
  }

  private void AddStateByBuffFlag()
  {
    foreach (KeyValuePair<TPSData.BuffFlag, StateFlag> keyValuePair in BuffUnit.CONST_BUFFFLAG_STATEFLAG)
    {
      if ((this.BuffFlag & (InfinityFlags<TPSData.BuffFlag>) keyValuePair.Key) != 0)
        this._targetValue.GetBeUnit().AddBuffTagState(keyValuePair.Value);
    }
  }

  private void RemoveStateByBuffFlag()
  {
    foreach (KeyValuePair<TPSData.BuffFlag, StateFlag> keyValuePair in BuffUnit.CONST_BUFFFLAG_STATEFLAG)
    {
      if ((this.BuffFlag & (InfinityFlags<TPSData.BuffFlag>) keyValuePair.Key) != 0)
        this._targetValue.GetBeUnit().RemoveBuffTagState(keyValuePair.Value);
    }
  }

  private void AddTagToTarget()
  {
    foreach (TPSData.BuffTag buffTag in this.BuffTag)
    {
      if (buffTag != TPSData.BuffTag.Null)
        this._targetValue.GetBeUnit().AddTag(buffTag);
    }
  }

  private void RemoveTagToTarget()
  {
    foreach (TPSData.BuffTag buffTag in this.BuffTag)
    {
      if (buffTag != TPSData.BuffTag.Null)
        this._targetValue.GetBeUnit().RemoveTag(buffTag);
    }
  }

  public override void Update(float timer)
  {
    if (this.isDestroyed || this.isDot && this.Target is SelfUnit target && target != Singleton<CharacterManager>.instance.Character)
      return;
    if (this._buffSht != null && this._buffSht.TimeStretch)
    {
      float num = (float) ( this._targetValue?.GetBeUnit()?.TimeScale ?? 1.0);
      timer *= num;
      timer *= GameGlobalManager.GlobalTimeScale;
    }
    if (this.IsInStatus(BuffStatus.InterVal) && this.isintervalTimer)
    {
      this.intervalExpectRemainingTime -= (int) ((double) timer * 1000.0);
      this.intervalExpectRemainingTime = Mathf.Clamp(this.intervalExpectRemainingTime, -this.IntervalTimer, int.MaxValue);
      this.intervalTimer += (float) (int) ((double) timer * 1000.0);
      if ((double) this.intervalTimer >= (double) this.IntervalTimer && this.intervalExpectRemainingTime >= -this.IntervalTimer)
      {
        this.intervalTimer -= (float) this.IntervalTimer;
        this.TriggerOnInterval();
      }
    }
    if (this.isremoveTimer)
    {
      this.m_ElapsedTime += (int) ((double) timer * 1000.0);
      this.removeTimer -= (float) (int) ((double) timer * 1000.0);
      if ((double) this.removeTimer <= 0.0)
        this.RemoveBuff();
    }
    if (this.isLayerDirty)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>("BuffIDLayerChange", this);
      if (this.ShowBuffUI())
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) this._targetValue, "GameEventHpSliderHUD", this);
      if (this.ShowLuaBuffUI())
        Singleton<BuffManager>.instance.DispatchBuffEvent(this._targetValue, BuffFlagEnum.RefreshLayerFlag, this);
      this.isLayerDirty = false;
    }
    base.Update(timer);
  }

  private void TriggerOnInterval() => this.TriggerEvent(BuffTriggerType.OnInterval);

  private void RemoveBuff()
  {
    if (this._buffSht.SingleLayerRemove)
    {
      Singleton<BuffManager>.GetInstance().BuffDead(this.Target, this.excelID, 1);
      if (this.isDestroyed || this._buffSht.RemoveNoTRefreshDuration)
        return;
      this.ResetIntervalExpectRemainingTime();
    }
    else
      Singleton<BuffManager>.GetInstance().BuffDead(this.Target, this.excelID);
  }

  private void RefreshIntervalTimer()
  {
    this.isintervalTimer = false;
    this.ResetIntervalExpectRemainingTime();
    this.intervalTimer = 0.0f;
    this.isintervalTimer = true;
  }

  private void ResetIntervalExpectRemainingTime()
  {
    this.intervalExpectRemainingTime = this.TotalDurationTime == -1 ? int.MaxValue : this.TotalDurationTime;
  }

  public void ResetDelayRemoveTimer(bool resetElapsedTime = false)
  {
    if (resetElapsedTime)
      this.m_ElapsedTime = 0;
    this.isremoveTimer = false;
    if (this.TotalDurationTime == -1)
      return;
    this.removeTimer = (float) Mathf.Max(this.TotalDurationTime - this.m_ElapsedTime, 0);
    this.isremoveTimer = true;
  }

  public void OnBuffRemove() => this.TriggerEvent(BuffTriggerType.BuffRemove);

  public void OnBuffDestroy()
  {
    this.SnapShot?.Recycle();
    this.SnapShot = (BeUnitSnapShot) null;
    this.RemoveBuffFlagTag();
    this.TriggerEvent(BuffTriggerType.BuffDestroy);
    this._eventTriggerBase.OnBuffRemove();
    this.UnRegisterEvents();
    this.OnDestroy();
  }

  public void OnBuffDeadTime() => this.TriggerEvent(BuffTriggerType.BuffDeadTime);

  public void OnBuffBeRemoved() => this.TriggerEvent(BuffTriggerType.RemoveBefore);

  private void TriggerEvent(BuffTriggerType eType)
  {
    if (this.isDestroyed || this._eventTriggerBase == null || !this._eventTriggerBase.TriggerEvent(eType, this) || this.IsInStatus(BuffStatus.Add | BuffStatus.Refresh))
      return;
    this.RefreshAttrToTarget();
  }

  public void TriggerEventListen(int eType)
  {
    if (this.isDestroyed || this._pendingUnregister || this.Target == null || this.Target.GetBeUnit().isDestroyed || this._eventTriggerBase == null || !this._eventTriggerBase.Sub_TriggerEvent((BuffTriggerEventType) eType, this) || this.IsInStatus(BuffStatus.Add | BuffStatus.Refresh))
      return;
    this.RefreshAttrToTarget();
  }

  public void RegisterEvents()
  {
    if (this.hasRegisterEvents)
      return;
    this.m_EventArgs = BuffEventArgsHelper.Acquire();
    if (this._eventTriggerBase == null)
      return;
    this.dic = this._eventTriggerBase.GetBuffSubTriggerEvent(this.excelID);
    if (this.dic == null)
      return;
    foreach (KeyValuePair<int, bool> keyValuePair in this.dic)
    {
      BuffTriggerEventType key1 = (BuffTriggerEventType) keyValuePair.Key;
      int key2 = keyValuePair.Key;
      Action<BuffUnit> action1;
      if (BuffEventTriggerBase._eventRegistrars.TryGetValue(key1, out action1))
      {
        action1(this);
      }
      else
      {
        Action<BuffUnit> action2;
        if (BuffEventTriggerBase._globalEventRegistrars.TryGetValue(key1, out action2))
          action2(this);
        else
          LogManager.LogError($"未找到事件类型 {key2} 的注册器");
      }
    }
    this.hasRegisterEvents = true;
  }

  public void RegisterGlobalEvent(BuffTriggerEventType eventType)
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!BuffUnit._activeBuffsByEventType.TryGetValue(eventType, out buffUnitSet))
    {
      buffUnitSet = new HashSet<BuffUnit>();
      BuffUnit._activeBuffsByEventType[eventType] = buffUnitSet;
    }
    if (!buffUnitSet.Add(this))
      return;
    this._registeredGlobalEvents.Add(eventType);
    if (CollectionExtensions.GetValueOrDefault<BuffTriggerEventType, bool>((IReadOnlyDictionary<BuffTriggerEventType, bool>) BuffUnit._globalEventsRegistered, eventType, false))
      return;
    BuffUnit.RegisterGlobalEventHandler(eventType);
    BuffUnit._globalEventsRegistered[eventType] = true;
  }

  private void UnregisterGlobalEvent(BuffTriggerEventType eventType)
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!this._registeredGlobalEvents.Contains(eventType) || !BuffUnit._activeBuffsByEventType.TryGetValue(eventType, out buffUnitSet) || !buffUnitSet.Remove(this))
      return;
    this._registeredGlobalEvents.Remove(eventType);
    if (buffUnitSet.Count != 0 || !CollectionExtensions.GetValueOrDefault<BuffTriggerEventType, bool>((IReadOnlyDictionary<BuffTriggerEventType, bool>) BuffUnit._globalEventsRegistered, eventType, false))
      return;
    BuffUnit.UnregisterGlobalEventHandler(eventType);
    BuffUnit._globalEventsRegistered[eventType] = false;
    BuffUnit._activeBuffsByEventType.Remove(eventType);
  }

  private static void RegisterGlobalEventHandler(BuffTriggerEventType eventType)
  {
    if ((uint) eventType <= 86U)
    {
      if (eventType != BuffTriggerEventType.OnAlliedUnitCreate)
      {
        if (eventType != BuffTriggerEventType.OnGameGlobalTimeScale)
          return;
        Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(BuffUnit.OnGlobalGameGlobalTimeScale));
      }
      else
        Opsive.Shared.Events.EventHandler.RegisterEvent<AlliedUnit>("OnAlliedUnitCreate", new Action<AlliedUnit>(BuffUnit.OnGlobalAlliedUnitCreate));
    }
    else if (eventType != BuffTriggerEventType.FightEnd)
    {
      if (eventType != BuffTriggerEventType.GameFight)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent("GameStart", new Action(BuffUnit.OnGlobalGameStart));
    }
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(BuffUnit.OnGlobalGameStateChange));
  }

  private static void UnregisterGlobalEventHandler(BuffTriggerEventType eventType)
  {
    if ((uint) eventType <= 86U)
    {
      if (eventType != BuffTriggerEventType.OnAlliedUnitCreate)
      {
        if (eventType != BuffTriggerEventType.OnGameGlobalTimeScale)
          return;
        Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(BuffUnit.OnGlobalGameGlobalTimeScale));
      }
      else
        Opsive.Shared.Events.EventHandler.UnregisterEvent<AlliedUnit>("OnAlliedUnitCreate", new Action<AlliedUnit>(BuffUnit.OnGlobalAlliedUnitCreate));
    }
    else if (eventType != BuffTriggerEventType.FightEnd)
    {
      if (eventType != BuffTriggerEventType.GameFight)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent("GameStart", new Action(BuffUnit.OnGlobalGameStart));
    }
    else
      Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(BuffUnit.OnGlobalGameStateChange));
  }

  private static void OnGlobalAlliedUnitCreate(AlliedUnit alliedUnit)
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!BuffUnit._activeBuffsByEventType.TryGetValue(BuffTriggerEventType.OnAlliedUnitCreate, out buffUnitSet))
      return;
    foreach (BuffUnit buffUnit in buffUnitSet)
    {
      if (buffUnit != null && !buffUnit.isDestroyed)
        buffUnit.OnAlliedUnitCreate(alliedUnit);
    }
  }

  private static void OnGlobalGameGlobalTimeScale()
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!BuffUnit._activeBuffsByEventType.TryGetValue(BuffTriggerEventType.OnGameGlobalTimeScale, out buffUnitSet))
      return;
    foreach (BuffUnit buffUnit in buffUnitSet)
    {
      if (buffUnit != null && !buffUnit.isDestroyed)
        buffUnit.OnGameGlobalTimeScale();
    }
  }

  private static void OnGlobalGameStateChange(GameState gameState)
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!BuffUnit._activeBuffsByEventType.TryGetValue(BuffTriggerEventType.FightEnd, out buffUnitSet))
      return;
    foreach (BuffUnit buffUnit in buffUnitSet)
    {
      if (buffUnit != null && !buffUnit.isDestroyed)
        buffUnit.OnGameStateChange(gameState);
    }
  }

  public static void OnGlobalGameStart()
  {
    HashSet<BuffUnit> buffUnitSet;
    if (!BuffUnit._activeBuffsByEventType.TryGetValue(BuffTriggerEventType.GameFight, out buffUnitSet))
      return;
    foreach (BuffUnit buffUnit in buffUnitSet)
    {
      if (buffUnit != null && !buffUnit.isDestroyed)
        buffUnit.OnGameStateChange();
    }
  }

  private void UnRegisterEvents()
  {
    if (!this.hasRegisterEvents)
      return;
    foreach (BuffTriggerEventType eventType in this._registeredGlobalEvents.ToList<BuffTriggerEventType>())
      this.UnregisterGlobalEvent(eventType);
    this.hasRegisterEvents = false;
    if (this.Target == null || this.Target.GetBeUnit().IsDead)
    {
      this._pendingUnregister = true;
      Singleton<BuffManager>.GetInstance().AddPendingUnregisterBuff(this);
    }
    else
      this.DoUnregisterEvents();
  }

  public void UnregisterEventsOnDead()
  {
    this.DoUnregisterEvents();
    this.DelayDestroy();
  }

  private void DoUnregisterEvents()
  {
    if (this.dic == null)
      return;
    foreach (KeyValuePair<int, bool> keyValuePair in this.dic)
    {
      BuffTriggerEventType key = (BuffTriggerEventType) keyValuePair.Key;
      Action<BuffUnit> action1;
      if (BuffEventTriggerBase._eventUnregistrars.TryGetValue(key, out action1))
      {
        action1(this);
      }
      else
      {
        Action<BuffUnit> action2;
        if (BuffEventTriggerBase._globalEventUnregistrars.TryGetValue(key, out action2))
          action2(this);
        else
          LogManager.LogError($"未找到事件类型 {key} 的注销器");
      }
    }
    this.dic = (Dictionary<int, bool>) null;
    this.m_EventArgs?.Release();
    this.m_EventArgs = (BuffEventArgsHelper) null;
  }

  public bool TryGetEventArg<T>(BuffTriggerEventType eventType, out T value) where T : IEventTriggerCache
  {
    Stack<IEventTriggerCache> eventTriggerCacheStack;
    if (this.m_EventArgsStack != null && this.m_EventArgsStack.TryGetValue(eventType, out eventTriggerCacheStack) && eventTriggerCacheStack.Count > 0)
    {
      IEventTriggerCache eventTriggerCache = eventTriggerCacheStack.Peek();
      value = (T) eventTriggerCache;
      return true;
    }
    if (this.m_EventArgs == null)
    {
      value = default (T);
      return false;
    }
    IEventTriggerCache args;
    if (this.m_EventArgs.TryGetValue(eventType, out args))
    {
      value = (T) args;
      return true;
    }
    value = default (T);
    return false;
  }

  public void OnHitOtherEventFunc(DamageProcessInfo damageProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHitOther, (IEventTriggerCache) new EventParams.DamageInfoCache(damageProcessInfo));
    this.TriggerEventListen(1);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHitOther);
  }

  public void OnHitOtherAfterEventFunc(DamageProcessInfo damageProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHitOtherAfter, (IEventTriggerCache) new EventParams.DamageInfoCache(damageProcessInfo));
    this.TriggerEventListen(24);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHitOtherAfter);
  }

  public void OnHitOtherBeforeEventFunc(DamageProcessInfo damageProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHitOtherBefore, (IEventTriggerCache) new EventParams.DamageInfoCache(damageProcessInfo));
    this.TriggerEventListen(40);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHitOtherBefore);
  }

  public void OnHitEventFunc(DamageProcessInfo damageProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHit, (IEventTriggerCache) new EventParams.DamageInfoCache(damageProcessInfo));
    this.TriggerEventListen(10);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHit);
  }

  public void OnHitAfterEventFunc(DamageProcessInfo damageProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHitAfter, (IEventTriggerCache) new EventParams.DamageInfoCache(damageProcessInfo));
    this.TriggerEventListen(25);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHitAfter);
  }

  public void CalculateDamageBeforeEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.CalculateGiveDamageBefore, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(53);
    this.m_EventArgs?.Remove(BuffTriggerEventType.CalculateGiveDamageBefore);
  }

  public void CalculateBeDamageBeforeEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.CalculateBeGiveDamageBefore, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(54);
    this.m_EventArgs?.Remove(BuffTriggerEventType.CalculateBeGiveDamageBefore);
  }

  public void CalculateDamageAfterEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.CalculateGiveDamageAfter, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(55);
    this.m_EventArgs?.Remove(BuffTriggerEventType.CalculateGiveDamageAfter);
  }

  public void CalculateBeDamageAfterEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.CalculateBeGiveDamageAfter, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(56);
    this.m_EventArgs?.Remove(BuffTriggerEventType.CalculateBeGiveDamageAfter);
  }

  public void OnKillOtherEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnKillOther, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(2);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnKillOther);
  }

  public void OnKillOtherBeforeEventFunc(DamageProcessInfo dmgProcessInfo)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnKillOtherBefore, (IEventTriggerCache) new EventParams.DamageInfoCache(dmgProcessInfo));
    this.TriggerEventListen(74);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnKillOtherBefore);
  }

  public void OnInteractEventFunc(EntityUnit entity)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnInteract, (IEventTriggerCache) new EventParams.EntityUnitCache(entity));
    this.TriggerEventListen(12);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnInteract);
  }

  public void OnInteractEndEventFunc(EntityUnit entity) => this.TriggerEventListen(76);

  public void OnSkillStartFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillStart, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(13);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillStart);
  }

  public void OnSkillCreateEntityBeforeFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillCreateEntityBefore, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(28);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillCreateEntityBefore);
  }

  public void OnSkillCreateEntityAfterFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillCreateEntityAfter, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(29);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillCreateEntityAfter);
  }

  public void OnSkillStartCoolDownFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillStartCoolDown, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(30);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillStartCoolDown);
  }

  public void OnSkillEndCoolDownFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillEndCoolDown, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(32 /*0x20*/);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillEndCoolDown);
  }

  public void OnSkillCompleteFunc(SkillUnitBase skill)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillComplete, (IEventTriggerCache) new EventParams.SkillUnitCache(skill));
    this.TriggerEventListen(33);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillComplete);
  }

  public void OnSkillEnergyCost(SkillUnitBase skill, float cost)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillEnergyCost, (IEventTriggerCache) new EventParams.SkillUnitCache(skill, cost));
    this.TriggerEventListen(99);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillEnergyCost);
  }

  public void OnCharacterEnterRoomFunc(int roomUID)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnCharacterEnterRoom, (IEventTriggerCache) new EventParams.IntCache(roomUID));
    this.TriggerEventListen(31 /*0x1F*/);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnCharacterEnterRoom);
  }

  public void AfterAddBuffFunc(BuffUnit buff)
  {
    if (this.m_EventArgsStack == null)
      this.InitEventArgsStack();
    Stack<IEventTriggerCache> eventTriggerCacheStack;
    if (!this.m_EventArgsStack.TryGetValue(BuffTriggerEventType.AfterAddBuff, out eventTriggerCacheStack))
    {
      eventTriggerCacheStack = IStackPool<IEventTriggerCache>.Get();
      this.m_EventArgsStack[BuffTriggerEventType.AfterAddBuff] = eventTriggerCacheStack;
    }
    EventParams.BuffUnitCache args = new EventParams.BuffUnitCache(buff);
    eventTriggerCacheStack.Push((IEventTriggerCache) args);
    this.m_EventArgs.Add(BuffTriggerEventType.AfterAddBuff, (IEventTriggerCache) args);
    this.TriggerEventListen(14);
    if (eventTriggerCacheStack.Count > 0)
      eventTriggerCacheStack.Pop();
    this.m_EventArgs?.Remove(BuffTriggerEventType.AfterAddBuff);
    if (buff.BuffType != BuffType.Relic || this.m_EventArgs == null)
      return;
    this.m_EventArgs.Add(BuffTriggerEventType.OnGetRelic, (IEventTriggerCache) new EventParams.IntCache(buff.ExcelID));
    this.TriggerEventListen(8);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnGetRelic);
  }

  public void OnRemoveBuffFunc(BuffUnit buff)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnRemoveBuff, (IEventTriggerCache) new EventParams.BuffUnitCache(buff));
    this.TriggerEventListen(41);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnRemoveBuff);
  }

  public void AfterRemoveBuffFunc(BuffUnit buff)
  {
    if (this.m_EventArgsStack == null)
      this.InitEventArgsStack();
    Stack<IEventTriggerCache> eventTriggerCacheStack;
    if (!this.m_EventArgsStack.TryGetValue(BuffTriggerEventType.AfterRemoveBuff, out eventTriggerCacheStack))
    {
      eventTriggerCacheStack = IStackPool<IEventTriggerCache>.Get();
      this.m_EventArgsStack[BuffTriggerEventType.AfterRemoveBuff] = eventTriggerCacheStack;
    }
    EventParams.BuffUnitCache args = new EventParams.BuffUnitCache(buff);
    eventTriggerCacheStack.Push((IEventTriggerCache) args);
    this.m_EventArgs.Add(BuffTriggerEventType.AfterRemoveBuff, (IEventTriggerCache) args);
    this.TriggerEventListen(15);
    if (eventTriggerCacheStack.Count > 0)
      eventTriggerCacheStack.Pop();
    this.m_EventArgs?.Remove(BuffTriggerEventType.AfterRemoveBuff);
  }

  public void AfterAddBuffOtherFunc(BuffUnit buff)
  {
    if (this.m_EventArgsStack == null)
      this.InitEventArgsStack();
    Stack<IEventTriggerCache> eventTriggerCacheStack;
    if (!this.m_EventArgsStack.TryGetValue(BuffTriggerEventType.AfterAddBuffOther, out eventTriggerCacheStack))
    {
      eventTriggerCacheStack = new Stack<IEventTriggerCache>();
      this.m_EventArgsStack[BuffTriggerEventType.AfterAddBuffOther] = eventTriggerCacheStack;
    }
    EventParams.BuffUnitCache args = new EventParams.BuffUnitCache(buff);
    eventTriggerCacheStack.Push((IEventTriggerCache) args);
    this.m_EventArgs.Add(BuffTriggerEventType.AfterAddBuffOther, (IEventTriggerCache) args);
    this.TriggerEventListen(100);
    if (eventTriggerCacheStack.Count > 0)
      eventTriggerCacheStack.Pop();
    this.m_EventArgs?.Remove(BuffTriggerEventType.AfterAddBuffOther);
  }

  public void OnBeforeCreateEntitiesFunc(
    EntityMetaInfo info,
    EntityComposer composer,
    EntityUnit[] entityUnits)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnBeforeCreateEntities, (IEventTriggerCache) new EventParams.OnBeforeCreateEntities(info, composer, entityUnits));
    this.TriggerEventListen(16 /*0x10*/);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnBeforeCreateEntities);
  }

  public void OnDestroyEntityFunc(EntityUnit unit)
  {
    if (unit == null)
      return;
    this.m_EventArgs.Add(BuffTriggerEventType.OnDestroyEntities, (IEventTriggerCache) new EventParams.EntityUnitCache(unit));
    this.TriggerEventListen(38);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnDestroyEntities);
  }

  public void OnEntityInvalidFunc(EntityUnit unit)
  {
    if (unit == null)
      return;
    this.m_EventArgs.Add(BuffTriggerEventType.OnEntityInvalid, (IEventTriggerCache) new EventParams.EntityUnitCache(unit));
    this.TriggerEventListen(39);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnEntityInvalid);
  }

  public void OnBreakAttachPointFunc(BeAttachPointUnit attachPointUnit)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnBreakAttachPoint, (IEventTriggerCache) new EventParams.AttachPointUnitCache(attachPointUnit));
    this.TriggerEventListen(23);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnBreakAttachPoint);
  }

  public void OnBreakOtherAttachPointFunc(BeAttachPointUnit attachPointUnit)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnBreakOtherAttachPoint, (IEventTriggerCache) new EventParams.AttachPointUnitCache(attachPointUnit));
    this.TriggerEventListen(91);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnBreakOtherAttachPoint);
  }

  public void OnShowOrHideWeaknessEventFunc(BeAttachPointUnit attachPointUnit, bool show)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnShowOrHideAttachPoint, (IEventTriggerCache) new EventParams.OnShowOrHideAttachPoint(attachPointUnit, show));
    this.TriggerEventListen(48 /*0x30*/);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnShowOrHideAttachPoint);
  }

  public void OnBeginReloadFunc(int curCount)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnBeginReload, (IEventTriggerCache) new EventParams.IntCache(curCount));
    this.TriggerEventListen(34);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnBeginReload);
  }

  public void OnReloadingFunc(int curCount)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnReloading, (IEventTriggerCache) new EventParams.IntCache(curCount));
    this.TriggerEventListen(35);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnReloading);
  }

  public void OnReloadCompleteFunc(int curCount)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnReloadComplete, (IEventTriggerCache) new EventParams.IntCache(curCount));
    this.TriggerEventListen(36);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnReloadComplete);
  }

  public void OnAddDotBuffFunc(DotInfo curCount, ElementFlag elementFlag)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.AddDotBuff, (IEventTriggerCache) new EventParams.AddDotBuff(curCount, elementFlag));
    this.TriggerEventListen(101);
    this.m_EventArgs?.Remove(BuffTriggerEventType.AddDotBuff);
  }

  public void OnCharacterLoginBattleImmediately(CharacterUnit chara)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnCharacterLoginBattleImmediately, (IEventTriggerCache) new EventParams.CharacterUnitCache(chara));
    this.TriggerEventListen(58);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnCharacterLoginBattleImmediately);
  }

  public void OnCharacterExitBattleImmediately(CharacterUnit chara)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnCharacterExitBattleImmediately, (IEventTriggerCache) new EventParams.CharacterUnitCache(chara));
    this.TriggerEventListen(90);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnCharacterExitBattleImmediately);
  }

  public void OnSkillN2StartFunc(SkillUnitBase skillUnitBase)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillN2Start, (IEventTriggerCache) new EventParams.SkillUnitCache(skillUnitBase));
    this.TriggerEventListen(44);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillN2Start);
  }

  public void OnSkillN2UpdateFunc(SkillUnitBase skillUnitBase)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillN2Update, (IEventTriggerCache) new EventParams.SkillUnitCache(skillUnitBase));
    this.TriggerEventListen(45);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillN2Update);
  }

  public void OnSkillN2StopFunc(SkillUnitBase skillUnitBase)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnSkillN2Stop, (IEventTriggerCache) new EventParams.SkillUnitCache(skillUnitBase));
    this.TriggerEventListen(46);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnSkillN2Stop);
  }

  public void OnHitWeaknessesEventFunc(BeAttachPointUnit attachPointUnit)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnHitAttachPoint, (IEventTriggerCache) new EventParams.AttachPointUnitCache(attachPointUnit));
    this.TriggerEventListen(47);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnHitAttachPoint);
  }

  public void OnCrushOtherShiele(BeUnit beUnit)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.CrushOtherShield, (IEventTriggerCache) new EventParams.BeUnitCache(beUnit));
    this.TriggerEventListen(52);
    this.m_EventArgs?.Remove(BuffTriggerEventType.CrushOtherShield);
  }

  public void OnShieldBeHitFunc() => this.TriggerEventListen(49);

  public void OnShieldBeCrushFunc() => this.TriggerEventListen(50);

  public void OnAllShieldBeHitFunc() => this.TriggerEventListen(102);

  public void OnSelfShieldBeCrushFunc() => this.TriggerEventListen(103);

  public void OnShieldBeRmvFunc() => this.TriggerEventListen(51);

  public void EnterOrExitFightFunc(RoomBase room)
  {
    if (room == null)
      return;
    if (room.curRoomState == RoomState.Fighting)
    {
      this.TriggerEventListen(64 /*0x40*/);
    }
    else
    {
      if ((room.passRoomState & RoomState.Fighting) == RoomState.Null || room.curRoomState == RoomState.FightEnd)
        return;
      this.TriggerEventListen(65);
    }
  }

  public void OnAttrValueChange(int attr, float finaleValue, float changedValue)
  {
    if (this.m_EventArgsStack == null)
      this.InitEventArgsStack();
    Stack<IEventTriggerCache> eventTriggerCacheStack;
    if (!this.m_EventArgsStack.TryGetValue(BuffTriggerEventType.OnAttrValueChange, out eventTriggerCacheStack))
    {
      eventTriggerCacheStack = new Stack<IEventTriggerCache>();
      this.m_EventArgsStack[BuffTriggerEventType.OnAttrValueChange] = eventTriggerCacheStack;
    }
    EventParams.OnAttrValueChange args = new EventParams.OnAttrValueChange(attr, finaleValue, changedValue);
    eventTriggerCacheStack.Push((IEventTriggerCache) args);
    this.m_EventArgs.Add(BuffTriggerEventType.OnAttrValueChange, (IEventTriggerCache) args);
    this.TriggerEventListen(75);
    if (eventTriggerCacheStack.Count > 0)
      eventTriggerCacheStack.Pop();
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnAttrValueChange);
  }

  public void OnAnimationEvent(int animationType, int eventIndex)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.BuffAnimationEvent, (IEventTriggerCache) new EventParams.AnimationEventArg(animationType, eventIndex));
    this.TriggerEventListen(104);
    this.m_EventArgs?.Remove(BuffTriggerEventType.BuffAnimationEvent);
  }

  public void OnResurrect() => this.TriggerEventListen(94);

  public void OnAlliedUnitCreate(AlliedUnit alliedUnit)
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnAlliedUnitCreate, (IEventTriggerCache) new EventParams.AlliedUnitCache(alliedUnit));
    this.TriggerEventListen(85);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnAlliedUnitCreate);
  }

  public void OnGameGlobalTimeScale()
  {
    this.m_EventArgs.Add(BuffTriggerEventType.OnGameGlobalTimeScale, (IEventTriggerCache) new EventParams.FloatCache(GameGlobalManager.GlobalTimeScale));
    this.TriggerEventListen(86);
    this.m_EventArgs?.Remove(BuffTriggerEventType.OnGameGlobalTimeScale);
  }

  public void OnGameStateChange(GameState state)
  {
    if (!FightDataManager.FightIsEnd())
      return;
    this.TriggerEventListen(93);
  }

  public void OnGameStateChange() => this.TriggerEventListen(95);

  public void SaveTpsData() => this._eventTriggerBase?.RefreshCache();

  private void AddBuffFlagTag()
  {
    this.wasAdd = true;
    this.AddStateByBuffFlag();
    this.AddTagToTarget();
  }

  private void RemoveBuffFlagTag()
  {
    if (!this.wasAdd)
      return;
    this.wasAdd = false;
    this.RemoveStateByBuffFlag();
    this.RemoveTagToTarget();
  }

  public bool ShowLuaBuffUI()
  {
    if (this.BuffSht == null)
      return false;
    return this.BuffSht.Show == 1 || (this.BuffFlag & (InfinityFlags<TPSData.BuffFlag>) TPSData.BuffFlag.Environment) != 0;
  }

  public bool ShowBuffUI() => this.BuffSht != null && this.BuffSht.Show == 1;

  public BeUnitSnapShot SnapShot { get; set; }

  public BeUnit GetOwner => this.OriginalCreator;

  public int GetExcelID => this.excelID;

  public enum BuffAddAttrType
  {
    加法,
    加乘,
    乘区加法,
    乘区乘法,
  }

  [Flags]
  public enum BuffRefreshFlag
  {
    None = 0,
    加法 = 1,
    加乘 = 2,
    乘区加法 = 4,
    乘区乘法 = 8,
    All = 乘区乘法 | 乘区加法 | 加乘 | 加法, // 0x0000000F
  }
}
