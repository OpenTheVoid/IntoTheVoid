// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventCharacterRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventCharacterRecord : IGameEvent
{
  private CharacterUnit _characterUnit;
  private float saveTimer;
  private bool hasPendingDamage;
  private CoroutineHandle damageStatisticsCoroutine;
  private const float DamageStatisticsInterval = 0.3f;
  private int lastSavedQuestMechaDamage;
  private int lastSavedQuestCharaDamage;
  private int cacheOpenCount;
  private int cacheDeadCount;
  private int cacheMechaDamage;
  private int cacheShootDamage;
  private int cacheSkillDamage;
  private int questCacheMechaDamage;
  private int questCacheCharaDamage;
  public static string str_quest_cat = "quest_杀敌统计";
  public static string int_任务非机甲累计对敌人造成伤害 = nameof (int_任务非机甲累计对敌人造成伤害);
  public static string int_任务机甲累计对敌人造成伤害 = nameof (int_任务机甲累计对敌人造成伤害);
  private Dictionary<int, int> cacheMechaBeDamage;
  private Dictionary<int, int> cacheCharaBeDamage;
  private Dictionary<int, int> cacheSkillRCount;
  private int cacheSkillMCount;
  private Dictionary<int, int> cacheSkillA5Count;
  private int cacheSkillA4Count;

  public override string GameEventTag => nameof (GameEventCharacterRecord);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._characterUnit = baseUnit as CharacterUnit;
    if (this._characterUnit == null)
      return;
    this.cacheMechaBeDamage = IDictionaryPool<int, int>.Get();
    this.cacheCharaBeDamage = IDictionaryPool<int, int>.Get();
    this.cacheSkillRCount = IDictionaryPool<int, int>.Get();
    this.cacheSkillA5Count = IDictionaryPool<int, int>.Get();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._characterUnit, "OnDeath", new Action(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this._characterUnit, "OnHitOtherAfter", new Action<DamageProcessInfo>(this.OnHitOtherRecord));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this._characterUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.OnBeHitRecord));
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) this._characterUnit, "OnSkillStart", new Action<SkillUnitBase>(this.OnSkillStartRecord));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this._characterUnit, "OnInteractSuccess", new Action<EntityUnit>(this.OnInteractSuccess));
    Opsive.Shared.Events.EventHandler.RegisterEvent("SendRecordBefore", new Action(this.SaveAll));
    GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.LateUpdate);
    this.damageStatisticsCoroutine = Timing.RunCoroutine(this.DamageStatisticsCoroutine());
  }

  public override void UnInit()
  {
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.LateUpdate);
    if (this.damageStatisticsCoroutine.IsValid)
      Timing.KillCoroutines(this.damageStatisticsCoroutine);
    this.questCacheMechaDamage = 0;
    this.questCacheCharaDamage = 0;
    this.SaveAll();
    IDictionaryPool<int, int>.Release(this.cacheMechaBeDamage);
    this.cacheMechaBeDamage = (Dictionary<int, int>) null;
    IDictionaryPool<int, int>.Release(this.cacheCharaBeDamage);
    this.cacheCharaBeDamage = (Dictionary<int, int>) null;
    IDictionaryPool<int, int>.Release(this.cacheSkillRCount);
    this.cacheSkillRCount = (Dictionary<int, int>) null;
    IDictionaryPool<int, int>.Release(this.cacheSkillA5Count);
    this.cacheSkillA5Count = (Dictionary<int, int>) null;
    if (this._characterUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._characterUnit, "OnDeath", new Action(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this._characterUnit, "OnHitOtherAfter", new Action<DamageProcessInfo>(this.OnHitOtherRecord));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this._characterUnit, "OnHitAfter", new Action<DamageProcessInfo>(this.OnBeHitRecord));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) this._characterUnit, "OnSkillStart", new Action<SkillUnitBase>(this.OnSkillStartRecord));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) this._characterUnit, "OnInteractSuccess", new Action<EntityUnit>(this.OnInteractSuccess));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("SendRecordBefore", new Action(this.SaveAll));
  }

  private void LateUpdate(float deltaTime)
  {
    this.saveTimer += deltaTime;
    if ((double) this.saveTimer < 60.0)
      return;
    this.saveTimer -= 60f;
    this.SaveAll();
  }

  private void SaveAll()
  {
    this.SaveOpenCount();
    this.SaveDeadCount();
    this.SaveDamage();
    this.SaveBeDamage();
    this.SaveSkillCount();
    this.FlushQuestDamageRecord();
  }

  private void FlushQuestDamageRecord()
  {
    if (this.questCacheMechaDamage != this.lastSavedQuestMechaDamage)
    {
      GameRecordManager.SaveRecord(GameEventCharacterRecord.str_quest_cat, GameEventCharacterRecord.int_任务机甲累计对敌人造成伤害, this.questCacheMechaDamage);
      this.lastSavedQuestMechaDamage = this.questCacheMechaDamage;
    }
    if (this.questCacheCharaDamage == this.lastSavedQuestCharaDamage)
      return;
    GameRecordManager.SaveRecord(GameEventCharacterRecord.str_quest_cat, GameEventCharacterRecord.int_任务非机甲累计对敌人造成伤害, this.questCacheCharaDamage);
    this.lastSavedQuestCharaDamage = this.questCacheCharaDamage;
  }

  private void OnInteractSuccess(EntityUnit unit)
  {
    BeUnit originalCreator = unit.OriginalCreator;
    if (!(originalCreator is InteractiveUnit))
      return;
    InteractorType? interactorType = Singleton<ExcelDataLoader>.instance.Get<InteractionSht>(originalCreator.ExcelID)?.InteractorType;
    if (!interactorType.HasValue || (interactorType ?? default) != InteractorType.Chest)
      return;
    ++this.cacheOpenCount;
  }

  private void SaveOpenCount()
  {
    GameRecordManager.SaveRecord("行为统计_收集宝箱的个数", "int_开箱次数", this.GetIntRecord("行为统计_收集宝箱的个数", "int_开箱次数") + this.cacheOpenCount);
    this.cacheOpenCount = 0;
  }

  private void OnDeath()
  {
    if (this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
      return;
    ++this.cacheDeadCount;
  }

  private void SaveDeadCount()
  {
    Dictionary<int, int> dictionaryIntIntRecord = this.GetDictionaryIntIntRecord("过关统计", "int_角色ID__int_角色死亡次数");
    int excelId = this._characterUnit.ExcelID;
    int num;
    if (dictionaryIntIntRecord.TryGetValue(excelId, out num))
      dictionaryIntIntRecord[excelId] = num + this.cacheDeadCount;
    else
      dictionaryIntIntRecord.Add(excelId, this.cacheDeadCount);
    GameRecordManager.SaveRecord("过关统计", "int_角色ID__int_角色死亡次数", dictionaryIntIntRecord);
    this.cacheDeadCount = 0;
  }

  private void OnHitOtherRecord(DamageProcessInfo damageProcessInfo)
  {
    if (!(damageProcessInfo.Receiver is EnemyUnit))
      return;
    int damage = (int) damageProcessInfo.damage;
    if (damage < 0)
    {
      LogManager.LogError($"GameEventCharacterRecord:OnHitOtherRecord 造成了负数的伤害{damage}");
    }
    else
    {
      this.hasPendingDamage = true;
      if (this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
        this.AddMechaDamage(damage);
      else if (damageProcessInfo.isShootSkill || damageProcessInfo.isReloadSkill)
        this.AddShootDamage(damage);
      else
        this.AddSkillDamage(damage);
    }
  }

  private IEnumerator<float> DamageStatisticsCoroutine()
  {
    while (true)
    {
      do
      {
        yield return Timing.WaitForSeconds(0.3f);
      }
      while (!this.hasPendingDamage);
      this.FlushQuestDamageRecord();
      QuestEvent.DamageStatistics();
      this.hasPendingDamage = false;
    }
  }

  private void AddMechaDamage(int value)
  {
    if (this.cacheMechaDamage > int.MaxValue - value)
      this.SaveMechaDamage();
    this.cacheMechaDamage += value;
    this.questCacheMechaDamage = this.questCacheMechaDamage > int.MaxValue - value ? int.MaxValue : this.questCacheMechaDamage + value;
  }

  private void AddShootDamage(int value)
  {
    if (this.cacheShootDamage > int.MaxValue - value)
      this.SaveShootDamage();
    this.cacheShootDamage += value;
    this.questCacheCharaDamage = this.questCacheCharaDamage > int.MaxValue - value ? int.MaxValue : this.questCacheCharaDamage + value;
  }

  private void AddSkillDamage(int value)
  {
    if (this.cacheSkillDamage > int.MaxValue - value)
      this.SaveSkillDamage();
    this.cacheSkillDamage += value;
    this.questCacheCharaDamage = this.questCacheCharaDamage > int.MaxValue - value ? int.MaxValue : this.questCacheCharaDamage + value;
  }

  private void SaveDamage()
  {
    this.SaveMechaDamage();
    this.SaveShootDamage();
    this.SaveSkillDamage();
  }

  private void SaveMechaDamage()
  {
    if (this.cacheMechaDamage <= 0)
      return;
    string stringRecord = this.GetStringRecord("行为统计", "string_机甲造成的伤害");
    string str = this.cacheMechaDamage.ToString();
    GameRecordManager.SaveRecord("行为统计", "string_机甲造成的伤害", Utility.Add(stringRecord.ToCharArray(), str.ToCharArray()));
    this.cacheMechaDamage = 0;
  }

  private void SaveShootDamage()
  {
    if (this.cacheShootDamage <= 0)
      return;
    string str1 = this.cacheShootDamage.ToString();
    Dictionary<int, string> dictionaryIntStringRecord = this.GetDictionaryIntStringRecord("行为统计", "int_武器ID__string_武器造成的伤害");
    int weaponId = this._characterUnit.WeaponID;
    string str2;
    if (dictionaryIntStringRecord.TryGetValue(weaponId, out str2))
      dictionaryIntStringRecord[weaponId] = Utility.Add(str2.ToCharArray(), str1.ToCharArray());
    else
      dictionaryIntStringRecord.Add(weaponId, str1);
    GameRecordManager.SaveRecord("行为统计", "int_武器ID__string_武器造成的伤害", dictionaryIntStringRecord);
    this.cacheShootDamage = 0;
  }

  private void SaveSkillDamage()
  {
    if (this.cacheSkillDamage <= 0)
      return;
    string str1 = this.cacheSkillDamage.ToString();
    Dictionary<int, string> dictionaryIntStringRecord = this.GetDictionaryIntStringRecord("行为统计", "int_战甲ID__string_技能造成的伤害");
    int id = this._characterUnit.frameSht.ID;
    string str2;
    if (dictionaryIntStringRecord.TryGetValue(id, out str2))
      dictionaryIntStringRecord[id] = Utility.Add(str2.ToCharArray(), str1.ToCharArray());
    else
      dictionaryIntStringRecord.Add(id, str1);
    GameRecordManager.SaveRecord("行为统计", "int_战甲ID__string_技能造成的伤害", dictionaryIntStringRecord);
    this.cacheSkillDamage = 0;
  }

  private void OnBeHitRecord(DamageProcessInfo damageProcessInfo)
  {
    BeUnit attacker = damageProcessInfo?.Attacker;
    if (!(attacker is EnemyUnit))
      return;
    int damage = (int) damageProcessInfo.damage;
    if (damage < 0)
    {
      LogManager.LogError($"GameEventCharacterRecord:OnBeHitRecord 造成了负数的伤害{damage}");
    }
    else
    {
      int excelId = attacker.ExcelID;
      if (this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
      {
        int num;
        if (this.cacheMechaBeDamage.TryGetValue(excelId, out num))
          this.cacheMechaBeDamage[excelId] = num + damage;
        else
          this.cacheMechaBeDamage.Add(excelId, damage);
      }
      else
      {
        int num;
        if (this.cacheCharaBeDamage.TryGetValue(excelId, out num))
          this.cacheCharaBeDamage[excelId] = num + damage;
        else
          this.cacheCharaBeDamage.Add(excelId, damage);
      }
    }
  }

  private void SaveBeDamage()
  {
    this.SaveMechaBeDamage();
    this.SaveCharaBeDamage();
  }

  private void SaveMechaBeDamage()
  {
    if (this.cacheMechaBeDamage == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.cacheMechaBeDamage)
    {
      int num1;
      int num2;
      keyValuePair.Deconstruct(out num1, out num2);
      int key = num1;
      string str1 = num2.ToString();
      Dictionary<int, string> dictionaryIntStringRecord = this.GetDictionaryIntStringRecord("行为统计", "int_机甲受到的伤害来源ID__string_伤害值");
      string str2;
      if (dictionaryIntStringRecord.TryGetValue(key, out str2))
        dictionaryIntStringRecord[key] = Utility.Add(str2.ToCharArray(), str1.ToCharArray());
      else
        dictionaryIntStringRecord.Add(key, str1);
      GameRecordManager.SaveRecord("行为统计", "int_机甲受到的伤害来源ID__string_伤害值", dictionaryIntStringRecord);
    }
    this.cacheMechaBeDamage.Clear();
  }

  private void SaveCharaBeDamage()
  {
    if (this.cacheCharaBeDamage == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.cacheCharaBeDamage)
    {
      int num1;
      int num2;
      keyValuePair.Deconstruct(out num1, out num2);
      int key = num1;
      string str1 = num2.ToString();
      Dictionary<int, string> dictionaryIntStringRecord = this.GetDictionaryIntStringRecord("行为统计", "int_角色受到的伤害来源ID__string_伤害值");
      string str2;
      if (dictionaryIntStringRecord.TryGetValue(key, out str2))
        dictionaryIntStringRecord[key] = Utility.Add(str2.ToCharArray(), str1.ToCharArray());
      else
        dictionaryIntStringRecord.Add(key, str1);
      GameRecordManager.SaveRecord("行为统计", "int_角色受到的伤害来源ID__string_伤害值", dictionaryIntStringRecord);
    }
    this.cacheCharaBeDamage.Clear();
  }

  private void OnSkillStartRecord(SkillUnitBase skillUnit)
  {
    if (skillUnit.ExcelID == this._characterUnit.GetSkillID(SkillIndex.Skill_R))
    {
      if (this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
        return;
      int id = this._characterUnit.frameSht.ID;
      int num;
      if (this.cacheCharaBeDamage.TryGetValue(id, out num))
        this.cacheCharaBeDamage[id] = num + 1;
      else
        this.cacheCharaBeDamage.Add(id, 1);
    }
    else if (skillUnit.ExcelID == this._characterUnit.GetSkillID(SkillIndex.Skill_M))
      ++this.cacheSkillMCount;
    else if (skillUnit.ExcelID == this._characterUnit.GetSkillID(SkillIndex.Skill_A5))
    {
      if (this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
        return;
      int excelId = skillUnit.ExcelID;
      int num;
      if (this.cacheCharaBeDamage.TryGetValue(excelId, out num))
        this.cacheCharaBeDamage[excelId] = num + 1;
      else
        this.cacheCharaBeDamage.Add(excelId, 1);
    }
    else
    {
      if (skillUnit.ExcelID != this._characterUnit.GetSkillID(SkillIndex.Skill_A4) || this._characterUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
        return;
      ++this.cacheSkillA4Count;
    }
  }

  private void SaveSkillCount()
  {
    this.SaveSkillRCount();
    this.SaveSkillMCount();
    this.SaveSkillA5Count();
    this.SaveSkillA4Count();
  }

  private void SaveSkillRCount()
  {
    if (this.cacheSkillRCount == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.cacheSkillRCount)
    {
      int num1;
      int num2;
      keyValuePair.Deconstruct(out num1, out num2);
      int key = num1;
      int num3 = num2;
      Dictionary<int, int> dictionaryIntIntRecord = this.GetDictionaryIntIntRecord("行为统计", "int_战甲ID__int_技能使用次数");
      int num4;
      if (dictionaryIntIntRecord.TryGetValue(key, out num4))
        dictionaryIntIntRecord[key] = num4 + num3;
      else
        dictionaryIntIntRecord.Add(key, num3);
      GameRecordManager.SaveRecord("行为统计", "int_战甲ID__int_技能使用次数", dictionaryIntIntRecord);
    }
    this.cacheSkillRCount.Clear();
  }

  private void SaveSkillMCount()
  {
    GameRecordManager.SaveRecord("行为统计", "int_切换成机甲的次数", this.GetIntRecord("行为统计", "int_切换成机甲的次数") + this.cacheSkillMCount);
    this.cacheSkillMCount = 0;
  }

  private void SaveSkillA5Count()
  {
    if (this.cacheSkillA5Count == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.cacheSkillA5Count)
    {
      int num1;
      int num2;
      keyValuePair.Deconstruct(out num1, out num2);
      int key = num1;
      int num3 = num2;
      Dictionary<int, int> dictionaryIntIntRecord = this.GetDictionaryIntIntRecord("行为统计", "int_风格技ID__int_风格技使用次数");
      int num4;
      if (dictionaryIntIntRecord.TryGetValue(key, out num4))
        dictionaryIntIntRecord[key] = num4 + num3;
      else
        dictionaryIntIntRecord.Add(key, num3);
      GameRecordManager.SaveRecord("行为统计", "int_风格技ID__int_风格技使用次数", dictionaryIntIntRecord);
    }
    this.cacheSkillA5Count.Clear();
  }

  private void SaveSkillA4Count()
  {
    GameRecordManager.SaveRecord("行为统计", "int_Dash使用次数", this.GetIntRecord("行为统计", "int_Dash使用次数") + this.cacheSkillA4Count);
    this.cacheSkillA4Count = 0;
  }

  private int GetIntRecord(string recordName, string key, int defaultValue = 0)
  {
    return GameRecordManager.GetIntRecord(recordName, key, defaultValue);
  }

  private bool GetBoolRecord(string recordName, string key, bool defaultValue = false)
  {
    return GameRecordManager.GetBoolRecord(recordName, key, defaultValue);
  }

  private string GetStringRecord(string recordName, string key, string defaultValue = "0")
  {
    return GameRecordManager.GetStringRecord(recordName, key, defaultValue);
  }

  private Dictionary<int, int> GetDictionaryIntIntRecord(
    string recordName,
    string key,
    Dictionary<int, int> defaultValue = null)
  {
    if (defaultValue == null)
      defaultValue = new Dictionary<int, int>() { { 0, 0 } };
    return GameRecordManager.GetDictionaryIntIntRecord(recordName, key, defaultValue);
  }

  private Dictionary<int, string> GetDictionaryIntStringRecord(
    string recordName,
    string key,
    Dictionary<int, string> defaultValue = null)
  {
    if (defaultValue == null)
      defaultValue = new Dictionary<int, string>()
      {
        {
          0,
          "0"
        }
      };
    return GameRecordManager.GetDictionaryIntStringRecord(recordName, key, defaultValue);
  }
}
