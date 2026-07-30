// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EffectManager : BattleSingletonBase<EffectManager>
{
  public Dictionary<int, EffectData> EffectDatas;
  private static int _effectComUid = 1000000;
  private List<int> _keysToRemove;
  private List<BeUnit> _unitsToRemove;
  private List<int> _unitsIDToRemove;
  private Dictionary<int, List<int>> skillCasterUnitDict;
  private Dictionary<int, Dictionary<int, List<int>>> independentSkillEffects;
  private Dictionary<int, Dictionary<int, List<int>>> independentEntityEffects;
  private Dictionary<int, Dictionary<int, List<int>>> unIndependentSkillEffects;
  private Dictionary<int, Dictionary<int, List<int>>> unIndependentEntityEffects;
  private Dictionary<int, List<int>> unIndependentCompIDEffects;
  private Dictionary<int, int> effectUidToCompId;
  protected ScriptableObjectGroup<int, ResAsset> _group;
  private List<int> unitCacheEffects;
  private Dictionary<int, List<int>> beFollowEffectDict;
  private Dictionary<int, List<int>> beFollowVisibleEffectDict;
  private EffectConfig _effectConfig;
  private bool isHideSelfEffect;
  private bool isHideOtherPlayerEffect;
  private List<GameSettingManager.GameSettingFieldObserver> observers;
  private readonly ObjectPool<List<int>> _listIntPool = new ObjectPool<List<int>>((Func<List<int>>) (() => new List<int>(16 /*0x10*/)), (Func<List<int>, List<int>>) (list =>
  {
    list.Clear();
    return list;
  }), initialSize: 16 /*0x10*/, maxSize: 128 /*0x80*/);
  private readonly ObjectPool<Dictionary<int, List<int>>> _dictIntListPool = new ObjectPool<Dictionary<int, List<int>>>((Func<Dictionary<int, List<int>>>) (() => new Dictionary<int, List<int>>(8)), (Func<Dictionary<int, List<int>>, Dictionary<int, List<int>>>) (dict =>
  {
    dict.Clear();
    return dict;
  }), initialSize: 8, maxSize: 64 /*0x40*/);
  private readonly ObjectPool<Dictionary<int, List<int>>> _dictBeUnitListPool = new ObjectPool<Dictionary<int, List<int>>>((Func<Dictionary<int, List<int>>>) (() => new Dictionary<int, List<int>>(8)), (Func<Dictionary<int, List<int>>, Dictionary<int, List<int>>>) (dict =>
  {
    dict.Clear();
    return dict;
  }), initialSize: 4, maxSize: 32 /*0x20*/);

  public override void Init()
  {
    base.Init();
    this.EffectDatas = new Dictionary<int, EffectData>(128 /*0x80*/);
    this.independentSkillEffects = new Dictionary<int, Dictionary<int, List<int>>>(16 /*0x10*/);
    this.independentEntityEffects = new Dictionary<int, Dictionary<int, List<int>>>(64 /*0x40*/);
    this.skillCasterUnitDict = new Dictionary<int, List<int>>(32 /*0x20*/);
    this.unIndependentSkillEffects = new Dictionary<int, Dictionary<int, List<int>>>(8);
    this.unIndependentEntityEffects = new Dictionary<int, Dictionary<int, List<int>>>(32 /*0x20*/);
    this.unIndependentCompIDEffects = new Dictionary<int, List<int>>(32 /*0x20*/);
    this.effectUidToCompId = new Dictionary<int, int>(128 /*0x80*/);
    this.beFollowEffectDict = new Dictionary<int, List<int>>(32 /*0x20*/);
    this.beFollowVisibleEffectDict = new Dictionary<int, List<int>>(8);
    this.unitCacheEffects = new List<int>(32 /*0x20*/);
    this._keysToRemove = new List<int>(8);
    this._unitsToRemove = new List<BeUnit>(8);
    this._unitsIDToRemove = new List<int>(8);
    this._group = new ScriptableObjectGroup<int, ResAsset>();
    ResourceManager.LoadAsset<EffectConfig>("Assets/ABResources/Data/Scriptables/EffectConfigData/EffectConfig.asset", (CallBack<EffectConfig>) (asset => this._effectConfig = asset));
    if (this.observers == null)
      this.observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 5, (Action<object>) (value => this.isHideSelfEffect = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 6, (Action<object>) (value => this.isHideOtherPlayerEffect = (bool) value)));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BaseUnit, int, int>("OnDestroyEntityEffect", new Action<BaseUnit, int, int>(this.DestroyBuffEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, int, int>("OnDestroySkillEffect", new Action<BeUnit, int, int, int>(this.DestroySkillEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, bool>("OnEffectVisible", new Action<BeUnit, bool>(this.OnEffectVisible));
  }

  protected override void OnExit()
  {
    base.OnExit();
    this.ClearDict();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.ClearDict();
    this._listIntPool.Clear();
    this._dictIntListPool.Clear();
    this.independentSkillEffects = (Dictionary<int, Dictionary<int, List<int>>>) null;
    this.independentEntityEffects = (Dictionary<int, Dictionary<int, List<int>>>) null;
    this.skillCasterUnitDict = (Dictionary<int, List<int>>) null;
    this.unIndependentSkillEffects = (Dictionary<int, Dictionary<int, List<int>>>) null;
    this.unIndependentEntityEffects = (Dictionary<int, Dictionary<int, List<int>>>) null;
    this.unIndependentCompIDEffects = (Dictionary<int, List<int>>) null;
    this.beFollowEffectDict = (Dictionary<int, List<int>>) null;
    this.beFollowVisibleEffectDict = (Dictionary<int, List<int>>) null;
    if (this.observers != null)
    {
      foreach (GameSettingManager.GameSettingFieldObserver observer in this.observers)
        observer?.Release();
      IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.observers);
      this.observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BaseUnit, int, int>("OnDestroyEntityEffect", new Action<BaseUnit, int, int>(this.DestroyBuffEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, int, int>("OnDestroySkillEffect", new Action<BeUnit, int, int, int>(this.DestroySkillEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, bool>("OnEffectVisible", new Action<BeUnit, bool>(this.OnEffectVisible));
    this.effectUidToCompId = (Dictionary<int, int>) null;
  }

  private void ClearDict()
  {
    this.ClearDictionary(this.independentSkillEffects);
    this.ClearDictionary(this.independentEntityEffects);
    this.ClearDictionary(this.unIndependentSkillEffects);
    this.ClearDictionary(this.unIndependentEntityEffects);
    Dictionary<int, List<int>> independentCompIdEffects = this.unIndependentCompIDEffects;
    // ISSUE: explicit non-virtual call
    if ((independentCompIdEffects != null ? ((independentCompIdEffects.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, List<int>> independentCompIdEffect in this.unIndependentCompIDEffects)
        this.Release(independentCompIdEffect.Value);
      this.unIndependentCompIDEffects.Clear();
    }
    Dictionary<int, List<int>> skillCasterUnitDict = this.skillCasterUnitDict;
    // ISSUE: explicit non-virtual call
    if ((skillCasterUnitDict != null ? ((skillCasterUnitDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in this.skillCasterUnitDict)
        this.Release(keyValuePair.Value);
      this.skillCasterUnitDict.Clear();
    }
    Dictionary<int, List<int>> followEffectDict = this.beFollowEffectDict;
    // ISSUE: explicit non-virtual call
    if ((followEffectDict != null ? ((followEffectDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in this.beFollowEffectDict)
        this._listIntPool.Release(keyValuePair.Value);
      this.beFollowEffectDict.Clear();
    }
    Dictionary<int, List<int>> visibleEffectDict = this.beFollowVisibleEffectDict;
    // ISSUE: explicit non-virtual call
    if ((visibleEffectDict != null ? ((visibleEffectDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in this.beFollowVisibleEffectDict)
        this._listIntPool.Release(keyValuePair.Value);
      this.beFollowVisibleEffectDict.Clear();
    }
    this.effectUidToCompId?.Clear();
    lock (this.unitCacheEffects)
      this.unitCacheEffects.Clear();
    this._group?.Unload();
    this.EffectDatas?.Clear();
  }

  public EffectData CreateFollowEffectByStruct(FollowEffectData data)
  {
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = data.effectID,
      Position = data.position,
      Rotation = data.rotation,
      Scale = data.scale,
      Independent = false,
      independentLife = data.independentLife,
      ForceFollow = true,
      Parent = data.parent,
      ForceFollowObject = data.forceFollowObject,
      FollowUnit = data.followUnit,
      PosOffset = data.offsetPos,
      ForceFollowTeam = data.followTeam,
      ChildFollow = data.childFollow,
      DurationTime = (double) data.effectTime == -1.0 ? -1f : data.effectTime / 1000f,
      OriginalCreator = data.Caster,
      FollowRotation = data.followRotation,
      NeedRotationOffset = data.NeedRotationOffset,
      SMR = data.SkinnedMesh,
      entityShowCBFun = data.entityShowCBFun,
      IgnoreGlobalTimeScale = data.IgnoreGlobalTimeScale,
      Speed = data.speed,
      DelayDestroyIsFollow = data.delayDestroyIsFollow,
      DistanceCheck = data.DistanceCheck,
      Distance = data.Distance,
      FollowScale = data.FollowScale,
      FollowCreatorScale = data.FollowCreatorScale
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public EffectData CreateEffectByIDAsync(EffectCompose compose)
  {
    int excelId = compose.ExcelID;
    return this.HideEffectCond(excelId, compose.OriginalCreator) ? (EffectData) null : EntityExtension.ShowEffectEntity(excelId, compose, (LoadSuccessesNextFrameCallBack) null);
  }

  public EffectData CreateEffectByIDAsync(
    EffectCompose compose,
    LoadSuccessesCallBack callBack,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    int excelId = compose.ExcelID;
    return this.HideEffectCond(excelId, compose.OriginalCreator) ? (EffectData) null : EntityExtension.ShowEffectEntity(excelId, compose, callBack, nextFrameCallBack);
  }

  public EffectData CreateEffectByIDAsync(
    EffectCompose compose,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    int excelId = compose.ExcelID;
    return this.HideEffectCond(excelId, compose.OriginalCreator) ? (EffectData) null : EntityExtension.ShowEffectEntity(excelId, compose, nextFrameCallBack);
  }

  private bool HideEffectCond(int resID, BeUnit originalCreator)
  {
    BeUnit beUnit;
    switch (originalCreator)
    {
      case AlliedUnit alliedUnit:
        if (alliedUnit.AlliedType == CampType.Tower)
        {
          beUnit = (BeUnit) null;
          break;
        }
        goto label_3;
      case EntityUnit _:
label_3:
        beUnit = originalCreator.OriginalCreator;
        break;
      default:
        beUnit = originalCreator;
        break;
    }
    BeUnit unit = beUnit;
    if (unit == null)
      return false;
    if (this.isHideSelfEffect && unit.IsLocalPlayer())
    {
      EffectConfig.EffectConfigData effectConfigData;
      return (UnityEngine.Object) this._effectConfig == (UnityEngine.Object) null || this._effectConfig.Data == null || !this._effectConfig.Data.TryGetValue(resID, out effectConfigData) || !effectConfigData.IgnoreHideEffectSetting;
    }
    if (!this.isHideOtherPlayerEffect || !unit.IsNetworkedPlayer())
      return false;
    EffectConfig.EffectConfigData effectConfigData1;
    return (UnityEngine.Object) this._effectConfig == (UnityEngine.Object) null || this._effectConfig.Data == null || !this._effectConfig.Data.TryGetValue(resID, out effectConfigData1) || !effectConfigData1.IgnoreHideEffectSetting;
  }

  public void RecycleEffect(GameObject effect)
  {
    if ((UnityEngine.Object) effect == (UnityEngine.Object) null)
      return;
    EffectObject component = effect.GetComponent<EffectObject>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    this.RecycleEffect(component);
  }

  public void RecycleEffect(EffectObject effectObject) => effectObject.OnObjectRecycle();

  public void RecycleEffect(int uid) => this.GetEffectData(uid)?.Recycle();

  public void RecycleEffect(EffectData effectData) => effectData?.Recycle();

  public ResAsset GetData(int excelID) => this._group.GetData(excelID);

  public void AddData(int excelID, ResAsset data) => this._group.AddData(excelID, data);

  public void PreLoadData(int excelID)
  {
    if ((bool) (UnityEngine.Object) Singleton<EffectManager>.GetInstance().GetData(excelID))
      return;
    ResourceManager.LoadAsset<ResAsset>(AssetPathUtility.GetEffectScriptablePath(excelID), (CallBack<ResAsset>) (resAsset => Singleton<EffectManager>.GetInstance().AddData(excelID, resAsset)));
  }

  public int EffectComUid => ++EffectManager._effectComUid;

  public void AddEffectData(int uid, EffectData effectData) => this.EffectDatas[uid] = effectData;

  private void ClearDictionary(Dictionary<int, Dictionary<int, List<int>>> dict)
  {
    // ISSUE: explicit non-virtual call
    if (dict == null || (dict.Count) <= 0)
      return;
    foreach (KeyValuePair<int, Dictionary<int, List<int>>> keyValuePair1 in dict)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair2 in keyValuePair1.Value)
        this._listIntPool.Release(keyValuePair2.Value);
      this._dictIntListPool.Release(keyValuePair1.Value);
    }
    dict.Clear();
  }

  public void RemoveEffectData(int uid) => this.EffectDatas.Remove(uid);

  public void RemoveEffectReference(
    int uid,
    BaseUnit owner,
    int ownerUid,
    int casterID,
    int excelID,
    bool isIndependent,
    ComponentType type)
  {
    if (owner != null)
    {
      Dictionary<int, Dictionary<int, List<int>>> targetDictionary = this.GetTargetDictionary(isIndependent, type);
      if (targetDictionary == null)
        return;
      Dictionary<int, List<int>> dic;
      List<int> list;
      if (targetDictionary.TryGetValue(ownerUid, out dic) && dic.TryGetValue(excelID, out list))
      {
        list.Remove(uid);
        if (list.Count == 0)
        {
          this.Release(list);
          dic.Remove(excelID);
          if (dic.Count == 0)
          {
            this.Release(dic);
            targetDictionary.Remove(ownerUid);
          }
        }
      }
      if (owner.UID != 0)
      {
        this.RemoveFromFollowDict(this.beFollowEffectDict, casterID, uid);
        this.RemoveFromFollowDict(this.beFollowVisibleEffectDict, casterID, uid);
      }
    }
    if (!isIndependent)
    {
      int key1;
      if (this.effectUidToCompId != null && this.effectUidToCompId.TryGetValue(uid, out key1))
      {
        List<int> list;
        if (this.unIndependentCompIDEffects != null && this.unIndependentCompIDEffects.TryGetValue(key1, out list))
        {
          list.Remove(uid);
          if (list.Count == 0)
          {
            this.Release(list);
            this.unIndependentCompIDEffects.Remove(key1);
          }
        }
        this.effectUidToCompId.Remove(uid);
      }
      else
      {
        foreach (KeyValuePair<int, List<int>> independentCompIdEffect in this.unIndependentCompIDEffects)
        {
          if (independentCompIdEffect.Value.Contains(uid))
          {
            independentCompIdEffect.Value.Remove(uid);
            if (independentCompIdEffect.Value.Count == 0)
            {
              this.Release(independentCompIdEffect.Value);
              this._keysToRemove.Add(independentCompIdEffect.Key);
            }
          }
        }
        foreach (int key2 in this._keysToRemove)
          this.unIndependentCompIDEffects.Remove(key2);
        this._keysToRemove.Clear();
      }
    }
    this.RemoveEffectData(uid);
  }

  private void RemoveFromFollowDict(Dictionary<int, List<int>> dict, int ownerUID, int effectUid)
  {
    List<int> list;
    if (dict == null || !dict.TryGetValue(ownerUID, out list))
      return;
    list.Remove(effectUid);
    if (list.Count != 0)
      return;
    this.Release(list);
    dict.Remove(ownerUID);
  }

  private Dictionary<int, Dictionary<int, List<int>>> GetTargetDictionary(
    bool isIndependent,
    ComponentType type)
  {
    return isIndependent ? (type != ComponentType.SKill ? this.independentEntityEffects : this.independentSkillEffects) : (type != ComponentType.SKill ? this.unIndependentEntityEffects : this.unIndependentSkillEffects);
  }

  private void CleanupEffectFromDictionary(
    Dictionary<int, Dictionary<int, List<int>>> dict,
    int effectID)
  {
    if (dict == null)
      return;
    this._unitsToRemove.Clear();
    this._unitsIDToRemove.Clear();
    foreach (KeyValuePair<int, Dictionary<int, List<int>>> keyValuePair1 in dict)
    {
      this._keysToRemove.Clear();
      foreach (KeyValuePair<int, List<int>> keyValuePair2 in keyValuePair1.Value)
      {
        if (keyValuePair2.Value.Remove(effectID) && keyValuePair2.Value.Count == 0)
        {
          this._listIntPool.Release(keyValuePair2.Value);
          this._keysToRemove.Add(keyValuePair2.Key);
        }
      }
      foreach (int key in this._keysToRemove)
        keyValuePair1.Value.Remove(key);
      if (keyValuePair1.Value.Count == 0)
      {
        this._dictIntListPool.Release(keyValuePair1.Value);
        this._unitsIDToRemove.Add(keyValuePair1.Key);
      }
    }
    foreach (int key in this._unitsIDToRemove)
      dict.Remove(key);
  }

  private void CleanupEffectFromFollowDict(Dictionary<BeUnit, List<int>> dict, int effectID)
  {
    if (dict == null)
      return;
    this._unitsToRemove.Clear();
    foreach (KeyValuePair<BeUnit, List<int>> keyValuePair in dict)
    {
      if (keyValuePair.Value.Remove(effectID) && keyValuePair.Value.Count == 0)
      {
        this._listIntPool.Release(keyValuePair.Value);
        this._unitsToRemove.Add(keyValuePair.Key);
      }
    }
    foreach (BeUnit key in this._unitsToRemove)
      dict.Remove(key);
  }

  public EffectData GetEffectData(int uid)
  {
    return CollectionExtensions.GetValueOrDefault<int, EffectData>((IReadOnlyDictionary<int, EffectData>) this.EffectDatas, uid);
  }

  public void AddFollowEffects(EffectData effect)
  {
    if (effect == null)
      return;
    BeUnit followUnit = effect.EffectCompose.FollowUnit;
    if (followUnit == null || followUnit.Invalid())
      return;
    List<int> list;
    if (!this.beFollowEffectDict.TryGetValue(followUnit.UID, out list))
    {
      list = this.GetList();
      this.beFollowEffectDict[followUnit.UID] = list;
    }
    list.Add(effect.Id);
  }

  public void ShowOrHideFollowTargetEffects(BeUnit beUnit, bool visible)
  {
    List<int> intList;
    if (beUnit == null || beUnit.Invalid() || !this.beFollowEffectDict.TryGetValue(beUnit.UID, out intList))
      return;
    for (int index = intList.Count - 1; index >= 0; --index)
    {
      EffectData effectData = this.GetEffectData(intList[index]);
      if (effectData != null)
      {
        if (!(bool) (UnityEngine.Object) effectData.BeObject)
        {
          if (!visible)
            effectData.Recycle();
        }
        else if (effectData.BeObject.Invalid)
          intList.RemoveAt(index);
        else
          effectData.BeObject.Visible = visible;
      }
    }
  }

  public void AddIndependentEffects(FollowEffectData followData, EffectData effectData)
  {
    this.AddIndependentEffects(followData.Self, followData.Caster, followData.effectID, effectData, followData.Type);
  }

  public void AddIndependentEffects(
    BaseUnit self,
    BeUnit caster,
    int effectID,
    EffectData effectData,
    ComponentType type)
  {
    if (self == null || effectData == null)
      return;
    Dictionary<int, Dictionary<int, List<int>>> dictionary = type == ComponentType.SKill ? this.independentSkillEffects : this.independentEntityEffects;
    Dictionary<int, List<int>> intListDic;
    if (!dictionary.TryGetValue(self.UID, out intListDic))
    {
      intListDic = this.GetIntListDic();
      dictionary[self.UID] = intListDic;
    }
    List<int> list;
    if (!intListDic.TryGetValue(effectID, out list))
    {
      list = this.GetList();
      intListDic[effectID] = list;
    }
    if (type == ComponentType.SKill && self is SkillUnitBase)
      this.RegisterSkillCasterData(caster.UID, self.UID);
    if (list.Contains(effectData.Id))
      return;
    list.Add(effectData.Id);
    effectData.Owner = self;
    effectData.CasterUID = caster.UID;
    effectData.ExcelID = effectID;
    effectData.Type = type;
  }

  public void AddUnIndependentEffects(FollowEffectData followData, EffectData effectData)
  {
    this.AddUnIndependentEffects(followData.Self, followData.Caster, followData.effectID, followData.effectCompID, effectData, followData.Type);
  }

  public void AddUnIndependentEffects(
    BaseUnit self,
    BeUnit caster,
    int effectID,
    int effectCompID,
    EffectData effectData,
    ComponentType type)
  {
    if (self == null || effectData == null)
      return;
    Dictionary<int, Dictionary<int, List<int>>> dictionary = type == ComponentType.SKill ? this.unIndependentSkillEffects : this.unIndependentEntityEffects;
    Dictionary<int, List<int>> intListDic;
    if (!dictionary.TryGetValue(self.UID, out intListDic))
    {
      intListDic = this.GetIntListDic();
      dictionary[self.UID] = intListDic;
    }
    List<int> list;
    if (!intListDic.TryGetValue(effectID, out list))
    {
      list = this.GetList();
      intListDic[effectID] = list;
    }
    if (list.Contains(effectData.Id))
      return;
    list.Add(effectData.Id);
    this.AddUnIndependentComIDEffect(effectCompID, effectData.Id);
    if (type == ComponentType.SKill)
      this.RegisterSkillCasterData(caster.UID, self.UID);
    effectData.Owner = self;
    effectData.CasterUID = caster.UID;
    effectData.ExcelID = effectID;
    effectData.Type = type;
  }

  private void RegisterSkillCasterData(int caster, int skillUnit)
  {
    if (this.skillCasterUnitDict == null)
      this.skillCasterUnitDict = this.GetUnitListDic();
    List<int> list;
    if (!this.skillCasterUnitDict.TryGetValue(caster, out list))
    {
      list = this.GetList();
      this.skillCasterUnitDict[caster] = list;
    }
    if (list.Contains(skillUnit))
      return;
    list.Add(skillUnit);
  }

  private void AddUnIndependentComIDEffect(int comID, int effect)
  {
    this.unIndependentCompIDEffects = this.unIndependentCompIDEffects ?? this.GetIntListDic();
    List<int> list;
    if (!this.unIndependentCompIDEffects.TryGetValue(comID, out list))
    {
      list = this.GetList();
      this.unIndependentCompIDEffects[comID] = list;
    }
    if (list.Contains(effect))
      return;
    list.Add(effect);
    if (this.effectUidToCompId == null)
      this.effectUidToCompId = new Dictionary<int, int>(256 /*0x0100*/);
    this.effectUidToCompId[effect] = comID;
  }

  public void RemoveUnIndependentCompIDEffects(FollowEffectData followData)
  {
    this.RemoveUnIndependentCompIDEffects(followData.effectCompID, followData.Self, followData.Type);
  }

  public void RemoveUnIndependentCompIDEffects(int comID, BaseUnit beUnit, ComponentType compType)
  {
    List<int> intList;
    if (!this.unIndependentCompIDEffects.TryGetValue(comID, out intList))
      return;
    for (int index = intList.Count - 1; index >= 0; --index)
    {
      int num = intList[index];
      this.GetEffectData(num)?.Recycle();
      this.effectUidToCompId?.Remove(num);
    }
  }

  public void RemoveAllEffectsOnUnitDeath(int beUnitUID)
  {
    List<int> intList1;
    if (this.beFollowEffectDict.TryGetValue(beUnitUID, out intList1))
    {
      for (int index = intList1.Count - 1; index >= 0; --index)
        this.GetEffectData(intList1[index])?.Recycle();
      intList1.Clear();
      this._listIntPool.Release(intList1);
      this.beFollowEffectDict.Remove(beUnitUID);
    }
    List<int> list;
    if (this.skillCasterUnitDict.TryGetValue(beUnitUID, out list))
    {
      foreach (int unitUID in list)
      {
        this.RemoveUnitEffects(unitUID, this.independentSkillEffects);
        this.RemoveUnitEffects(unitUID, this.unIndependentSkillEffects);
      }
      list.Clear();
      this.Release(list);
      this.skillCasterUnitDict.Remove(beUnitUID);
    }
    List<int> intList2;
    if (!this.beFollowVisibleEffectDict.TryGetValue(beUnitUID, out intList2))
      return;
    for (int index = intList2.Count - 1; index >= 0; --index)
      this.GetEffectData(intList2[index])?.Recycle();
    intList2.Clear();
    this._listIntPool.Release(intList2);
    this.beFollowVisibleEffectDict.Remove(beUnitUID);
  }

  private void RemoveUnitEffects(
    int unitUID,
    Dictionary<int, Dictionary<int, List<int>>> effectsDict)
  {
    Dictionary<int, List<int>> dictionary;
    if (effectsDict == null || !effectsDict.TryGetValue(unitUID, out dictionary))
      return;
    foreach (List<int> intList in dictionary.Values)
    {
      for (int index = intList.Count - 1; index >= 0; --index)
        this.GetEffectData(intList[index])?.Recycle();
      intList.Clear();
      this._listIntPool.Release(intList);
    }
    this._dictIntListPool.Release(dictionary);
    dictionary.Clear();
  }

  public List<int> GetBeFollowTargetEffects(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.Invalid())
      return (List<int>) null;
    lock (this.unitCacheEffects)
    {
      this.unitCacheEffects.Clear();
      List<int> intList;
      if (!this.beFollowEffectDict.TryGetValue(beUnit.UID, out intList))
        return (List<int>) null;
      for (int index = intList.Count - 1; index >= 0; --index)
      {
        int uid = intList[index];
        EffectData effectData = this.GetEffectData(uid);
        if (effectData != null)
        {
          if ((UnityEngine.Object) effectData.BeObject == (UnityEngine.Object) null || effectData.BeObject.Invalid)
          {
            intList.RemoveAt(index);
            if (effectData.Owner != null)
              this.RemoveEffectReference(uid, effectData.Owner, effectData.OwnerUID, effectData.CasterUID, effectData.ExcelID, effectData.IsIndependent, effectData.Type);
          }
          else
            this.unitCacheEffects.Add(uid);
        }
      }
      return this.unitCacheEffects;
    }
  }

  public List<int> GetUnitEffects(BaseUnit baseUnit, int effectID = -1)
  {
    if (baseUnit == null)
      return (List<int>) null;
    lock (this.unitCacheEffects)
    {
      this.unitCacheEffects.Clear();
      int uid = baseUnit.UID;
      this.CollectEffects(this.independentSkillEffects, uid, effectID);
      this.CollectEffects(this.independentEntityEffects, uid, effectID);
      this.CollectEffects(this.unIndependentSkillEffects, uid, effectID);
      this.CollectEffects(this.unIndependentEntityEffects, uid, effectID);
      this.RemoveInvalidEffects();
      return this.unitCacheEffects;
    }
  }

  private void CollectEffects(
    Dictionary<int, Dictionary<int, List<int>>> source,
    int uid,
    int effectID)
  {
    Dictionary<int, List<int>> dictionary;
    if (!source.TryGetValue(uid, out dictionary))
      return;
    if (effectID == -1)
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in dictionary)
      {
        List<int> collection = keyValuePair.Value;
        if (collection != null && collection.Count > 0)
          this.unitCacheEffects.AddRange((IEnumerable<int>) collection);
      }
    }
    else
    {
      List<int> collection;
      if (!dictionary.TryGetValue(effectID, out collection) || LinqExtensions.IsNullOrEmpty<int>((IList<int>) collection))
        return;
      this.unitCacheEffects.AddRange((IEnumerable<int>) collection);
    }
  }

  private void RemoveInvalidEffects()
  {
    for (int index = this.unitCacheEffects.Count - 1; index >= 0; --index)
    {
      EffectData effectData = this.GetEffectData(this.unitCacheEffects[index]);
      if ((UnityEngine.Object) effectData?.BeObject == (UnityEngine.Object) null || effectData.BeObject.IsNull() && !GameEntry.Entity.IsLoadingEntity(effectData.Id) || effectData.BeObject.Invalid)
        this.unitCacheEffects.RemoveAt(index);
    }
  }

  public List<int> GetEntityUnitEffects(BaseUnit baseUnit, EffectType effectType, int effectID = -1)
  {
    if (baseUnit == null)
      return (List<int>) null;
    lock (this.unitCacheEffects)
    {
      this.unitCacheEffects.Clear();
      ListPool<Dictionary<int, Dictionary<int, List<int>>>> reference = ReferencePool.Acquire<ListPool<Dictionary<int, Dictionary<int, List<int>>>>>();
      if ((effectType & EffectType.Indenpendent) != (EffectType) 0)
        reference.Value.Add(this.independentEntityEffects);
      if ((effectType & EffectType.Undenpendent) != (EffectType) 0)
        reference.Value.Add(this.unIndependentEntityEffects);
      for (int index = 0; index < reference.Value.Count; ++index)
      {
        Dictionary<int, List<int>> dictionary;
        if (reference.Value[index].TryGetValue(baseUnit.UID, out dictionary))
        {
          if (effectID == -1)
          {
            foreach (KeyValuePair<int, List<int>> keyValuePair in dictionary)
            {
              List<int> intList = keyValuePair.Value;
              // ISSUE: explicit non-virtual call
              if ((intList != null ? ((intList.Count) > 0 ? 1 : 0) : 0) != 0)
                this.unitCacheEffects.AddRange((IEnumerable<int>) keyValuePair.Value);
            }
          }
          else
          {
            List<int> collection;
            if (dictionary.TryGetValue(effectID, out collection) && !LinqExtensions.IsNullOrEmpty<int>((IList<int>) collection))
              this.unitCacheEffects.AddRange((IEnumerable<int>) collection);
          }
        }
      }
      ((IReference) reference).Release();
      for (int index = this.unitCacheEffects.Count - 1; index >= 0; --index)
      {
        EffectData effectData = this.GetEffectData(this.unitCacheEffects[index]);
        if (effectData != null)
        {
          if (effectData.BeObject.IsNull())
          {
            if (!GameEntry.Entity.IsLoadingEntity(effectData.Id))
              this.unitCacheEffects.RemoveAt(index);
          }
          else if (effectData.BeObject.Invalid)
            this.unitCacheEffects.RemoveAt(index);
        }
      }
      return this.unitCacheEffects;
    }
  }

  private void OnEffectVisible(BeUnit beUnit, bool visible)
  {
    List<int> intList;
    if (beUnit == null || !this.beFollowEffectDict.TryGetValue(beUnit.UID, out intList))
      return;
    foreach (int uid in intList)
      this.GetEffectData(uid)?.Visible(visible);
  }

  private void DestroySkillEffect(BeUnit originalCreator, int skillID, int effectID, int delNum)
  {
    if (originalCreator == null || delNum <= 0)
      return;
    List<int> intList;
    if (!this.skillCasterUnitDict.TryGetValue(originalCreator.UID, out intList))
    {
      int num1 = (UnityEngine.Object) originalCreator.beObject != (UnityEngine.Object) null ? 1 : 0;
    }
    else
    {
      foreach (int num2 in intList)
      {
        SkillUnitBase unit = Singleton<SkillManager>.GetInstance().GetUnit(num2);
        if (unit != null && unit.ExcelID == skillID)
        {
          this.DelSkillEffect(num2, effectID, false, ref delNum);
          if (delNum > 0)
            this.DelSkillEffect(num2, effectID, true, ref delNum);
          if (delNum == int.MaxValue)
            ;
          break;
        }
      }
    }
  }

  private void DelSkillEffect(int baseUnitUID, int effectID, bool independent, ref int num)
  {
    Dictionary<int, Dictionary<int, List<int>>> dictionary1 = independent ? this.independentSkillEffects : this.unIndependentSkillEffects;
    Dictionary<int, List<int>> dictionary2;
    List<int> intList;
    if (!dictionary1.TryGetValue(baseUnitUID, out dictionary2) || !dictionary2.TryGetValue(effectID, out intList))
      return;
    for (int index = intList.Count - 1; index >= 0; --index)
    {
      int uid = intList[index];
      EffectData effectData = this.GetEffectData(uid);
      if (effectData == null)
      {
        intList.Remove(uid);
      }
      else
      {
        if ((bool) (UnityEngine.Object) effectData.BeObject && !effectData.BeObject.Invalid)
        {
          --num;
          effectData.Recycle();
          intList.Remove(uid);
        }
        else if (EntityExtension.HideEntityWithLoading(uid))
        {
          --num;
          intList.Remove(uid);
        }
        if (num <= 0)
          return;
      }
    }
    if (intList.Count != 0)
      return;
    this._listIntPool.Release(intList);
    dictionary2.Remove(effectID);
    if (dictionary2.Count != 0)
      return;
    this._dictIntListPool.Release(dictionary2);
    dictionary1.Remove(baseUnitUID);
  }

  private void DestroyBuffEffect(BaseUnit baseUnit, int effectID, int num)
  {
    if (baseUnit == null || num <= 0)
      return;
    this.DelEntityEffect(baseUnit, effectID, false, ref num);
    if (num == int.MaxValue)
      ;
  }

  private void DelEntityEffect(BaseUnit baseUnit, int effectID, bool independent, ref int num)
  {
    Dictionary<int, List<int>> dictionary;
    if (!(independent ? this.independentEntityEffects : this.unIndependentEntityEffects).TryGetValue(baseUnit.UID, out dictionary))
      return;
    if (effectID != 0)
    {
      List<int> effects;
      if (!dictionary.TryGetValue(effectID, out effects))
        return;
      this.DelEffectDataNum(effects, ref num);
    }
    else
    {
      foreach (KeyValuePair<int, List<int>> keyValuePair in dictionary)
      {
        List<int> effects;
        if (dictionary.TryGetValue(keyValuePair.Key, out effects))
          this.DelEffectDataNum(effects, ref num);
      }
    }
  }

  private void DelEffectDataNum(List<int> effects, ref int num)
  {
    for (int index = effects.Count - 1; index >= 0; --index)
    {
      this.RecycleEffect(effects[index]);
      --num;
      if (num <= 0)
        break;
    }
  }

  private Dictionary<int, List<int>> GetIntListDic() => this._dictIntListPool.Spawn();

  private void Release(Dictionary<int, List<int>> dic) => this._dictIntListPool.Release(dic);

  private List<int> GetList() => this._listIntPool.Spawn();

  private void Release(List<int> list) => this._listIntPool.Release(list);

  private Dictionary<int, List<int>> GetUnitListDic() => this._dictBeUnitListPool.Spawn();
}
