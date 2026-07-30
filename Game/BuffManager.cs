// Decompiled with JetBrains decompiler
// Type: BuffManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPS.Spawner;
using TPSData;
using UniRx.Async;
using Unity.Profiling;
using UnityEngine;
using XLua;

#nullable disable
public class BuffManager : BaseUnitManager<BuffUnit, BuffManager>
{
  private bool _isProcessingParamsRelease;
  private int _paramsReleaseThreshold = 5;
  private readonly Dictionary<IBuffTarget, Dictionary<int, BuffUnit>> m_BuffDict = new Dictionary<IBuffTarget, Dictionary<int, BuffUnit>>();
  private readonly Dictionary<int, HashSet<IBuffTarget>> m_TargetLookup = new Dictionary<int, HashSet<IBuffTarget>>();
  public List<BuffManager.KeepBuffData> m_KeepBuffsFromChapter;
  private Queue<BuffEventTriggerBase> _helperGroup;
  private readonly Queue<BuffUnit> _pendingUnregisterBuffs = new Queue<BuffUnit>();
  private readonly Queue<int> _pendingReleaseParams = new Queue<int>();
  private bool _isProcessingUnregisters;
  private readonly int _baseProcessCountPerFrame = 10;
  private float _lastFrameTime;
  private float _lastParamsReleaseTime;
  private int _currentThreshold;
  private const float TARGET_FRAME_TIME = 0.016f;
  private const float ADJUSTMENT_RATE = 0.5f;
  private Action<int> _releaseParamsAction;
  private Action<BuffUnit> _unregisterBuffAction;
  private Action<BuffEventTriggerBase> _releaseHelperAction;
  private Action _adjustHelperThresholdAction;
  private Action _adjustParamsThresholdAction;
  private Action _adjustPendingThresholdAction;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("BuffManagerLateUpdate");
  private int _helperReleaseThreshold = 5;
  private float _lastHelperReleaseTime;
  private const float HELPER_RELEASE_INTERVAL = 0.1f;
  private bool _isProcessingHelpers;
  private static readonly Dictionary<int, int> rarePoolDic = new Dictionary<int, int>()
  {
    {
      1,
      55100153
    },
    {
      2,
      55100154
    },
    {
      3,
      55100155
    }
  };

  public List<int> shopRelicList { private set; get; }

  public List<int> roomRelicList { private set; get; }

  public override void Init()
  {
    base.Init();
    if (this._helperGroup == null)
      this._helperGroup = new Queue<BuffEventTriggerBase>();
    this.DataBaseGroup = new ScriptableObjectGroup<int, DDataBase>();
    this.DataBaseGroup.Init(new ScriptableObjectGroup<int, DDataBase>.LoadDataSync(this.SyncLoadBuffData), new ScriptableObjectGroup<int, DDataBase>.LoadDataAsync(this.ASyncLoadBuffData));
    this._currentThreshold = this._baseProcessCountPerFrame;
    this._paramsReleaseThreshold = this._baseProcessCountPerFrame / 2;
    this._releaseParamsAction = new Action<int>(DynamicParamsPool.ReleaseEntityParams);
    this._unregisterBuffAction = (Action<BuffUnit>) (buff => buff.UnregisterEventsOnDead());
    this._releaseHelperAction = (Action<BuffEventTriggerBase>) (helper => helper.Release());
    this._adjustHelperThresholdAction = new Action(this.AdjustHelperReleaseThreshold);
    this._adjustParamsThresholdAction = new Action(this.AdjustParamsReleaseThreshold);
    this._adjustPendingThresholdAction = new Action(this.AdjustPendingThreshold);
  }

  public override void OnEnter()
  {
    this.shopRelicList = new List<int>();
    this.roomRelicList = new List<int>();
    this.m_KeepBuffsFromChapter = new List<BuffManager.KeepBuffData>();
    this.m_DestroyUnit = new List<int>();
    base.OnEnter();
  }

  protected override void OnExit()
  {
    this.m_BuffDict?.Clear();
    this.m_TargetLookup?.Clear();
    this.ClearHelperGroup();
    this.ClearAllPendingBuffs();
    base.OnExit();
  }

  public void AddPendingReleaseParams(int uid) => this._pendingReleaseParams.Enqueue(uid);

  public void Release(BuffEventTriggerBase @base) => this._helperGroup.Enqueue(@base);

  private void ClearHelperGroup()
  {
    if (this._helperGroup == null)
      return;
    foreach (BuffEventTriggerBase eventTriggerBase in this._helperGroup)
      eventTriggerBase?.Release();
    this._helperGroup.Clear();
  }

  private BuffUnit CreateBuff(
    BuffSht buffSht,
    IBuffTarget target,
    BaseUnit lastUnit,
    ContextType context,
    BeUnit originalCreator = null,
    bool forceUpdateSnapShot = false,
    CallBack<BuffUnit> callBack = null)
  {
    BuffUnit buff = this.Create<BuffUnit>(buffSht.ID);
    buff.BuffSht = buffSht;
    buff.Target = target;
    if (originalCreator != null)
      buff.OriginalCreator = originalCreator;
    else
      buff.OriginalCreator = lastUnit?.OriginalCreator ?? (BeUnit) Singleton<CharacterManager>.instance.Character;
    Singleton<ContextManager>.GetInstance().CreateBuff(context, lastUnit, (BaseUnit) buff);
    BuffManager.SnapMult(lastUnit, (BaseUnit) buff);
    BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) buff, forceUpdateSnapShot);
    buff.OnInit();
    buff.OnCreate();
    if (callBack != null)
      callBack(buff);
    return buff;
  }

  private static void SnapMult(BaseUnit curUnit, BaseUnit nextUnit)
  {
    switch (curUnit)
    {
      case DataUnit dataUnit3:
        switch (nextUnit)
        {
          case DataUnit dataUnit1:
            dataUnit1.Mult.ComMult = dataUnit3.Mult.ComMult;
            dataUnit1.Mult.SkillMult = dataUnit3.Mult.SkillMult;
            return;
          case BeUnit beUnit1:
            beUnit1.ComMult = dataUnit3.Mult.ComMult;
            beUnit1.SkillMult = dataUnit3.Mult.SkillMult;
            return;
          default:
            return;
        }
      case BeUnit beUnit3:
        switch (nextUnit)
        {
          case DataUnit dataUnit2:
            dataUnit2.Mult.ComMult = beUnit3.ComMult;
            dataUnit2.Mult.SkillMult = beUnit3.SkillMult;
            return;
          case BeUnit beUnit2:
            beUnit2.ComMult = beUnit3.ComMult;
            beUnit2.SkillMult = beUnit3.SkillMult;
            return;
          default:
            return;
        }
    }
  }

  public void RepeatedAddBuff(IBuffTarget target, int buffID, int count)
  {
    if (count <= 0)
      return;
    for (int index = 0; index < count; ++index)
      this.AddBuff(target, buffID);
  }

  public void AddBuff(
    IBuffTarget target,
    int buffID,
    int buffStack = 1,
    BaseUnit lastUnit = null,
    ContextType etype = ContextType.NULL,
    SharedParams[] paramsArray = null,
    BeUnit originalCreator = null,
    bool forceUpdateSnapShot = false,
    bool isFromServer = false)
  {
    BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(buffID, typeof (BuffSht));
    if (buffSht == null)
    {
      LogManager.LogError($"找不到 [Buff] 数据 Id:[{buffID}]");
    }
    else
    {
      SharedParamsArray sharedDestParamsArray = SharedParamsArray.NewCopy(paramsArray);
      switch (buffSht.BuffEffect)
      {
        case BuffEffect.Team:
          if (!(target is CharacterUnit characterUnit))
            break;
          if (characterUnit.IsNetworkedPlayer())
          {
            this.InternalAddBuff((IBuffTarget) characterUnit, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, forceUpdateSnapShot, isFromServer);
            break;
          }
          using (IEnumerator<CharacterUnit> enumerator = ((IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit()).GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              CharacterUnit current = enumerator.Current;
              if (current != null && !current.IsDead)
                this.InternalAddBuff((IBuffTarget) current, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, forceUpdateSnapShot, isFromServer);
            }
            break;
          }
        case BuffEffect.TeamUnit:
          if (!(target is TeamUnit))
            break;
          this.InternalAddBuff(target, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, forceUpdateSnapShot, isFromServer);
          break;
        default:
          this.InternalAddBuff(target, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, forceUpdateSnapShot, isFromServer);
          break;
      }
    }
  }

  private int MultiplayerBuffAddOrReport(
    IBuffTarget target,
    int buffID,
    int buffStack,
    BeUnit originalCreator,
    bool isFromServer)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || isFromServer)
      return 0;
    if (buffID == 13121008 && originalCreator != null && originalCreator.IsNetworkedPlayer())
      return 1;
    bool flag1 = buffID == 13121008 && originalCreator != null && originalCreator.IsLocalPlayer();
    if (!(target is EnemyUnit) && !flag1 || originalCreator == null)
      return 0;
    bool flag2 = false;
    bool flag3 = false;
    bool flag4 = false;
    foreach (int num in GameConfigUtilities.ELMTBUFF)
    {
      if (num == buffID)
      {
        flag4 = true;
        break;
      }
    }
    if (flag4 && originalCreator.IsLocalPlayer())
      flag2 = true;
    BuffSht buffSht = Singleton<ExcelDataLoader>.instance.Get<BuffSht>(buffID);
    if ((buffSht != null ? (((IEnumerable<BuffFlag>) buffSht.BuffFlag).Contains<BuffFlag>(BuffFlag.Taunted) ? 1 : 0) : 0) != 0 && originalCreator is PetUnit petUnit && petUnit.OriginalCreator.IsLocalPlayer())
      flag3 = true;
    if (!(flag2 | flag3 | flag1))
      return 0;
    if (target is BeUnit a)
      RoomManagerDemo.DelaySendBuff(Singleton<RoomManagerDemo>.instance.GetNetworkedId(a), buffID, true, buffStack, Singleton<RoomManagerDemo>.instance.GetNetworkedId(originalCreator));
    return 1;
  }

  private void InternalAddBuff(
    IBuffTarget target,
    int buffID,
    int buffStack,
    BaseUnit lastUnit,
    ContextType etype,
    SharedParamsArray sharedDestParamsArray,
    BeUnit originalCreator,
    bool forceUpdateSnapShot = false,
    bool isFromServer = false)
  {
    if (target.IsDead || this.MultiplayerBuffAddOrReport(target, buffID, buffStack, originalCreator, isFromServer) > 0)
      return;
    Dictionary<int, BuffUnit> targetBuffs = this.GetBuffs(target);
    if (targetBuffs == null)
    {
      targetBuffs = new Dictionary<int, BuffUnit>();
      this.m_BuffDict[target] = targetBuffs;
    }
    if (!this.m_TargetLookup.ContainsKey(buffID))
      this.m_TargetLookup[buffID] = new HashSet<IBuffTarget>();
    BuffUnit buffUnit;
    if (targetBuffs.TryGetValue(buffID, out buffUnit))
    {
      if (originalCreator != null)
        buffUnit.OriginalCreator = originalCreator;
      else
        buffUnit.OriginalCreator = lastUnit?.OriginalCreator ?? (BeUnit) Singleton<CharacterManager>.instance.Character;
      if (sharedDestParamsArray != null)
      {
        if (buffUnit.SharedDestParamsArray != null)
        {
          buffUnit.SharedDestParamsArray.Recycle();
          buffUnit.SharedDestParamsArray = (SharedParamsArray) null;
        }
        buffUnit.SharedDestParamsArray = sharedDestParamsArray;
        buffUnit.SharedDestParamsArray.Use();
      }
      target.GetBeUnit().InvokeOnBeforeAddBuffModifier(buffUnit);
      if (target.ImmuneBuff(buffUnit))
      {
        target.BuffTargetView.ShowImmune(buffID);
      }
      else
      {
        buffUnit.AddStatus(BuffStatus.Refresh);
        if (buffUnit.isDestroyed)
          return;
        if (buffUnit.CanStack)
          buffUnit.buffLayer += buffStack;
        buffUnit.OnBuffRefresh();
        if (buffUnit.isDestroyed)
          return;
        target.BuffModifyState();
        buffUnit.RefreshAttrToTarget(true);
        this.DispatchBuffEvent(target, BuffFlagEnum.ResetTimerFlag, buffUnit);
        target.BuffTargetView.ShowRefreshBuff(buffID);
        BuffManager.OnAddBuffAfter(target, buffID, buffUnit);
      }
    }
    else
      this.CreateNewBuff(target, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, targetBuffs, forceUpdateSnapShot, isFromServer);
  }

  private void CreateNewBuff(
    IBuffTarget target,
    int buffID,
    int buffStack,
    BaseUnit lastUnit,
    ContextType etype,
    SharedParamsArray sharedDestParamsArray,
    BeUnit originalCreator,
    Dictionary<int, BuffUnit> targetBuffs,
    bool forceUpdateSnapShot,
    bool isFromServer)
  {
    BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(buffID, typeof (BuffSht));
    if (buffSht == null)
    {
      Debug.LogError((object) $"找不到 [Buff] 数据 Id:[{buffID.ToString()}]");
    }
    else
    {
      if (buffSht.BuffType == BuffType.Debuff)
      {
        BeUnit beUnit = target.GetBeUnit();
        if (beUnit != null && (int) Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f) == 100)
          return;
      }
      this.CreateBuff(buffSht, target, lastUnit, etype, originalCreator, forceUpdateSnapShot, (CallBack<BuffUnit>) (buff =>
      {
        if (targetBuffs.ContainsKey(buffID))
        {
          this.InternalAddBuff(target, buffID, buffStack, lastUnit, etype, sharedDestParamsArray, originalCreator, isFromServer);
        }
        else
        {
          if (buff == null || target == null || target.IsDead || !this.m_TargetLookup.ContainsKey(buffID))
            return;
          if (sharedDestParamsArray != null)
          {
            if (buff.SharedDestParamsArray != null)
            {
              buff.SharedDestParamsArray.Recycle();
              buff.SharedDestParamsArray = (SharedParamsArray) null;
            }
            buff.SharedDestParamsArray = sharedDestParamsArray;
            buff.SharedDestParamsArray.Use();
          }
          BeUnit beUnit = target.GetBeUnit();
          beUnit.InvokeOnBeforeAddBuffModifier(buff);
          if (target.ImmuneBuff(buff))
          {
            target.BuffTargetView.ShowImmune(buffID);
            buff.OnDestroy();
          }
          else
          {
            buff.AddStatus(BuffStatus.Add);
            this.m_TargetLookup[buffID].Add(target);
            targetBuffs[buffID] = buff;
            if (buff.BuffType == BuffType.Debuff)
            {
              float num = Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f);
              buff.TotalDurationTime = (int) ((double) buffSht.Duration * (100.0 - (double) num) / 100.0);
            }
            buff.buffLayer = buffStack;
            buff.OnBuffCreate();
            if (buff.isDestroyed)
              return;
            buff.OnBuffStart();
            if (buff.isDestroyed)
              return;
            buff.OnBuffRefresh();
            if (buff.isDestroyed)
              return;
            target.BuffModifyState();
            buff.RefreshAttrToTarget(true);
            target.BuffTargetView.ShowAddBuff(buffID);
            this.DispatchBuffEvent(target, BuffFlagEnum.AddFlag, buff);
            buff.RegisterEvents();
            buff.RemoveStatus(BuffStatus.Add | BuffStatus.Refresh);
            BuffManager.OnAddBuffAfter(target, buffID, buff);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>("AfterAddNewBuff", buff);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) target, "AfterAddNewBuff", buff);
          }
        }
      }));
    }
  }

  private static void OnAddBuffAfter(IBuffTarget target, int buffID, BuffUnit buff)
  {
    if (!buff.IsInStatus(BuffStatus.BlockAfterAddBuff))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) target, "AfterAddBuff", buff);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>("AfterAddBuff", buff);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) buff.OriginalCreator, "AfterAddBuffOther", buff);
    }
    else
      buff.RemoveStatus(BuffStatus.BlockAfterAddBuff);
    if (buff.BuffType == BuffType.Relic && buff.ShowBuffUI())
      GlobalEvent.DispatchEvent("UIRelicEvent", (object) buffID, (object) buff.buffLayer);
    buff.RegisterEvents();
    buff.RemoveStatus(BuffStatus.Add | BuffStatus.Refresh);
  }

  private void ClearImmuneBuff(IBuffTarget target, BuffFlag immuneFlag)
  {
    Dictionary<int, BuffUnit> dictionary;
    if (immuneFlag == BuffFlag.Null || !this.m_BuffDict.TryGetValue(target, out dictionary))
      return;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in dictionary)
    {
      BuffUnit buffUnit = keyValuePair.Value;
      if ((buffUnit.BuffFlag & (InfinityFlags<BuffFlag>) immuneFlag) != 0)
        intList.Add(buffUnit.ExcelID);
    }
    foreach (int buffID in intList)
      this.RemoveBuff(target, buffID);
  }

  public bool UnitExistBuffFlag(IBuffTarget target, BuffFlag buffFlag)
  {
    Dictionary<int, BuffUnit> dictionary;
    if (this.m_BuffDict == null || this.m_BuffDict.Count <= 0 || !this.m_BuffDict.TryGetValue(target, out dictionary))
      return false;
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in dictionary)
    {
      BuffUnit buffUnit = keyValuePair.Value;
      if (((buffUnit != null ? buffUnit.BuffFlag : new InfinityFlags<BuffFlag>()) & (InfinityFlags<BuffFlag>) buffFlag) != 0)
        return true;
    }
    return false;
  }

  public List<BuffDataUtil> GetAllUIShowBuff(IBuffTarget target)
  {
    Dictionary<int, BuffUnit> dictionary;
    if (!this.m_BuffDict.TryGetValue(target, out dictionary))
      return (List<BuffDataUtil>) null;
    List<BuffDataUtil> allUiShowBuff = new List<BuffDataUtil>();
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in dictionary)
    {
      if (this.ShowBuffUI(keyValuePair.Value) && keyValuePair.Value != null)
        allUiShowBuff.Add(new BuffDataUtil()
        {
          buffFlag = BuffFlagEnum.AddFlag,
          buffUtil = keyValuePair.Value
        });
    }
    return allUiShowBuff;
  }

  public void DispatchBuffEvent(IBuffTarget target, BuffFlagEnum flag, BuffUnit util)
  {
    if (!this.ShowBuffUI(util) || target.GetBeUnit().GetLuaTargetEnum() == LuaBattleTargetEnum.Null)
      return;
    BuffDataUtil buffDataUtil = LuaCSharpBridgeUtil.ResetBuffData(flag, util);
    target.GetBeUnit().DispatchUpdateLuaEvent(LuaDirty.Buff, buffDataUtil);
  }

  private bool ShowBuffUI(BuffUnit unit)
  {
    return unit.BuffSht != null && !unit.IsInStatus(BuffStatus.Create) && unit.ShowLuaBuffUI();
  }

  public bool CanRemoveBuffByTeamType(int buffID)
  {
    BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(buffID, typeof (BuffSht));
    if (buffSht != null)
      return buffSht.BuffEffect == BuffEffect.Timely;
    LogManager.LogError($"找不到 [Buff] 数据 Id:[{buffID}]");
    return false;
  }

  public void RemoveBuff(IBuffTarget target, int buffID, int layer = -1)
  {
    Dictionary<int, BuffUnit> buffDic;
    BuffUnit buffUnit;
    if (!this.m_BuffDict.TryGetValue(target, out buffDic) || !buffDic.TryGetValue(buffID, out buffUnit))
      return;
    buffUnit.AddStatus(BuffStatus.Remove);
    if (layer == -1)
      layer = buffUnit.buffLayer;
    buffUnit.buffLayer -= layer;
    buffUnit.OnBuffRemove();
    buffUnit.RefreshAttrToTarget(true, true);
    if (buffUnit.BuffType == BuffType.Relic && buffUnit.ShowBuffUI())
      GlobalEvent.DispatchEvent("UIRelicEvent", (object) buffID, (object) buffUnit.buffLayer);
    if (buffUnit.buffLayer == 0)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) target, "OnRemoveBuff", buffUnit);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>("OnRemoveBuff", buffUnit);
      this.DispatchBuffEvent(target, BuffFlagEnum.RemoveFlag, buffUnit);
      QuestEvent.BuffLayerChange(buffUnit);
      if (this.ShowBuffUI(buffUnit))
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) target, "GameEventHpSliderHUD", buffUnit);
      QuestEvent.RemoveBuff(buffID, layer);
      target.RemoveImmune(buffUnit);
      buffDic.Remove(buffID);
      target.RecalculateImmune(buffDic);
      HashSet<IBuffTarget> buffTargetSet;
      if (this.m_TargetLookup.TryGetValue(buffID, out buffTargetSet) && buffTargetSet != null)
      {
        // ISSUE: explicit non-virtual call
        buffTargetSet.Remove(target);
      }
      buffUnit.OnBuffDestroy();
    }
    else if (!buffUnit.BuffSht.RemoveNoTRefreshDuration)
      buffUnit.ResetDelayRemoveTimer(true);
    target.BuffModifyState();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BuffUnit>((object) target, "AfterRemoveBuff", buffUnit);
    target.BuffTargetView.ShowRemoveBuff(buffID);
    buffUnit.RemoveStatus(BuffStatus.Remove);
  }

  public void BuffDead(IBuffTarget target, int buffID, int buffLayer = -1)
  {
    Dictionary<int, BuffUnit> dictionary;
    BuffUnit buffUnit;
    if (target == null || !this.m_BuffDict.TryGetValue(target, out dictionary) || !dictionary.TryGetValue(buffID, out buffUnit))
      return;
    buffUnit.OnBuffDeadTime();
    this.RemoveBuff(target, buffID, buffLayer);
  }

  public void BuffBeRemoved(IBuffTarget target, int buffID, int buffLayer = -1)
  {
    Dictionary<int, BuffUnit> dictionary;
    BuffUnit buffUnit;
    if (target == null || !this.m_BuffDict.TryGetValue(target, out dictionary) || !dictionary.TryGetValue(buffID, out buffUnit))
      return;
    buffUnit.OnBuffBeRemoved();
    this.RemoveBuff(target, buffID, buffLayer);
  }

  public void RemoveAllBuff(IBuffTarget target)
  {
    Dictionary<int, BuffUnit> dictionary;
    if (target == null || !this.m_BuffDict.TryGetValue(target, out dictionary))
      return;
    foreach (int buffID in dictionary.Keys.ToList<int>())
      this.RemoveBuff(target, buffID);
    dictionary.Clear();
    this.m_BuffDict.Remove(target);
  }

  public List<BuffUnit> GetAllBuffUnitByBuffID(int buffID)
  {
    if (buffID <= 0)
      return (List<BuffUnit>) null;
    if (this.m_BuffDict == null || this.m_BuffDict.Count <= 0)
      return (List<BuffUnit>) null;
    List<BuffUnit> buffUnitByBuffId = new List<BuffUnit>();
    foreach (KeyValuePair<IBuffTarget, Dictionary<int, BuffUnit>> keyValuePair in this.m_BuffDict)
    {
      if (keyValuePair.Key != null && keyValuePair.Value != null && keyValuePair.Value.Count > 0)
      {
        List<BuffUnit> list = keyValuePair.Value.Where<KeyValuePair<int, BuffUnit>>((Func<KeyValuePair<int, BuffUnit>, bool>) (x => x.Key == buffID && x.Value != null)).Select<KeyValuePair<int, BuffUnit>, BuffUnit>((Func<KeyValuePair<int, BuffUnit>, BuffUnit>) (x => x.Value)).ToList<BuffUnit>();
        if (list.Count > 0)
          buffUnitByBuffId.AddRange((IEnumerable<BuffUnit>) list);
      }
    }
    return buffUnitByBuffId;
  }

  public BuffUnit GetBuff(IBuffTarget target, int buffID)
  {
    BuffUnit buffUnit = (BuffUnit) null;
    Dictionary<int, BuffUnit> buffs = this.GetBuffs(target);
    bool flag = false;
    bool? nullable = buffs?.TryGetValue(buffID, out buffUnit);
    return flag == (nullable ?? default) & nullable.HasValue ? (BuffUnit) null : buffUnit;
  }

  public Dictionary<int, BuffUnit> GetBuffs(IBuffTarget target)
  {
    Dictionary<int, BuffUnit> dictionary;
    return !this.m_BuffDict.TryGetValue(target, out dictionary) ? (Dictionary<int, BuffUnit>) null : dictionary;
  }

  public List<IBuffTarget> GetTargetByBuff(int buffID, int stack = 1)
  {
    HashSet<IBuffTarget> source;
    return !this.m_TargetLookup.TryGetValue(buffID, out source) ? (List<IBuffTarget>) null : source.Where<IBuffTarget>((Func<IBuffTarget, bool>) (target =>
    {
      BuffUnit buff = this.GetBuff(target, buffID);
      return buff != null && buff.buffLayer >= stack;
    })).ToList<IBuffTarget>();
  }

  public List<T> GetTargetByBuff<T>(int buffID, int stack = 1) where T : IBuffTarget
  {
    HashSet<IBuffTarget> buffTargetSet;
    if (!this.m_TargetLookup.TryGetValue(buffID, out buffTargetSet))
      return (List<T>) null;
    List<T> targetByBuff = new List<T>();
    foreach (IBuffTarget target in buffTargetSet)
    {
      if (this.GetBuff(target, buffID).buffLayer >= stack && target is T obj)
        targetByBuff.Add(obj);
    }
    return targetByBuff;
  }

  public void InitRelic()
  {
    this.AddModBuffs();
    this.m_KeepBuffsFromChapter = this.m_KeepBuffsFromChapter ?? new List<BuffManager.KeepBuffData>();
    this.m_KeepBuffsFromChapter.Clear();
  }

  private void AddModBuffs()
  {
    Dictionary<int, Dictionary<int, int>> modBattleBuffsDic = Singleton<LevelManager>.instance.levelModData?.modBattleBuffsDic;
    if (modBattleBuffsDic == null || modBattleBuffsDic.Count <= 0)
      return;
    foreach (KeyValuePair<int, Dictionary<int, int>> keyValuePair1 in modBattleBuffsDic)
    {
      Dictionary<int, int> dictionary = keyValuePair1.Value;
      CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(keyValuePair1.Key, true);
      // ISSUE: explicit non-virtual call
      if (unitByExcelId != null && dictionary != null && (dictionary.Count) > 0)
      {
        foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
          this.AddBuff((IBuffTarget) unitByExcelId, keyValuePair2.Key, originalCreator: (BeUnit) unitByExcelId);
      }
    }
  }

  public List<BuffManager.KeepBuffData> GetRelic(BeUnit beUnit)
  {
    List<BuffManager.KeepBuffData> relic = new List<BuffManager.KeepBuffData>();
    Dictionary<int, BuffUnit> dictionary;
    if (this.m_BuffDict.TryGetValue((IBuffTarget) beUnit, out dictionary))
    {
      foreach (BuffUnit buffUnit in dictionary.Values)
      {
        if (buffUnit.BuffType == BuffType.Relic)
          relic.Add(new BuffManager.KeepBuffData()
          {
            buffID = buffUnit.ExcelID,
            buffLayer = buffUnit.buffLayer
          });
      }
    }
    return relic;
  }

  public List<BuffManager.KeepBuffData> GetCharacterBuffs()
  {
    List<BuffManager.KeepBuffData> characterBuffs = new List<BuffManager.KeepBuffData>();
    Dictionary<int, BuffUnit> dictionary;
    if ((UnityEngine.Object) Singleton<GameGlobalManager>.GetInstance().Character == (UnityEngine.Object) null || !this.m_BuffDict.TryGetValue((IBuffTarget) Singleton<GameGlobalManager>.GetInstance().Character.beUnit, out dictionary))
      return characterBuffs;
    foreach (BuffUnit buffUnit in dictionary.Values)
    {
      if (buffUnit.BuffType == BuffType.Relic)
        characterBuffs.Add(new BuffManager.KeepBuffData()
        {
          buffID = buffUnit.ExcelID,
          buffLayer = buffUnit.buffLayer
        });
    }
    return characterBuffs;
  }

  public List<BuffManager.KeepBuffData> GetNewCardBuffs()
  {
    List<BuffManager.KeepBuffData> newCardBuffs = new List<BuffManager.KeepBuffData>();
    Dictionary<int, BuffUnit> dictionary;
    if ((UnityEngine.Object) Singleton<GameGlobalManager>.GetInstance().Character == (UnityEngine.Object) null || !this.m_BuffDict.TryGetValue((IBuffTarget) Singleton<GameGlobalManager>.GetInstance().Character.beUnit, out dictionary))
      return newCardBuffs;
    foreach (BuffUnit buffUnit in dictionary.Values)
    {
      BuffUnit buff = buffUnit;
      BuffManager.KeepBuffData keepBuffData1;
      if (buff.BuffType == BuffType.Relic)
      {
        if (this.m_KeepBuffsFromChapter.Exists((Predicate<BuffManager.KeepBuffData>) (x => x.buffID == buff.ExcelID)))
        {
          BuffManager.KeepBuffData keepBuffData2 = this.m_KeepBuffsFromChapter.Find((Predicate<BuffManager.KeepBuffData>) (x => x.buffID == buff.ExcelID));
          int num = buff.buffLayer - keepBuffData2.buffLayer;
          if (num > 0)
          {
            List<BuffManager.KeepBuffData> keepBuffDataList = newCardBuffs;
            keepBuffData1 = new BuffManager.KeepBuffData();
            keepBuffData1.buffID = buff.ExcelID;
            keepBuffData1.buffLayer = num;
            BuffManager.KeepBuffData keepBuffData3 = keepBuffData1;
            keepBuffDataList.Add(keepBuffData3);
          }
        }
        else
        {
          List<BuffManager.KeepBuffData> keepBuffDataList = newCardBuffs;
          keepBuffData1 = new BuffManager.KeepBuffData();
          keepBuffData1.buffID = buff.ExcelID;
          keepBuffData1.buffLayer = buff.buffLayer;
          BuffManager.KeepBuffData keepBuffData4 = keepBuffData1;
          keepBuffDataList.Add(keepBuffData4);
        }
      }
    }
    return newCardBuffs;
  }

  protected override void LateUpdate(float timer)
  {
    using (BuffManager.s_PreparePerfMarker.Auto())
    {
      this.CleanData<BuffUnit, BuffManager>();
      base.LateUpdate(timer);
      this.ProcessHelperRelease();
      this.ProcessPendingUnregisters();
      this.ProcessPendingParamsRelease();
    }
  }

  private bool ProcessQueue<T>(
    Queue<T> queue,
    ref bool isProcessing,
    ref int threshold,
    Action<T> processAction,
    Action adjustThresholdAction,
    ref float lastProcessTime,
    float processInterval = 0.0f)
  {
    if (queue.Count == 0 | isProcessing || (double) processInterval > 0.0 && (double) Time.time - (double) lastProcessTime < (double) processInterval)
      return false;
    isProcessing = true;
    lastProcessTime = Time.time;
    if (adjustThresholdAction != null)
      adjustThresholdAction();
    int num1 = Mathf.Min(queue.Count, threshold);
    int num2 = 0;
    try
    {
      while (queue.Count > 0)
      {
        if (num2 < num1)
        {
          T obj = queue.Dequeue();
          if ((object) obj != null)
            processAction(obj);
          ++num2;
        }
        else
          break;
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Error processing queue item: {ex.Message} {ex.StackTrace}");
    }
    finally
    {
      isProcessing = false;
    }
    return true;
  }

  private void ProcessHelperRelease()
  {
    this.ProcessQueue<BuffEventTriggerBase>(this._helperGroup, ref this._isProcessingHelpers, ref this._helperReleaseThreshold, this._releaseHelperAction, this._adjustHelperThresholdAction, ref this._lastHelperReleaseTime, 0.1f);
  }

  private void ProcessPendingUnregisters()
  {
    this.ProcessQueue<BuffUnit>(this._pendingUnregisterBuffs, ref this._isProcessingUnregisters, ref this._currentThreshold, this._unregisterBuffAction, this._adjustPendingThresholdAction, ref this._lastFrameTime);
  }

  private void ProcessPendingParamsRelease()
  {
    this.ProcessQueue<int>(this._pendingReleaseParams, ref this._isProcessingParamsRelease, ref this._paramsReleaseThreshold, this._releaseParamsAction, this._adjustParamsThresholdAction, ref this._lastParamsReleaseTime);
  }

  private void AdjustHelperReleaseThreshold()
  {
    float deltaTime = Time.deltaTime;
    if ((double) deltaTime > 0.019200000911951065)
    {
      this._helperReleaseThreshold = Mathf.Max(1, Mathf.FloorToInt((float) this._helperReleaseThreshold * 0.75f));
    }
    else
    {
      if ((double) deltaTime >= 0.012800000607967377 || this._helperGroup.Count <= this._helperReleaseThreshold * 2)
        return;
      this._helperReleaseThreshold = Mathf.CeilToInt((float) this._helperReleaseThreshold * 1.25f);
    }
  }

  private void AdjustParamsReleaseThreshold()
  {
    float deltaTime = Time.deltaTime;
    if ((double) deltaTime > 0.019200000911951065)
    {
      this._paramsReleaseThreshold = Mathf.Max(1, Mathf.FloorToInt((float) this._paramsReleaseThreshold * 0.75f));
    }
    else
    {
      if ((double) deltaTime >= 0.012800000607967377 || this._pendingReleaseParams.Count <= this._paramsReleaseThreshold)
        return;
      this._paramsReleaseThreshold = Mathf.CeilToInt((float) this._paramsReleaseThreshold * 1.25f);
    }
  }

  private void AdjustPendingThreshold()
  {
    float deltaTime = Time.deltaTime;
    if ((double) this._lastFrameTime > 0.0)
    {
      if ((double) deltaTime > 0.019200000911951065)
        this._currentThreshold = Mathf.Max(1, Mathf.FloorToInt((float) this._currentThreshold * 0.5f));
      else if ((double) deltaTime < 0.012800000607967377 && this._pendingUnregisterBuffs.Count > this._currentThreshold)
        this._currentThreshold = Mathf.CeilToInt((float) this._currentThreshold * 1.5f);
    }
    this._lastFrameTime = deltaTime;
  }

  public void AddPendingUnregisterBuff(BuffUnit buff)
  {
    if (buff == null)
      return;
    this._pendingUnregisterBuffs.Enqueue(buff);
  }

  public void ClearAllPendingBuffs() => this._pendingUnregisterBuffs.Clear();

  public bool CharaRandomGetRelic(out int oldBuffID, out int newBuffID)
  {
    newBuffID = 0;
    oldBuffID = 0;
    List<BuffManager.KeepBuffData> characterBuffs = this.GetCharacterBuffs();
    if (characterBuffs == null || characterBuffs.Count <= 0)
      return false;
    int randomArrayIndex = Util.GetRandomArrayIndex(characterBuffs.Count);
    oldBuffID = characterBuffs[randomArrayIndex].buffID;
    BuffSht buffSht = (BuffSht) Singleton<ExcelDataLoader>.GetInstance().Get(oldBuffID, typeof (BuffSht));
    if (buffSht == null)
    {
      LogManager.LogError($"找不到 [Buff] 数据 Id:[{characterBuffs[randomArrayIndex].buffID.ToString()}]");
      return false;
    }
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(BuffManager.rarePoolDic[buffSht.Rare]);
    Dictionary<int, int> outDic = new Dictionary<int, int>();
    if (poolSht != null)
    {
      RandomPool.PoolToItems<PoolSht>(poolSht, ref outDic);
      if (outDic.Count < 1)
        return false;
      newBuffID = outDic.First<KeyValuePair<int, int>>().Key;
      return true;
    }
    LogManager.LogError($"找不到 [PoolSht] 数据 Id:[{BuffManager.rarePoolDic[buffSht.Rare].ToString()}]");
    return false;
  }

  public void ChangeCharaCard(int oldID, int newID)
  {
    CharacterUnit beUnit = Singleton<GameGlobalManager>.GetInstance().Character.beUnit;
    if (this.m_BuffDict.TryGetValue((IBuffTarget) beUnit, out Dictionary<int, BuffUnit> _))
      this.RemoveBuff((IBuffTarget) beUnit, oldID, 1);
    this.AddBuff((IBuffTarget) beUnit, newID);
  }

  public bool GetCharacterBuff(int buffID, out BuffUnit data)
  {
    data = (BuffUnit) null;
    CharacterUnit beUnit = Singleton<GameGlobalManager>.GetInstance().Character.beUnit;
    return beUnit != null && this.m_BuffDict != null && this.m_BuffDict.ContainsKey((IBuffTarget) beUnit) && this.m_BuffDict[(IBuffTarget) beUnit].TryGetValue(buffID, out data);
  }

  public void AddBuffData(List<int> allBuff, int selectID)
  {
    if (allBuff != null && allBuff.Count > 0)
      return;
    LogManager.LogError("Lua数据发送有问题");
  }

  protected override void Remove(BuffUnit beUnit)
  {
    if (beUnit == null || beUnit.isDestroyed)
      return;
    beUnit.OnBuffDestroy();
    this.RemoveUnit(beUnit);
  }

  public DBuffData GetData(int excelID) => (DBuffData) this.DataBaseGroup.GetData(excelID);

  private async UniTask<DDataBase> ASyncLoadBuffData(int excelID)
  {
    return (DDataBase) await ResourceManager.LoadAssetsAsync<DBuffData>(AssetPathUtility.GetBuffScriptablePath(excelID));
  }

  public async UniTask<bool> PreLoad(int excelID)
  {
    BuffManager buffManager = this;
    return buffManager.DataBaseGroup != null && await buffManager.DataBaseGroup.PreloadAsync(excelID);
  }

  private DBuffData SyncLoadBuffData(int excelID)
  {
    string buffScriptablePath = AssetPathUtility.GetBuffScriptablePath(excelID);
    object obj = (object) ResourceManager.LoadAssetSync<DBuffData>(buffScriptablePath);
    if (obj != null)
      return (DBuffData) obj;
    LogManager.LogError($"获取Buff配置失败{excelID} path{buffScriptablePath}, 请记得上传！！！");
    return (DBuffData) null;
  }

  public void AddData(int excelID, DBuffData dSkillData)
  {
    this.DataBaseGroup.AddData(excelID, (DDataBase) dSkillData);
  }

  public void AddDebuffByElement(
    DamageProcessInfo damageProcessInfo,
    BeUnit beUnit,
    ElementFlag elementFlag)
  {
    if (damageProcessInfo?.attackerSnapShot == null)
      return;
    int index1 = Util.EnumIntToIndex((int) elementFlag);
    bool flag1 = damageProcessInfo.Attacker is AlliedUnit attacker && attacker.AlliedSht != null && attacker.AlliedSht.AlliedType == CampType.Tower;
    int[] numArray = flag1 ? GameConfigUtilities.AfkTowerELMTBUFF : GameConfigUtilities.ELMTBUFF;
    if (index1 > numArray.Length)
    {
      LogManager.LogError($"@策划 {(flag1 ? (object) "GameConfigUtilities.AfkTowerELMTBUFF" : (object) "GameConfigUtilities.ELMTBUFF")}长度不足, 索引值为{index1}, 请检查");
    }
    else
    {
      int buffID = numArray[index1];
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      bool flag2 = !flag1 && BeUnitCampUtility.CheckCampRelation((BeUnit) character, beUnit, BeUnitCampRelation.Enemy);
      DamageType damageType = !flag2 ? DamageType.ElementEnemyDotFormula : (damageProcessInfo.isShootSkill || damageProcessInfo.isReloadSkill ? DamageType.DotBuffDamageFormula : DamageType.FrameDotBuffDamageFormula);
      for (int index2 = 0; index2 < ((IReadOnlyCollection<OneElement>) damageProcessInfo.elementInfo.Elements).Count; ++index2)
      {
        OneElement element = damageProcessInfo.elementInfo.Elements[index2];
        if (element.ElementFlag == elementFlag)
        {
          float d = flag2 ? element.Damage.OriginDamage : element.Damage.CalculatedDamage;
          if (double.IsNaN((double) d))
          {
            d = 0.0f;
            LogManager.LogError(damageProcessInfo.originalSkillOrBuff != null ? $"AddDebuffByElement,伤害为Nan,伤害来源{damageProcessInfo.originalSkillOrBuff.ExcelID}" : "AddDebuffByElement,伤害为Nan,没有伤害来源");
          }
          DotInfo dotInfo = ReferencePool.Acquire<DotInfo>();
          dotInfo.AttackerSnapShot = damageProcessInfo.attackerSnapShot.Use();
          dotInfo.ReceiverSnapShot = damageProcessInfo.receiverSnapShot.Use();
          dotInfo.Damage = d;
          dotInfo.CritMult = damageProcessInfo.criticalInfo.critMult;
          dotInfo.DamageType = damageType;
          dotInfo.Stack = 1;
          Singleton<DotManager>.instance.AddPre(buffID, dotInfo);
          if (dotInfo.DamageType != DamageType.SkillNDamageFormula)
            Opsive.Shared.Events.EventHandler.ExecuteEvent<DotInfo, ElementFlag>((object) damageProcessInfo.Attacker, "AddDotBuff", dotInfo, elementFlag);
          this.AddBuff((IBuffTarget) beUnit, buffID, lastUnit: (BaseUnit) damageProcessInfo.Attacker, originalCreator: damageProcessInfo.Attacker);
          break;
        }
      }
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public struct KeepBuffData
  {
    public int buffID;
    public int buffLayer;
  }
}
