// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Utility.Builders;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillManager : BaseUnitManager<SkillUnitBase, SkillManager>
{
  private Dictionary<BeUnit, Dictionary<int, SkillUnitBase>> _skillReferencePools;
  private readonly Dictionary<int, Dictionary<SkillIndex, int>> _skillIndexMap = new Dictionary<int, Dictionary<SkillIndex, int>>();
  private readonly Dictionary<int, Dictionary<SkillIndex, CoroutineHandle>> _skillTimerMap = new Dictionary<int, Dictionary<SkillIndex, CoroutineHandle>>();
  private readonly Dictionary<int, Dictionary<SkillIndex, int>> _dynamicReplaceSKillID = new Dictionary<int, Dictionary<SkillIndex, int>>();
  private readonly Dictionary<SkillIndex, bool> _skillShowUIMap = new Dictionary<SkillIndex, bool>();
  private Dictionary<SkillIndex, int> _skillIDbyIndex;
  private Dictionary<int, SkillIndex> _skillIndexByID;
  private List<BeUnit> m_DestroyBeUnit;
  private GameSettingManager.GameSettingFieldObserver _observer;
  public ChargeType ChargeType;
  private IChangeSkill _changeSkill;
  private static readonly ShootSkillChange s_shootSkillChange = new ShootSkillChange();
  private static readonly NormalChange s_normalChange = new NormalChange();
  private static readonly MechaChange s_mechaChange = new MechaChange();
  private static readonly InCityChange s_inCityChange = new InCityChange();

  private static int mechaID => Singleton<TeamManager>.GetInstance().MechaID;

  private static SkillUIManager SkillUIManager => Singleton<SkillUIManager>.GetInstance();

  public override void Init()
  {
    this._skillReferencePools = new Dictionary<BeUnit, Dictionary<int, SkillUnitBase>>();
    this._skillIDbyIndex = new Dictionary<SkillIndex, int>();
    this._skillIndexByID = new Dictionary<int, SkillIndex>();
    this.m_DestroyBeUnit = new List<BeUnit>();
    this.DataBaseGroup = new ScriptableObjectGroup<int, DDataBase>();
    this.DataBaseGroup.Init(new ScriptableObjectGroup<int, DDataBase>.LoadDataSync(this.SyncLoadSkillData), new ScriptableObjectGroup<int, DDataBase>.LoadDataAsync(this.ASyncLoadSkillData));
    base.Init();
  }

  public override void OnEnter()
  {
    base.OnEnter();
    SkillManager.SkillUIManager.OnEnter();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    this._observer = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 36, (Action<object>) (value => this.ChargeType = (ChargeType) value));
  }

  protected override void OnExit()
  {
    this._observer?.Release();
    this._observer = (GameSettingManager.GameSettingFieldObserver) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    this._skillReferencePools?.Clear();
    this._skillIDbyIndex?.Clear();
    this.m_DestroyBeUnit?.Clear();
    this._skillIDbyIndex?.Clear();
    this._skillIndexByID?.Clear();
    BattleSingletonBase<SkillUIManager>.SafeExit();
    base.OnExit();
  }

  protected override void AddEvent()
  {
    GameGlobalManager.s_OnApplicationLogicUpdate += new Action<float>((this).LogicUpdate);
    GameGlobalManager.s_OnApplicationLateUpdateEnd += new Action<float>((this).LateUpdateEnd);
    base.AddEvent();
  }

  protected override void RemoveEvent()
  {
    GameGlobalManager.s_OnApplicationLogicUpdate -= new Action<float>((this).LogicUpdate);
    GameGlobalManager.s_OnApplicationLateUpdateEnd -= new Action<float>((this).LateUpdateEnd);
    base.RemoveEvent();
  }

  protected override void LateUpdate(float timer)
  {
    this.Clean();
    base.LateUpdate(timer);
  }

  protected override void LateUpdateEnd(float timer)
  {
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      SkillUnitBase skillUnitBase = this.AllUnit[index];
      if (skillUnitBase != null && skillUnitBase.isReadyInit)
        skillUnitBase.LateUpdateEnd(timer);
    }
  }

  private void Clean()
  {
    foreach (KeyValuePair<BeUnit, Dictionary<int, SkillUnitBase>> skillReferencePool in this._skillReferencePools)
    {
      if (skillReferencePool.Key.isDestroyed && !this.m_DestroyBeUnit.Contains(skillReferencePool.Key))
      {
        this.m_DestroyBeUnit.Add(skillReferencePool.Key);
        foreach (KeyValuePair<int, SkillUnitBase> keyValuePair in skillReferencePool.Value)
          this.m_DestroyUnit.Add(keyValuePair.Value.UID);
      }
    }
    if (this.m_DestroyBeUnit.Count == 0)
      return;
    for (int index = 0; index < this.m_DestroyBeUnit.Count; ++index)
      this._skillReferencePools.Remove(this.m_DestroyBeUnit[index]);
    this.m_DestroyBeUnit.Clear();
    for (int index = 0; index < this.m_DestroyUnit.Count; ++index)
    {
      SkillUnitBase unit;
      if (this.BeUnitDic.TryGetValue(this.m_DestroyUnit[index], out unit))
      {
        unit.OnDestroy();
        this.RemoveUnit(unit);
      }
    }
    this.m_DestroyUnit.Clear();
  }

  public SkillIndex GetSkillIndexBySkillType(SkillType type)
  {
    return CollectionExtensions.GetValueOrDefault<SkillType, SkillIndex>((IReadOnlyDictionary<SkillType, SkillIndex>) SkillConfig.ZoneTypeDic, type, SkillIndex.Null);
  }

  public SkillUnitBase CreatSkillUnitBase(SkillIndex index, int skillId, BeUnit caster)
  {
    if (SkillManager.CheckSkillIDBySheet(skillId, out AllSkillSht _))
      return (SkillUnitBase) null;
    SkillUnitBase skillUnitBase;
    switch (index)
    {
      case SkillIndex.Skill_N:
      case SkillIndex.Skill_N2:
        skillUnitBase = (SkillUnitBase) this.Create<ShootSkill>(skillId, caster);
        break;
      case SkillIndex.Skill_R:
        skillUnitBase = (SkillUnitBase) this.Create<EnergySkill>(skillId, caster);
        break;
      case SkillIndex.Skill_AC:
        skillUnitBase = (SkillUnitBase) this.Create<ReloadSkill>(skillId, caster);
        break;
      default:
        skillUnitBase = (SkillUnitBase) this.Create<NormalSkill>(skillId, caster);
        break;
    }
    return skillUnitBase;
  }

  public bool TryCreate<T>(int id, BeUnit caster, out T skillUnit) where T : SkillUnitBase, new()
  {
    skillUnit = default (T);
    if (SkillManager.InvalidCaster(caster))
      return false;
    Dictionary<int, SkillUnitBase> dictionary;
    if (!this._skillReferencePools.TryGetValue(caster, out dictionary))
    {
      dictionary = new Dictionary<int, SkillUnitBase>();
      this._skillReferencePools[caster] = dictionary;
    }
    SkillUnitBase skillUnitBase;
    if (!dictionary.TryGetValue(id, out skillUnitBase))
    {
      skillUnitBase = (SkillUnitBase) this._Create<T>(id, caster);
      this._skillReferencePools[caster].Add(id, skillUnitBase);
    }
    if (!(skillUnitBase is T obj))
      return false;
    skillUnit = obj;
    return true;
  }

  public T Create<T>(int id, BeUnit caster) where T : SkillUnitBase, new()
  {
    if (SkillManager.InvalidCaster(caster))
      return default (T);
    Dictionary<int, SkillUnitBase> dictionary;
    if (!this._skillReferencePools.TryGetValue(caster, out dictionary))
    {
      dictionary = new Dictionary<int, SkillUnitBase>();
      this._skillReferencePools[caster] = dictionary;
    }
    SkillUnitBase skillUnitBase;
    if (!dictionary.TryGetValue(id, out skillUnitBase))
    {
      skillUnitBase = (SkillUnitBase) this._Create<T>(id, caster);
      this._skillReferencePools[caster].Add(id, skillUnitBase);
    }
    return (T) skillUnitBase;
  }

  private T _Create<T>(int id, BeUnit caster) where T : SkillUnitBase, new()
  {
    T obj = this.Create<T>(id);
    obj.OriginalCreator = caster;
    obj.OnCreate();
    obj.OnInit();
    return obj;
  }

  public bool HasSkill(int id, BeUnit caster)
  {
    Dictionary<int, SkillUnitBase> dictionary;
    return this._skillReferencePools.TryGetValue(caster, out dictionary) && dictionary.ContainsKey(id);
  }

  public bool TryGetAllSkill(BeUnit caster, out Dictionary<int, SkillUnitBase> outSkillUnitDic)
  {
    if (SkillManager.InvalidCaster(caster))
    {
      outSkillUnitDic = (Dictionary<int, SkillUnitBase>) null;
      return false;
    }
    Dictionary<int, SkillUnitBase> dictionary;
    if (!this._skillReferencePools.TryGetValue(caster, out dictionary))
    {
      outSkillUnitDic = (Dictionary<int, SkillUnitBase>) null;
      return false;
    }
    outSkillUnitDic = dictionary;
    return true;
  }

  public bool TryGetSkill(int id, BeUnit caster, out SkillUnitBase outSkillUnit)
  {
    if (SkillManager.InvalidCaster(caster))
    {
      outSkillUnit = (SkillUnitBase) null;
      return false;
    }
    Dictionary<int, SkillUnitBase> dictionary;
    if (!this._skillReferencePools.TryGetValue(caster, out dictionary))
    {
      outSkillUnit = (SkillUnitBase) null;
      return false;
    }
    SkillUnitBase skillUnitBase;
    if (!dictionary.TryGetValue(id, out skillUnitBase))
    {
      outSkillUnit = (SkillUnitBase) null;
      return false;
    }
    outSkillUnit = skillUnitBase;
    return true;
  }

  public bool TryGetSkillComponentExclusive(int id, BeUnit caster, out SkillUnitBase outSkillUnit)
  {
    if (SkillManager.InvalidCaster(caster) && !caster.IsDemiDead && !caster.ServerMarkDemiDead)
    {
      outSkillUnit = (SkillUnitBase) null;
      return false;
    }
    Dictionary<int, SkillUnitBase> dictionary;
    if (!this._skillReferencePools.TryGetValue(caster, out dictionary))
    {
      outSkillUnit = (SkillUnitBase) null;
      return false;
    }
    SkillUnitBase skillUnitBase;
    if (!dictionary.TryGetValue(id, out skillUnitBase))
      skillUnitBase = this.CreatSkillUnitBase(SkillIndex.Skill_R, id, caster);
    outSkillUnit = skillUnitBase;
    return true;
  }

  public Dictionary<int, SkillUnitBase> GetCasterAllSKill(BeUnit caster)
  {
    if (SkillManager.InvalidCaster(caster))
      return (Dictionary<int, SkillUnitBase>) null;
    Dictionary<int, SkillUnitBase> casterAllSkill;
    this._skillReferencePools.TryGetValue(caster, out casterAllSkill);
    return casterAllSkill;
  }

  public SkillIndex GetSkillIndexByID(int skillID)
  {
    return CollectionExtensions.GetValueOrDefault<int, SkillIndex>((IReadOnlyDictionary<int, SkillIndex>) this._skillIndexByID, skillID, SkillIndex.Null);
  }

  private void UpdateSkillMapping(SkillIndex skillIndex, int skillID)
  {
    int key;
    if (this._skillIDbyIndex.TryGetValue(skillIndex, out key))
      this._skillIndexByID.Remove(key);
    this._skillIDbyIndex[skillIndex] = skillID;
    this._skillIndexByID[skillID] = skillIndex;
  }

  private void RemoveSkillMapping(SkillIndex skillIndex)
  {
    int key;
    if (!this._skillIDbyIndex.TryGetValue(skillIndex, out key))
      return;
    this._skillIDbyIndex.Remove(skillIndex);
    this._skillIndexByID.Remove(key);
  }

  public int GetSkillIDIndexByIndex(SkillIndex skillIndex)
  {
    return CollectionExtensions.GetValueOrDefault<SkillIndex, int>((IReadOnlyDictionary<SkillIndex, int>) this._skillIDbyIndex, skillIndex, 0);
  }

  private void UpdateBindBtn()
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    this.OnChangeCharacterSkill((CharacterUnit) character, SkillBindFlag.BindBtn);
  }

  private static bool CheckSkillIDBySheet(int skillID, out AllSkillSht skillSht)
  {
    skillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID);
    return skillSht == null;
  }

  private static bool CheckSkillIndexIsShootSkill(SkillIndex skillIndex)
  {
    if (skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_N2)
      return false;
    LogManager.LogError($"普攻类型错误{skillIndex}");
    return true;
  }

  private bool CheckSkillButton(int skillID, SkillIndex skillIndex) => skillID == 0;

  public bool ReplaceSkillGroupByIndex(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    int index,
    bool showUI,
    float? overrideTime,
    bool stopCurAbility = false)
  {
    CharacterUnit charaUnit = characterUnit;
    if (SkillManager.InvalidCaster((BeUnit) characterUnit))
      return false;
    int skillId;
    int timer;
    if (!charaUnit.GetSkillGroupIDByIndex(skillIndex, ref index, out skillId, out timer))
    {
      LogManager.LogError($"[技能组替换出错] skillIndex={skillIndex} index={index}");
      return false;
    }
    if (overrideTime.HasValue)
      timer = (int) overrideTime.Value;
    this.SetSkillIndex(characterUnit, skillIndex, index);
    this.ReplaceCharacterSkill(skillIndex, skillId, charaUnit, stopCurAbility);
    this._skillShowUIMap[skillIndex] = showUI;
    this.StartDelayReset(characterUnit, skillIndex, timer);
    return true;
  }

  public bool ReplaceSkillByID(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    int newSkillID,
    bool showUI,
    float? overrideTime,
    bool stopCurAbility = false)
  {
    if (SkillManager.InvalidCaster((BeUnit) characterUnit))
      return false;
    int timer = 0;
    if (overrideTime.HasValue)
      timer = (int) overrideTime.Value;
    this.SaveDynamicReplaceSkillID(characterUnit, skillIndex, newSkillID);
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, newSkillID, characterUnit, stopCurAbility);
    this._skillShowUIMap[skillIndex] = showUI;
    this.StartDelayReset(characterUnit, skillIndex, timer);
    return true;
  }

  public bool NextSkillGroupID(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    bool showUI,
    float? overrideTime,
    bool stopCurAbility = false)
  {
    if (SkillManager.InvalidCaster((BeUnit) characterUnit))
      return false;
    int index = this.GetSkillIndex(characterUnit, skillIndex) + 1;
    int skillId;
    int timer;
    if (!characterUnit.GetSkillGroupIDByIndex(skillIndex, ref index, out skillId, out timer))
    {
      this.ResetSkillA1GroupByTime(characterUnit, skillIndex);
      return false;
    }
    if (overrideTime.HasValue)
      timer = (int) overrideTime.Value;
    this.SetSkillIndex(characterUnit, skillIndex, index);
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, skillId, characterUnit, stopCurAbility);
    this._skillShowUIMap[skillIndex] = showUI;
    this.StartDelayReset(characterUnit, skillIndex, timer);
    return true;
  }

  private void SetSkillIndex(CharacterUnit characterUnit, SkillIndex skillIndex, int value)
  {
    if (characterUnit == null)
      return;
    int uid = characterUnit.UID;
    Dictionary<SkillIndex, int> dictionary;
    if (this._skillIndexMap.TryGetValue(uid, out dictionary))
      dictionary[skillIndex] = value;
    else
      this._skillIndexMap[uid] = new Dictionary<SkillIndex, int>()
      {
        {
          skillIndex,
          value
        }
      };
  }

  private void SaveDynamicReplaceSkillID(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    int value)
  {
    if (characterUnit == null)
      return;
    int uid = characterUnit.UID;
    Dictionary<SkillIndex, int> dictionary;
    if (this._dynamicReplaceSKillID.TryGetValue(uid, out dictionary))
      dictionary[skillIndex] = value;
    else
      this._dynamicReplaceSKillID[uid] = new Dictionary<SkillIndex, int>()
      {
        {
          skillIndex,
          value
        }
      };
  }

  private int GetDynamicReplaceSkillID(CharacterUnit characterUnit, SkillIndex skillIndex)
  {
    if (characterUnit == null)
      return -1;
    int uid = characterUnit.UID;
    Dictionary<SkillIndex, int> dictionary;
    return this._dynamicReplaceSKillID != null && this._dynamicReplaceSKillID.TryGetValue(uid, out dictionary) ? CollectionExtensions.GetValueOrDefault<SkillIndex, int>((IReadOnlyDictionary<SkillIndex, int>) dictionary, skillIndex, -1) : -1;
  }

  private int GetSkillIndex(CharacterUnit characterUnit, SkillIndex skillIndex)
  {
    if (characterUnit == null)
      return -1;
    int uid = characterUnit.UID;
    Dictionary<SkillIndex, int> dictionary;
    return this._skillIndexMap != null && this._skillIndexMap.TryGetValue(uid, out dictionary) ? CollectionExtensions.GetValueOrDefault<SkillIndex, int>((IReadOnlyDictionary<SkillIndex, int>) dictionary, skillIndex, -1) : -1;
  }

  private void RestSkillIndex(CharacterUnit characterUnit, SkillIndex skillIndex)
  {
    Dictionary<SkillIndex, int> dictionary;
    if (characterUnit == null || !this._skillIndexMap.TryGetValue(characterUnit.UID, out dictionary))
      return;
    dictionary[skillIndex] = -1;
  }

  private void StartDelayReset(CharacterUnit characterUnit, SkillIndex skillIndex, int timer)
  {
    bool flag;
    if (!this._skillShowUIMap.TryGetValue(skillIndex, out flag))
      flag = true;
    Dictionary<SkillIndex, CoroutineHandle> dictionary;
    if (this._skillTimerMap.TryGetValue(characterUnit.ExcelID, out dictionary))
    {
      CoroutineHandle handle;
      if (dictionary.TryGetValue(skillIndex, out handle))
        Timing.KillCoroutines(handle);
    }
    else
    {
      dictionary = new Dictionary<SkillIndex, CoroutineHandle>();
      this._skillTimerMap[characterUnit.ExcelID] = dictionary;
    }
    BeUnit beUnit = (BeUnit) characterUnit;
    SkillIndex skillIndex1 = SkillIndex.Skill_R;
    if (skillIndex == SkillIndex.Skill_R)
    {
      characterUnit = (CharacterUnit) Singleton<TeamManager>.GetInstance().TeamUnit;
      skillIndex1 = SkillIndex.Skill_R1;
    }
    if (flag)
    {
      if (timer > 0)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex, float>(nameof (StartDelayReset), beUnit, skillIndex1, (float) timer / 1000f);
        dictionary[skillIndex] = Timing.CallDelayed((float) timer / 1000f, (Action) (() => this.ResetSkillA1GroupByTime(characterUnit, skillIndex)));
      }
      else
      {
        if (timer != 0)
          return;
        this.ResetSkillA1GroupByTime(characterUnit, skillIndex);
      }
    }
    else
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", beUnit, skillIndex1);
      if (timer > 0)
      {
        dictionary[skillIndex] = Timing.CallDelayed((float) timer / 1000f, (Action) (() => this.ResetSkillA1GroupByTime(characterUnit, skillIndex)));
      }
      else
      {
        if (timer != 0)
          return;
        this.ResetSkillA1GroupByTime(characterUnit, skillIndex);
      }
    }
  }

  public void CloseAllSwitchTimeImage(CharacterUnit characterUnit)
  {
    foreach (KeyValuePair<int, Dictionary<SkillIndex, CoroutineHandle>> skillTimer in this._skillTimerMap)
    {
      foreach (KeyValuePair<SkillIndex, CoroutineHandle> keyValuePair in skillTimer.Value)
      {
        if (keyValuePair.Key == SkillIndex.Skill_R)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit, SkillIndex.Skill_R1);
        else
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", (BeUnit) characterUnit, keyValuePair.Key);
      }
    }
  }

  public void ResetAllSwitchTimeImage(CharacterUnit characterUnit)
  {
    foreach (KeyValuePair<int, Dictionary<SkillIndex, CoroutineHandle>> skillTimer in this._skillTimerMap)
    {
      if (skillTimer.Key == characterUnit.ExcelID)
      {
        foreach (KeyValuePair<SkillIndex, CoroutineHandle> keyValuePair in skillTimer.Value)
        {
          if (keyValuePair.Key == SkillIndex.Skill_R)
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("OpenSwitchTimeImage", (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit, SkillIndex.Skill_R1);
          else
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("OpenSwitchTimeImage", (BeUnit) characterUnit, keyValuePair.Key);
        }
      }
    }
  }

  private void ResetSkillA1GroupByTime(CharacterUnit characterUnit, SkillIndex skillIndex)
  {
    CharacterUnit charaUnit = characterUnit;
    if (skillIndex == SkillIndex.Skill_R)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit, SkillIndex.Skill_R1);
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", (BeUnit) characterUnit, skillIndex);
    this.RestSkillIndex(characterUnit, skillIndex);
    if (charaUnit == null || charaUnit.Invalid())
      return;
    int skillGroupBaseId = charaUnit.GetSkillGroupBaseID(skillIndex);
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, skillGroupBaseId, charaUnit);
  }

  public bool ReplaceBattleCharacterSkill(
    int index,
    SkillIndex skillIndex,
    ref int oldSkillID,
    ref int newSkillID)
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character.Invalid())
      return false;
    int[] skillReserve = character.characterSht.Skill_Reserve;
    if (index < 0 || index >= skillReserve.Length)
    {
      LogManager.BCLogError($"[技能替换出错] index out of skillGroup.Length index={index} {character.ExcelID}");
      return false;
    }
    newSkillID = skillReserve[index];
    if (oldSkillID == newSkillID)
    {
      LogManager.LogError($"@策划=》不能替换同一个技能 skillID={newSkillID}");
      return false;
    }
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, newSkillID, (CharacterUnit) character);
    return true;
  }

  public void ResetDefaultCharacterSkill(
    SkillIndex skillIndex,
    int oldSkillID,
    CharacterUnit characterUnit = null)
  {
    characterUnit = this.GetCurCharacterUnit(characterUnit);
    int skillId = characterUnit.GetSkillID(skillIndex);
    this.ReplaceCharacterSkill(skillIndex, skillId);
  }

  public void ReplaceCharacterSkill(
    SkillIndex skillIndex,
    int skillID,
    CharacterUnit charaUnit = null,
    bool stopCurAbility = false)
  {
    if (skillID == 0)
      return;
    AllSkillSht skillSht;
    if (SkillManager.CheckSkillIDBySheet(skillID, out skillSht))
    {
      LogManager.LogError($"@策划 [ReplaceCharacterSkill] Error ---> SkillIndex: {skillIndex}, ID: {skillID}");
    }
    else
    {
      charaUnit = this.GetCurCharacterUnit(charaUnit);
      if (SkillManager.InvalidCaster((BeUnit) charaUnit))
        return;
      SkillUnitBase outSkillUnit;
      if (!this.TryGetSkill(skillID, (BeUnit) charaUnit, out outSkillUnit))
        outSkillUnit = this.CreatSkillUnitBase(skillIndex, skillID, (BeUnit) charaUnit);
      if (outSkillUnit == null)
      {
        LogManager.LogError($"技能替换失败 skillIndex = {skillIndex}, newSkillID = {skillID}");
      }
      else
      {
        outSkillUnit.RuntimeType = skillIndex;
        Ability.AbilityStartType startType = SkillConfig.UpdateSkillAbilityStartType(skillID, skillIndex, skillSht.Interactive);
        if (skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_N2)
        {
          this.ReplaceSkillAbility(skillID, skillIndex, startType, skillIndex.ToString(), charaUnit, stopCurAbility);
          if (charaUnit != Singleton<CharacterManager>.instance.Character)
            return;
          this.OnChangeShootSkill(charaUnit, SkillBindFlag.BindBtn);
        }
        else
        {
          SkillAbility skillAbility = this.ReplaceSkillAbility(skillID, skillIndex, startType, skillID.ToString(), charaUnit, stopCurAbility);
          switch (skillIndex)
          {
            case SkillIndex.Skill_R:
              SkillManager.ReplaceTeamSkillR(skillID, charaUnit);
              break;
            case SkillIndex.Skill_QTE:
              SkillManager.ReplaceTeamSkillQTE(skillID, charaUnit);
              break;
          }
          if (charaUnit != Singleton<CharacterManager>.instance.Character)
            return;
          this.OnChangeCharacterSkill(charaUnit, SkillBindFlag.BindBtn);
          if (!SkillManager.SkillUIManager.ContainsSkillBtn(skillIndex))
            return;
          SkillManager.SkillUIManager.BindSkillButtonAsync(skillIndex, skillIndex, skillSht, skillID.ToString(), true, (BeUnit) charaUnit, SkillConfig.GetMainKeyCodeBySkillIndex(skillIndex), SkillConfig.GetSubKeyCodeBySkillIndex(skillIndex), (CallBack<SkillButtonUIBase>) (skillButtonUI =>
          {
            skillAbility.m_SkillButtonUI = skillButtonUI;
            this.AddSkillAbility(charaUnit, skillIndex, skillAbility);
          }));
        }
      }
    }
  }

  private static void ReplaceTeamSkillR(int skillID, CharacterUnit charaUnit)
  {
    if (charaUnit.IsNetworkedPlayer())
      return;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit == null || teamUnit.HasSkill(skillID))
        return;
      MultiRSkill multiRskill = Singleton<SkillManager>.GetInstance().Create<MultiRSkill>(skillID, (BeUnit) teamUnit);
      multiRskill._characterUnit = charaUnit;
      teamUnit.AddSkillAttr(skillID);
      SkillIndex typeByCharacterId = Singleton<TeamManager>.GetInstance().GetSkillTypeByCharacterID(charaUnit.ExcelID);
      multiRskill.RuntimeType = typeByCharacterId;
      Singleton<TeamManager>.GetInstance().ReplaceSkillR(typeByCharacterId, skillID);
    }
    else
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit == null || teamUnit.HasSkill(skillID))
        return;
      RSKill rsKill = Singleton<SkillManager>.GetInstance().Create<RSKill>(skillID, (BeUnit) teamUnit);
      teamUnit.AddSkillAttr(skillID);
      SkillIndex typeByCharacterId = Singleton<TeamManager>.GetInstance().GetSkillTypeByCharacterID(charaUnit.ExcelID);
      int num = (int) typeByCharacterId;
      rsKill.RuntimeType = (SkillIndex) num;
      Singleton<TeamManager>.GetInstance().ReplaceSkillR(typeByCharacterId, skillID);
    }
  }

  private static void ReplaceTeamSkillQTE(int skillID, CharacterUnit charaUnit)
  {
    if (charaUnit.IsNetworkedPlayer())
      return;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit == null || teamUnit.HasSkill(skillID))
        return;
      MultiQTESkill multiQteSkill = Singleton<SkillManager>.GetInstance().Create<MultiQTESkill>(skillID, (BeUnit) teamUnit);
      multiQteSkill._characterUnit = charaUnit;
      teamUnit.AddSkillAttr(skillID);
      SkillIndex typeByCharacterId = Singleton<TeamManager>.GetInstance().GetSkillQTETypeByCharacterID(charaUnit.ExcelID);
      multiQteSkill.RuntimeType = typeByCharacterId;
      Singleton<TeamManager>.GetInstance().ReplaceSkillQTE(typeByCharacterId, skillID);
    }
    else
    {
      TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
      if (teamUnit == null || teamUnit.HasSkill(skillID))
        return;
      QteSkill qteSkill = Singleton<SkillManager>.GetInstance().Create<QteSkill>(skillID, (BeUnit) teamUnit);
      teamUnit.AddSkillAttr(skillID);
      SkillIndex typeByCharacterId = Singleton<TeamManager>.GetInstance().GetSkillQTETypeByCharacterID(charaUnit.ExcelID);
      int num = (int) typeByCharacterId;
      qteSkill.RuntimeType = (SkillIndex) num;
      Singleton<TeamManager>.GetInstance().ReplaceSkillQTE(typeByCharacterId, skillID);
    }
  }

  public void TryStartSkillAbility(SkillIndex skillIndex, CharacterUnit beUnit = null)
  {
    beUnit = this.GetCurCharacterUnit(beUnit);
    beUnit?.TryStartSkillAbility(skillIndex);
  }

  public void ForceStartSkillAbility(SkillIndex skillIndex, CharacterUnit beUnit = null)
  {
    beUnit = this.GetCurCharacterUnit(beUnit);
    beUnit?.ForceStartSkillAbility(skillIndex);
  }

  private bool CheckSkillID(int skillId, SkillIndex skillIndex) => skillId == 0;

  public void AddCharacterSkill(
    BeUnit beUnit,
    SkillIndex skillIndex,
    SkillIndex buttonSkillIndex,
    int skillID,
    SkillBindFlag skillBindFlag = SkillBindFlag.BtnActive,
    string inputNames = null)
  {
    AllSkillSht skillSht;
    if (SkillManager.CheckSkillIDBySheet(skillID, out skillSht))
      return;
    if (skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_N2)
    {
      LogManager.LogError($"[AddCharacterSkill] 接口不支持普攻{skillIndex}");
    }
    else
    {
      if (inputNames == null)
        inputNames = skillID.ToString();
      SkillAbility skillAbility1;
      switch (skillIndex)
      {
        case SkillIndex.Skill_A4:
          skillAbility1 = this.CreateSkillAbility<SkillDash>(skillIndex, skillSht, inputNames, (CharacterUnit) beUnit);
          break;
        case SkillIndex.Skill_AC:
          skillAbility1 = this.CreateSkillAbility<SkillReloadAmmoAbility>(skillIndex, skillSht, inputNames, (CharacterUnit) beUnit);
          break;
        default:
          skillAbility1 = this.CreateSkillAbility<SkillAbility>(skillIndex, skillSht, inputNames, (CharacterUnit) beUnit);
          break;
      }
      SkillAbility skillAbility2 = skillAbility1;
      if (skillAbility2 == null)
        return;
      if (skillBindFlag.HasFlag((Enum) SkillBindFlag.ButtonUp))
        skillAbility2.StartType = Ability.AbilityStartType.ButtonUp;
      if (skillBindFlag.HasFlag((Enum) SkillBindFlag.AddAttr))
        beUnit.AddSkillAttr(skillID);
      this.AddSkillAbility((CharacterUnit) beUnit, skillIndex, skillAbility2);
      this.TryBindBtn(beUnit, skillIndex, buttonSkillIndex, skillBindFlag, inputNames, skillSht, skillAbility2);
    }
  }

  private void TryBindBtn(
    BeUnit beUnit,
    SkillIndex skillIndex,
    SkillIndex buttonSkillIndex,
    SkillBindFlag skillBindFlag,
    string inputNames,
    AllSkillSht skillSht,
    SkillAbility skillAbility)
  {
    if (skillBindFlag.HasFlag((Enum) SkillBindFlag.BindBtn))
    {
      bool isBtnActive = skillBindFlag.HasFlag((Enum) SkillBindFlag.BtnActive);
      bool flag = beUnit.ExcelID == Singleton<TeamManager>.GetInstance().MechaID && !(beUnit is TempCharacterUnit);
      if (((!flag ? 0 : (skillBindFlag.HasFlag((Enum) SkillBindFlag.MechaBtn) ? 1 : 0)) | (skillIndex != SkillIndex.Skill_ExitTransform || flag ? (false ? 1 : 0) : (!beUnit.HasState(StateFlag.SkillTransform) ? 1 : 0))) != 0)
        isBtnActive = false;
      skillAbility.Initialize((CharacterUnit) beUnit);
      if (!beUnit.IsLocalPlayer())
        return;
      SkillManager.SkillUIManager.BindSkillButtonAsync(skillIndex, buttonSkillIndex, skillSht, inputNames, isBtnActive, beUnit, SkillConfig.GetMainKeyCodeBySkillIndex(buttonSkillIndex), SkillConfig.GetSubKeyCodeBySkillIndex(buttonSkillIndex), (CallBack<SkillButtonUIBase>) (skillButtonUI =>
      {
        skillAbility.m_SkillButtonUI = skillButtonUI;
        SkillUnitBase skillUnit;
        if (!SkillUnitBase.TryGetCharacterSkillUnit(skillAbility.m_SkillId, (CharacterUnit) beUnit, skillIndex, out skillUnit))
          return;
        skillUnit.SkillButtonUI = skillButtonUI;
      }));
    }
    else
      skillAbility.Initialize((CharacterUnit) beUnit);
  }

  private SkillAbility AddCharacterShootSkill(
    SkillIndex skillIndex,
    int fireSkillID,
    string inputNames,
    CharacterUnit characterUnit)
  {
    characterUnit = this.GetCurCharacterUnit(characterUnit);
    return (SkillAbility) this.CreateShootAbility(skillIndex, fireSkillID, inputNames, characterUnit);
  }

  public void StopSkillByOriginCreate(BeUnit beUnit)
  {
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      SkillUnitBase skillUnitBase = this.AllUnit[index];
      if (skillUnitBase.SkillRunning && skillUnitBase.OriginCreate == beUnit)
        skillUnitBase.SkillInterrupt();
    }
  }

  private SkillAbility CreateSkillAbility<T>(
    SkillIndex skillIndex,
    AllSkillSht skillSht,
    string inputName,
    CharacterUnit characterUnit = null)
    where T : SkillAbility
  {
    characterUnit = this.GetCurCharacterUnit(characterUnit);
    if (SkillManager.InvalidCaster((BeUnit) characterUnit))
      return (SkillAbility) null;
    UltimateCharacterLocomotion locomotion;
    if (!this.GetLocomotion(characterUnit, out locomotion))
      return (SkillAbility) null;
    bool flag = true;
    SkillAbility skillAbility = characterUnit.GetSkillAbility(skillIndex);
    if (skillAbility == null)
      skillAbility = (SkillAbility) AbilityBuilder.AddAbility(locomotion, typeof (T));
    else
      flag = skillAbility.m_SkillId != skillSht.ID;
    if (flag)
    {
      Ability.AbilityStartType abilityStartType = SkillConfig.UpdateSkillAbilityStartType(skillSht.ID, skillIndex, skillSht.Interactive);
      skillAbility.StartType = abilityStartType;
      skillAbility.m_SkillId = skillSht.ID;
      skillAbility.StopType = Ability.AbilityStopType.Automatic;
      skillAbility.m_SkillIndex = skillIndex;
      skillAbility.States = new Opsive.UltimateCharacterController.StateSystem.State[0];
      if (inputName != null)
        skillAbility.InputNames = new string[1]{ inputName };
    }
    return skillAbility;
  }

  private SkillAbility ReplaceSkillAbility(
    int newSkillID,
    SkillIndex skillIndex,
    Ability.AbilityStartType startType,
    string inputName,
    CharacterUnit characterUnit = null,
    bool stopCurAbility = false)
  {
    characterUnit = this.GetCurCharacterUnit(characterUnit);
    if (SkillManager.InvalidCaster((BeUnit) characterUnit))
      return (SkillAbility) null;
    UltimateCharacterLocomotion locomotion;
    if (!this.GetLocomotion(characterUnit, out locomotion))
      return (SkillAbility) null;
    bool flag = true;
    SkillAbility skillAbility = characterUnit.GetSkillAbility(skillIndex);
    if (skillAbility == null)
    {
      switch (skillIndex)
      {
        case SkillIndex.Skill_N:
        case SkillIndex.Skill_N2:
          skillAbility = (SkillAbility) AbilityBuilder.AddAbility(locomotion, typeof (SkillAutoFire));
          break;
        case SkillIndex.Skill_A4:
          skillAbility = (SkillAbility) AbilityBuilder.AddAbility(locomotion, typeof (SkillDash));
          break;
        case SkillIndex.Skill_AC:
          skillAbility = (SkillAbility) AbilityBuilder.AddAbility(locomotion, typeof (SkillReloadAmmoAbility));
          break;
        default:
          skillAbility = (SkillAbility) AbilityBuilder.AddAbility(locomotion, typeof (SkillAbility));
          break;
      }
    }
    else
    {
      if (stopCurAbility)
        locomotion.TryStopAbility((Ability) skillAbility, true);
      flag = skillAbility.m_SkillId != newSkillID;
    }
    if (flag)
    {
      skillAbility.Enabled = true;
      skillAbility.StartType = startType;
      skillAbility.m_SkillId = newSkillID;
      skillAbility.StopType = Ability.AbilityStopType.Automatic;
      skillAbility.m_SkillIndex = skillIndex;
      skillAbility.States = new Opsive.UltimateCharacterController.StateSystem.State[0];
      if (inputName != null)
        skillAbility.InputNames = new string[1]{ inputName };
      skillAbility.Initialize(characterUnit);
      this.AddSkillAbility(characterUnit, skillIndex, skillAbility);
      characterUnit.ReplaceSkill(skillIndex, newSkillID);
    }
    if (skillIndex == SkillIndex.Skill_N)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillAbility>((object) characterUnit, "ChangeAbility", skillAbility);
    return skillAbility;
  }

  public void ReBindSkillButton(SkillAbility skillAbility, CharacterUnit beUnit, int skillID)
  {
    SkillIndex skillIndex = skillAbility.m_SkillIndex;
    AllSkillSht skillSht;
    if (SkillManager.CheckSkillIDBySheet(skillID, out skillSht))
    {
      LogManager.LogError($"@策划 [ReBindSkillButton] Error ---> SkillIndex: {skillIndex}, ID: {skillID}");
    }
    else
    {
      if (!SkillManager.SkillUIManager.ContainsSkillBtn(skillIndex))
        return;
      string inputName = skillID.ToString();
      if (!beUnit.IsLocalPlayer())
        return;
      SkillManager.SkillUIManager.BindSkillButtonAsync(skillIndex, skillIndex, skillSht, inputName, true, (BeUnit) beUnit, SkillConfig.GetMainKeyCodeBySkillIndex(skillIndex), SkillConfig.GetSubKeyCodeBySkillIndex(skillIndex), (CallBack<SkillButtonUIBase>) (skillButtonUI =>
      {
        skillAbility.m_SkillButtonUI = skillButtonUI;
        skillAbility.InputNames = new string[1]{ inputName };
        this.AddSkillAbility(beUnit, skillIndex, skillAbility);
      }));
    }
  }

  private SkillAutoFire CreateShootAbility(
    SkillIndex skillIndex,
    int skillID,
    string inputName,
    CharacterUnit characterUnit)
  {
    AllSkillSht skillSht;
    if (SkillManager.CheckSkillIDBySheet(skillID, out skillSht))
      return (SkillAutoFire) null;
    characterUnit = this.GetCurCharacterUnit(characterUnit);
    UltimateCharacterLocomotion locomotion;
    if (!this.GetLocomotion(characterUnit, out locomotion))
      return (SkillAutoFire) null;
    bool flag = true;
    SkillAutoFire shootAbility = (SkillAutoFire) characterUnit.GetSkillAbility(skillIndex);
    if (shootAbility == null)
      shootAbility = (SkillAutoFire) AbilityBuilder.AddAbility(locomotion, typeof (SkillAutoFire));
    else
      flag = shootAbility.m_SkillId != skillID;
    if (flag)
    {
      shootAbility.StartType = Ability.AbilityStartType.ButtonDownContinuous;
      shootAbility.StopType = Ability.AbilityStopType.ButtonUp;
      shootAbility.State = "Fire1";
      shootAbility.AbilityIndexParameter = -1;
      shootAbility.m_SkillId = skillID;
      shootAbility.m_SkillIndex = skillIndex;
      if (inputName != null)
        shootAbility.InputNames = new string[1]{ inputName };
      shootAbility.Initialize(characterUnit);
    }
    if (characterUnit.IsLocalPlayer())
      SkillManager.SkillUIManager.BindFireButtonAsync(skillIndex, inputName, skillSht, (SkillAbility) shootAbility);
    this.AddSkillAbility(characterUnit, skillIndex, (SkillAbility) shootAbility);
    return shootAbility;
  }

  public void ReplaceReloadSkill(CharacterUnit characterUnit, int skillID)
  {
    UltimateCharacterLocomotion characterLocomotion = characterUnit.beObject.CharacterLocomotion;
    SkillReloadAmmoAbility reloadAmmoAbility = characterLocomotion.GetAbility<SkillReloadAmmoAbility>() ?? (SkillReloadAmmoAbility) AbilityBuilder.AddAbility(characterLocomotion, typeof (SkillReloadAmmoAbility));
    reloadAmmoAbility.m_SkillId = skillID;
    reloadAmmoAbility.m_SkillIndex = SkillIndex.Skill_AC;
    reloadAmmoAbility.States = new Opsive.UltimateCharacterController.StateSystem.State[0];
    reloadAmmoAbility.InputNames = new string[1]
    {
      skillID.ToString()
    };
    reloadAmmoAbility.Initialize(characterUnit);
  }

  private void AddSkillAbility(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    SkillAbility skillAbility)
  {
    this.UpdateSkillMapping(skillIndex, skillAbility.m_SkillId);
    characterUnit.AddSkillAbility(skillIndex, skillAbility);
  }

  private static bool TestQTE(
    SkillConfig.CustomKeyboardType customKeyboardType,
    out KeyCode mainKeyCodeBySkillIndex)
  {
    if (customKeyboardType == SkillConfig.CustomKeyboardType.Skill_Team_QTE1)
    {
      mainKeyCodeBySkillIndex = KeyCode.J;
      return true;
    }
    if (customKeyboardType == SkillConfig.CustomKeyboardType.Skill_Team_QTE2)
    {
      mainKeyCodeBySkillIndex = KeyCode.K;
      return true;
    }
    mainKeyCodeBySkillIndex = KeyCode.None;
    return false;
  }

  public CharacterUnit GetCurCharacterUnit(CharacterUnit characterUnit)
  {
    return characterUnit ?? (CharacterUnit) Singleton<CharacterManager>.instance.Character;
  }

  private BeUnit GetCurCharacterUnit(BeUnit characterUnit)
  {
    return characterUnit ?? (BeUnit) Singleton<CharacterManager>.instance.Character;
  }

  private bool GetLocomotion(
    CharacterUnit characterUnit,
    out UltimateCharacterLocomotion locomotion)
  {
    locomotion = (UltimateCharacterLocomotion) null;
    if (characterUnit == null || (UnityEngine.Object) characterUnit.beObject == (UnityEngine.Object) null || (UnityEngine.Object) characterUnit.beObject.CharacterLocomotion == (UnityEngine.Object) null)
      return false;
    locomotion = characterUnit.beObject.CharacterLocomotion;
    return true;
  }

  private static bool InvalidCaster(BeUnit caster)
  {
    return caster == null || caster.IsDead || caster.isDestroyed;
  }

  public void AddData(int excelID, DSkillData dSkillData)
  {
    this.DataBaseGroup.AddData(excelID, (DDataBase) dSkillData);
  }

  public DSkillData GetData(int excelID) => (DSkillData) this.DataBaseGroup.GetData(excelID);

  private DSkillData SyncLoadSkillData(int excelID)
  {
    string skillScriptablePath = AssetPathUtility.GetSkillScriptablePath(excelID);
    DSkillData dskillData = ResourceManager.LoadAssetSync<DSkillData>(skillScriptablePath);
    if (!((UnityEngine.Object) dskillData == (UnityEngine.Object) null))
      return dskillData;
    LogManager.LogError($"获取Skill配置失败{excelID} path{skillScriptablePath}, 请记得上传！！！");
    return (DSkillData) null;
  }

  private async UniTask<DDataBase> ASyncLoadSkillData(int excelID)
  {
    return (DDataBase) await ResourceManager.LoadAssetsAsync<DSkillData>(AssetPathUtility.GetSkillScriptablePath(excelID));
  }

  public async UniTask<bool> PreLoad(int excelID)
  {
    SkillManager skillManager = this;
    return skillManager.DataBaseGroup != null && await skillManager.DataBaseGroup.PreloadAsync(excelID);
  }

  public void OnChangeShootSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag)
  {
    this._changeSkill = this.GetChangeType(characterUnit, true);
    this._changeSkill.ChangeSkill(characterUnit, skillBindFlag);
  }

  public void OnChangeCharacterSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag)
  {
    this._changeSkill = this.GetChangeType(characterUnit);
    this._changeSkill.ChangeBefore();
    this._changeSkill.ChangeSkill(characterUnit, skillBindFlag);
  }

  public void ChangeMechSkillIfNeed(CharacterUnit characterUnit, SkillBindFlag skillBindFlag)
  {
    if (SkillManager.mechaID != characterUnit.ExcelID && !characterUnit.IsNetworkedMecha())
      return;
    this.ChangeMechaRSkill(characterUnit, skillBindFlag | SkillBindFlag.BtnActive);
    this.ChangeMechaReplaceSkill(characterUnit);
  }

  public void ChangeShootSkill(CharacterUnit characterUnit)
  {
    foreach ((SkillIndex skillIndex, int num, string inputNames) in this.GetFireSkill(characterUnit))
    {
      if (!SkillManager.CheckSkillIndexIsShootSkill(skillIndex) && !this.CheckSkillButton(num, skillIndex))
        this.AddCharacterShootSkill(skillIndex, num, inputNames, characterUnit);
    }
  }

  public void ChangeFlyDown(CharacterUnit characterUnit)
  {
    if (characterUnit.IsNetworkedPlayer() || (UnityEngine.Object) characterUnit.beObject == (UnityEngine.Object) null)
      return;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    AnimatorMonitor animatorMonitor = characterUnit.beObject.AnimatorMonitor;
    if (characterUnit != character || (UnityEngine.Object) animatorMonitor == (UnityEngine.Object) null)
      return;
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_Slide, animatorMonitor.HasStatus(BlockModify.LockFly), SkillUIManager.ActiveControlFlag.SkillFly);
    GameObject btnUI;
    if (!Singleton<SkillUIManager>.GetInstance().TryGetBtnObjBySkillIndex(SkillIndex.Skill_Jump, out btnUI))
      return;
    btnUI.UICustomActive(Singleton<GameSettingManager>.instance.IsShowSkillIndex(SkillIndex.Skill_Jump));
  }

  public void ChangeDefaultSkills(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, int skillID, SkillBindFlag skillBindFlag1) in this.GetDefaultSkills(characterUnit))
    {
      if (this.CheckSkillButton(skillID, skillIndex))
      {
        SkillManager.HideOnButton(skillIndex, false);
      }
      else
      {
        SkillManager.HideOnButton(skillIndex, true);
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, skillIndex, skillID, skillBindFlag2);
      }
    }
  }

  public void ChangeNormalSkill(CharacterUnit characterUnit)
  {
    foreach ((SkillIndex skillIndex, int skillID, SkillBindFlag skillBindFlag) in this.GetNormalSkill(characterUnit))
    {
      if (!this.CheckSkillButton(skillID, skillIndex))
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, skillIndex, skillID, skillBindFlag);
    }
  }

  public void ChangeMechaSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, int skillID, SkillBindFlag skillBindFlag1) in this.GetMechaSkill(characterUnit))
    {
      if (this.CheckSkillButton(skillID, skillIndex))
      {
        SkillManager.HideOnButton(skillIndex, false);
      }
      else
      {
        SkillManager.HideOnButton(skillIndex, true);
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        if (skillIndex == SkillIndex.Skill_M)
          skillBindFlag2 &= ~SkillBindFlag.BindBtn;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, skillIndex, skillID, skillBindFlag2);
      }
    }
  }

  private static void HideOnButton(SkillIndex skillIndex, bool active)
  {
    GameObject btnUI;
    if (!SkillManager.SkillUIManager.TryGetBtnObjBySkillIndex(skillIndex, out btnUI))
      return;
    btnUI.CustomActive(active && SkillManager.SkillUIManager.ButtonCanUse(skillIndex));
  }

  private void ChangeMechaRSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, SkillIndex buttonSkillIndex, int skillID, SkillBindFlag skillBindFlag1) in this.GetMechaRSkill(characterUnit))
    {
      if (!this.CheckSkillButton(skillID, skillIndex))
      {
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, buttonSkillIndex, skillID, skillBindFlag2);
      }
    }
  }

  private void ChangeMechaReplaceSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, int skillID, SkillBindFlag skillBindFlag1) in this.GetMechaReplaceSkill(characterUnit))
    {
      if (!this.CheckSkillButton(skillID, skillIndex))
      {
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, skillIndex, skillID, skillBindFlag2);
      }
    }
  }

  public void ChangeSkillT(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    if (characterUnit.IsNetworkedPlayer())
      return;
    foreach ((SkillIndex skillIndex, int num, SkillBindFlag skillBindFlag1, string inputNames) in this.GetSkillT(characterUnit))
    {
      if (this.CheckSkillID(num, skillIndex))
      {
        SkillManager.HideOnButton(skillIndex, false);
      }
      else
      {
        SkillManager.HideOnButton(skillIndex, true);
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, skillIndex, num, skillBindFlag2, inputNames);
      }
    }
  }

  public void ChangeSkillR(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, SkillIndex buttonSkillIndex, int num, SkillBindFlag skillBindFlag1, string inputNames) in this.GetTeamSkillR(characterUnit))
    {
      if (!this.CheckSkillID(num, skillIndex))
      {
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, buttonSkillIndex, num, skillBindFlag2, inputNames);
      }
    }
  }

  public void ChangeSkillQTE(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    foreach ((SkillIndex skillIndex, SkillIndex buttonSkillIndex, int num, SkillBindFlag skillBindFlag1, string inputNames) in this.GetTeamSkillQTE(characterUnit))
    {
      if (!this.CheckSkillID(num, skillIndex))
      {
        SkillBindFlag skillBindFlag2 = skillBindFlag1 | skillBindFlag;
        this.AddCharacterSkill((BeUnit) characterUnit, skillIndex, buttonSkillIndex, num, skillBindFlag2, inputNames);
      }
    }
  }

  public void ChangeSkillExitTransform(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    int skillId = characterUnit.GetSkillID(SkillIndex.Skill_ExitTransform);
    if (this.CheckSkillID(skillId, SkillIndex.Skill_ExitTransform))
    {
      GameObject btnUI;
      if (!Singleton<SkillUIManager>.instance.TryGetBtnObjBySkillIndex(SkillIndex.Skill_ExitTransform, out btnUI))
        return;
      btnUI.CustomActive(false);
    }
    else
    {
      SkillBindFlag skillBindFlag1 = SkillBindFlag.BtnActive | skillBindFlag;
      this.AddCharacterSkill((BeUnit) characterUnit, SkillIndex.Skill_ExitTransform, SkillIndex.Skill_ExitTransform, skillId, skillBindFlag1);
    }
  }

  public void ChangeSkillA4(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    int skillId = characterUnit.GetSkillID(SkillIndex.Skill_A4);
    SkillBindFlag skillBindFlag1 = SkillBindFlag.BtnActive | skillBindFlag;
    this.AddCharacterSkill((BeUnit) characterUnit, SkillIndex.Skill_A4, SkillIndex.Skill_A4, skillId, skillBindFlag1);
  }

  public void ChangeSkillDoubleJump(CharacterUnit characterUnit, SkillBindFlag skillBindFlag = SkillBindFlag.None)
  {
    int skillId = characterUnit.GetSkillID(SkillIndex.Skill_DoubleJump);
    SkillBindFlag skillBindFlag1 = SkillBindFlag.BtnActive | skillBindFlag;
    this.AddCharacterSkill((BeUnit) characterUnit, SkillIndex.Skill_DoubleJump, SkillIndex.Skill_Jump, skillId, skillBindFlag1);
  }

  private IEnumerable<(SkillIndex, int, string)> GetFireSkill(CharacterUnit characterUnit)
  {
    yield return (SkillIndex.Skill_N, characterUnit.GetSkillID(SkillIndex.Skill_N), SkillIndex.Skill_N.ToString());
  }

  private IEnumerable<(SkillIndex, int, SkillBindFlag)> GetDefaultSkills(CharacterUnit characterUnit)
  {
    yield return (SkillIndex.Skill_A1, characterUnit.GetSkillID(SkillIndex.Skill_A1), SkillBindFlag.BtnActive);
    yield return (SkillIndex.Skill_A4, characterUnit.GetSkillID(SkillIndex.Skill_A4), SkillBindFlag.BtnActive);
    int skillId = characterUnit.GetSkillID(SkillIndex.Skill_AC);
    FrameSht frameSht = characterUnit.frameSht ?? Singleton<ExcelDataLoader>.instance.Get<FrameSht>(characterUnit.frameID);
    if (frameSht != null)
    {
      SkillBindFlag skillBindFlag = frameSht.DisableReload ? SkillBindFlag.None : SkillBindFlag.BtnActive;
      yield return (SkillIndex.Skill_AC, skillId, skillBindFlag);
    }
    yield return (SkillIndex.Skill_A5, characterUnit.GetSkillID(SkillIndex.Skill_A5), SkillBindFlag.BtnActive);
  }

  private IEnumerable<(SkillIndex, int, SkillBindFlag)> GetNormalSkill(CharacterUnit characterUnit)
  {
    yield return (SkillIndex.Skill_DoubleJump, characterUnit.GetSkillID(SkillIndex.Skill_DoubleJump), SkillBindFlag.None);
    yield return (SkillIndex.Skill_QTE, characterUnit.GetSkillID(SkillIndex.Skill_QTE), SkillBindFlag.None);
    yield return (SkillIndex.Skill_ChargeJump, characterUnit.GetSkillID(SkillIndex.Skill_ChargeJump), SkillBindFlag.None);
    yield return (SkillIndex.Skill_R, characterUnit.GetSkillID(SkillIndex.Skill_R), SkillBindFlag.None);
  }

  private IEnumerable<(SkillIndex, int, SkillBindFlag)> GetMechaSkill(CharacterUnit characterUnit)
  {
    bool flag = characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID;
    int mechaSkillId = Singleton<TeamManager>.GetInstance().MechaSkillID;
    yield return (SkillIndex.Skill_M, flag ? 0 : mechaSkillId, SkillBindFlag.None);
  }

  private IEnumerable<(SkillIndex, SkillIndex, int, SkillBindFlag)> GetMechaRSkill(
    CharacterUnit characterUnit)
  {
    yield return (SkillIndex.Skill_R4, SkillIndex.Skill_R1, characterUnit.GetSkillID(SkillIndex.Skill_R), SkillBindFlag.BindBtn);
  }

  private IEnumerable<(SkillIndex, int, SkillBindFlag)> GetMechaReplaceSkill(
    CharacterUnit characterUnit)
  {
    yield return (SkillIndex.Skill_Replace, characterUnit.GetSkillID(SkillIndex.Skill_Replace), SkillBindFlag.ButtonUp);
  }

  private IEnumerable<(SkillIndex, int, SkillBindFlag, string)> GetSkillT(
    CharacterUnit characterUnit)
  {
    int[] team = Singleton<TeamManager>.GetInstance().GetOriTeam();
    for (int i = 0; i < team.Length; ++i)
      yield return this.GetSkillT(TeamManager.Skill_T_Array[i], team[i]);
  }

  private (SkillIndex, int, SkillBindFlag, string) GetSkillT(SkillIndex skillIndex, int characterID)
  {
    SkillBindFlag skillBindFlag = SkillBindFlag.AddAttr;
    if (SkillManager.SkillUIManager.CheckBtnActive(characterID))
      skillBindFlag |= SkillBindFlag.BtnActive;
    int skillReplaceId = this.GetSkillReplaceID(characterID);
    return (skillIndex, skillReplaceId, skillBindFlag, characterID.ToString());
  }

  private int GetSkillReplaceID(int characterID)
  {
    if (characterID == 0)
      return 0;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    return unitByExcelId == null ? 0 : unitByExcelId.GetSkillID(SkillIndex.Skill_Replace);
  }

  private IEnumerable<(SkillIndex, SkillIndex, int, SkillBindFlag, string)> GetTeamSkillR(
    CharacterUnit characterUnit)
  {
    int[] team = Singleton<TeamManager>.GetInstance().GetOriTeam();
    for (int i = 0; i < team.Length; ++i)
    {
      (SkillIndex skillIndex1, int num, SkillBindFlag skillBindFlag, string str) = this.GetNormalSkill(i, team[i]);
      if (team[i] == characterUnit.ExcelID)
      {
        SkillIndex skillIndex2 = characterUnit.ExcelID != Singleton<TeamManager>.GetInstance().MechaID ? (team[i] != characterUnit.ExcelID ? SkillIndex.Skill_R2 : SkillIndex.Skill_R1) : skillIndex1;
        yield return (skillIndex1, skillIndex2, num, skillBindFlag, str);
      }
    }
  }

  private IEnumerable<(SkillIndex, SkillIndex, int, SkillBindFlag, string)> GetTeamSkillQTE(
    CharacterUnit characterUnit)
  {
    int[] team = Singleton<TeamManager>.GetInstance().GetOriTeam();
    for (int i = 0; i < team.Length; ++i)
    {
      (SkillIndex skillIndex, int num, SkillBindFlag skillBindFlag, string str) = this.GetSkillQTE(i, team[i]);
      yield return (skillIndex, skillIndex, num, skillBindFlag, str);
    }
  }

  private (SkillIndex, int, SkillBindFlag, string) GetNormalSkill(int index, int characterID)
  {
    int skillR = (int) TeamManager.Skill_R_Array[index];
    SkillBindFlag skillBindFlag = SkillBindFlag.AddAttr;
    if (SkillManager.SkillUIManager.CheckBtnActive(characterID))
      skillBindFlag |= SkillBindFlag.BtnActive;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    int skillIndex = this.GetSkillIndex(unitByExcelId, SkillIndex.Skill_R);
    int num1 = this.GetDynamicReplaceSkillID(unitByExcelId, SkillIndex.Skill_R);
    if (num1 == -1)
    {
      int skillId;
      num1 = unitByExcelId == null || skillIndex == -1 || !unitByExcelId.GetSkillGroupIDByIndex(SkillIndex.Skill_R, ref skillIndex, out skillId, out int _) ? this.GetCharacterSkillR(characterID) : skillId;
    }
    int num2 = num1;
    int num3 = (int) skillBindFlag;
    string str = num1.ToString();
    return ((SkillIndex) skillR, num2, (SkillBindFlag) num3, str);
  }

  private (SkillIndex, int, SkillBindFlag, string) GetSkillQTE(int index, int characterID)
  {
    int num1 = (int) TeamManager.Skill_QTE[index];
    SkillBindFlag skillBindFlag = SkillBindFlag.AddAttr;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    int skillIndex = this.GetSkillIndex(unitByExcelId, SkillIndex.Skill_QTE);
    int num2 = this.GetCharacterSkillQTE(characterID);
    int skillId;
    if (unitByExcelId != null && skillIndex != -1 && unitByExcelId.GetSkillGroupIDByIndex(SkillIndex.Skill_QTE, ref skillIndex, out skillId, out int _))
      num2 = skillId;
    int num3 = num2;
    int num4 = (int) skillBindFlag;
    string str = TeamManager.Skill_QTE_String[index];
    return ((SkillIndex) num1, num3, (SkillBindFlag) num4, str);
  }

  public int GetCharacterSkillR(int characterID)
  {
    if (characterID == 0)
      return 0;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    return unitByExcelId == null ? 0 : unitByExcelId.GetSkillGroupBaseID(SkillIndex.Skill_R);
  }

  public int GetCharacterSkillQTE(int characterID)
  {
    if (characterID == 0)
      return 0;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    return unitByExcelId == null ? 0 : unitByExcelId.GetSkillGroupBaseID(SkillIndex.Skill_QTE);
  }

  private IChangeSkill GetChangeType(CharacterUnit characterUnit, bool onlyShootSkill = false)
  {
    if (LevelManager.InCity)
      return (IChangeSkill) SkillManager.s_inCityChange;
    if (SkillManager.mechaID == characterUnit.ExcelID)
      return (IChangeSkill) SkillManager.s_mechaChange;
    return onlyShootSkill ? (IChangeSkill) SkillManager.s_shootSkillChange : (IChangeSkill) SkillManager.s_normalChange;
  }
}
