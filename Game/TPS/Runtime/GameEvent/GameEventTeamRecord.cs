// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventTeamRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime.Battle;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventTeamRecord : IGameEvent
{
  private TeamUnit _teamUnit;

  public override string GameEventTag => nameof (GameEventTeamRecord);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._teamUnit = baseUnit as TeamUnit;
    if (this._teamUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<TPS.RunTime.Battle.GameState>("GameStateChange", new Action<TPS.RunTime.Battle.GameState>(this.OnGameStateChange));
  }

  public override void UnInit()
  {
    if (this._teamUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<TPS.RunTime.Battle.GameState>("GameStateChange", new Action<TPS.RunTime.Battle.GameState>(this.OnGameStateChange));
  }

  private void OnQuestVictory(int levelID)
  {
    GameRecordManager.SaveRecord("过关统计", "bool_是否通关", true);
    GameRecordManager.SaveRecord("过关统计", "int_通关耗时", (int) FightDataManager.BattleTimer);
  }

  private void OnQuestDefeat(int levelID)
  {
    GameRecordManager.SaveRecord("过关统计", "bool_是否通关", false);
    GameRecordManager.SaveRecord("过关统计", "int_通关耗时", (int) FightDataManager.BattleTimer);
  }

  private void OnGameStateChange(TPS.RunTime.Battle.GameState gameState)
  {
    switch (gameState)
    {
      case TPS.RunTime.Battle.GameState.GameFight:
        Opsive.Shared.Events.EventHandler.ExecuteEvent("SendRecordBefore");
        this.SaveTeamConfigRecord();
        break;
      case TPS.RunTime.Battle.GameState.GamePass:
      case TPS.RunTime.Battle.GameState.GameDefeat:
      case TPS.RunTime.Battle.GameState.GameEnd:
        if (gameState == TPS.RunTime.Battle.GameState.GamePass)
          this.OnQuestVictory(Singleton<LevelManager>.instance.levelID);
        else
          this.OnQuestDefeat(Singleton<LevelManager>.instance.levelID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent("SendRecordBefore");
        this.SendLog();
        break;
    }
  }

  private void SendLog()
  {
    LogPushRequest imessage = new LogPushRequest();
    this.SendLevelRecord(imessage);
    this.SendTeamConfigRecord(imessage);
    this.SendActionRecord(imessage);
    this.SendActionRecord2(imessage);
    NetworkManager.SendProtoMessage((IMessage) imessage);
  }

  private void SendLevelRecord(LogPushRequest imessage)
  {
    int levelId = Singleton<LevelManager>.GetInstance().levelID;
    bool boolRecord = this.GetBoolRecord("过关统计", "bool_是否通关");
    int intRecord = this.GetIntRecord("过关统计", "int_通关耗时");
    Dictionary<int, int> dictionaryIntIntRecord = this.GetDictionaryIntIntRecord("过关统计", "int_角色ID__int_角色死亡次数");
    Generic10ArgsLog generic10ArgsLog1 = RequestLogUtilities.Send_过关统计_64500002(levelId, boolRecord, intRecord, dictionaryIntIntRecord);
    imessage.Log.Add(generic10ArgsLog1);
    LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(Singleton<LevelManager>.GetInstance().levelID);
    LevelType? levelType1 = levelSht?.LevelType;
    if (levelType1.HasValue && (levelType1 ?? default) == LevelType.Endless)
    {
      Generic10ArgsLog generic10ArgsLog2 = RequestLogUtilities.Send_关卡统计_无尽关_64500011(levelId, boolRecord, intRecord);
      imessage.Log.Add(generic10ArgsLog2);
    }
    LevelType? levelType2 = levelSht?.LevelType;
    if (levelType2.HasValue && (levelType2 ?? default) == LevelType.Rogue)
    {
      int int_轮次 = 0;
      if (Singleton<MapManager>.instance.activeRoom is RogueRoom activeRoom)
        int_轮次 = activeRoom.GetCurrentWave();
      Generic10ArgsLog generic10ArgsLog3 = RequestLogUtilities.Send_关卡统计_肉鸽关_64500012(levelId, boolRecord, intRecord, int_轮次);
      imessage.Log.Add(generic10ArgsLog3);
    }
    GameRecordManager.CleanRecord("过关统计");
  }

  private void SaveTeamConfigRecord()
  {
    int characterId1 = Singleton<TeamManager>.instance.GetCharacterID(0);
    CharacterUnit unitByExcelId1 = Singleton<CharacterManager>.instance.GetUnitByExcelID(characterId1, true);
    if (unitByExcelId1 != null)
    {
      GameRecordManager.SaveRecord("过关配置统计", "int_角色1ID", characterId1);
      Dictionary<int, int> dictionaryIntIntRecord1 = this.GetDictionaryIntIntRecord("过关配置统计", "int_武器ID__int_等级");
      dictionaryIntIntRecord1[unitByExcelId1.WeaponID] = unitByExcelId1.WeaponRank;
      GameRecordManager.SaveRecord("过关配置统计", "int_武器ID__int_等级", dictionaryIntIntRecord1);
      Dictionary<int, int> dictionaryIntIntRecord2 = this.GetDictionaryIntIntRecord("过关配置统计", "int_抑制器ID__int_等级");
      dictionaryIntIntRecord2[unitByExcelId1.frameID] = unitByExcelId1.frameRank;
      GameRecordManager.SaveRecord("过关配置统计", "int_抑制器ID__int_等级", dictionaryIntIntRecord2);
    }
    int characterId2 = Singleton<TeamManager>.instance.GetCharacterID(1);
    CharacterUnit unitByExcelId2 = Singleton<CharacterManager>.instance.GetUnitByExcelID(characterId2, true);
    if (unitByExcelId2 != null)
    {
      GameRecordManager.SaveRecord("过关配置统计", "int_角色2ID", characterId2);
      Dictionary<int, int> dictionaryIntIntRecord3 = this.GetDictionaryIntIntRecord("过关配置统计", "int_武器ID__int_等级");
      dictionaryIntIntRecord3[unitByExcelId2.WeaponID] = unitByExcelId2.WeaponRank;
      GameRecordManager.SaveRecord("过关配置统计", "int_武器ID__int_等级", dictionaryIntIntRecord3);
      Dictionary<int, int> dictionaryIntIntRecord4 = this.GetDictionaryIntIntRecord("过关配置统计", "int_抑制器ID__int_等级");
      dictionaryIntIntRecord4[unitByExcelId2.frameID] = unitByExcelId2.frameRank;
      GameRecordManager.SaveRecord("过关配置统计", "int_抑制器ID__int_等级", dictionaryIntIntRecord4);
    }
    ItemData[] servantData = Singleton<LevelManager>.instance.levelServantData?.GetServantData();
    if (!LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) servantData))
    {
      for (int index = 0; index < servantData.Length; ++index)
      {
        ItemData itemData = servantData[index];
        if (itemData != null)
          GameRecordManager.SaveRecord("过关配置统计", "int_随从ID__int_等级", new Dictionary<int, int>()
          {
            {
              itemData.ItemID,
              itemData.LevelLv
            }
          });
      }
    }
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    // ISSUE: explicit non-virtual call
    if ((levelMechaData != null ? ((levelMechaData.calculateAttr) ? 1 : 0) : 0) == 0)
      return;
    ItemData itemData1;
    Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData1);
    if (itemData1 == null)
      return;
    GameRecordManager.SaveRecord("过关配置统计", "int_机甲ID__int_等级", new Dictionary<int, int>()
    {
      {
        itemData1.ItemID,
        itemData1.LevelLv
      }
    });
  }

  private void SendTeamConfigRecord(LogPushRequest imessage)
  {
    int levelId = Singleton<LevelManager>.GetInstance().levelID;
    int intRecord1 = this.GetIntRecord("过关配置统计", "int_角色1ID");
    int intRecord2 = this.GetIntRecord("过关配置统计", "int_角色2ID");
    Dictionary<int, int> dictionaryIntIntRecord1 = this.GetDictionaryIntIntRecord("过关配置统计", "int_武器ID__int_等级");
    Dictionary<int, int> dictionaryIntIntRecord2 = this.GetDictionaryIntIntRecord("过关配置统计", "int_抑制器ID__int_等级");
    Dictionary<int, int> dictionaryIntIntRecord3 = this.GetDictionaryIntIntRecord("过关配置统计", "int_随从ID__int_等级");
    Dictionary<int, int> dictionaryIntIntRecord4 = this.GetDictionaryIntIntRecord("过关配置统计", "int_机甲ID__int_等级");
    int int_角色1ID = intRecord1;
    int int_角色2ID = intRecord2;
    Dictionary<int, int> int_武器ID__int_等级 = dictionaryIntIntRecord1;
    Dictionary<int, int> int_抑制器ID__int_等级 = dictionaryIntIntRecord2;
    Dictionary<int, int> int_随从ID__int_等级 = dictionaryIntIntRecord3;
    Dictionary<int, int> int_机甲ID__int_等级 = dictionaryIntIntRecord4;
    Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_过关配置统计_64500003(levelId, int_角色1ID, int_角色2ID, int_武器ID__int_等级, int_抑制器ID__int_等级, int_随从ID__int_等级, int_机甲ID__int_等级);
    imessage.Log.Add(generic10ArgsLog);
    GameRecordManager.CleanRecord("过关配置统计");
  }

  private void SendActionRecord2(LogPushRequest imessage)
  {
    int levelId = Singleton<LevelManager>.GetInstance().levelID;
    int intRecord1 = this.GetIntRecord("行为统计_累计弱点击破", "int_击破弱点的次数");
    if (intRecord1 > 0)
    {
      Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_行为统计_累计弱点击破_64500014(levelId, intRecord1);
      imessage.Log.Add(generic10ArgsLog);
    }
    GameRecordManager.CleanRecord("行为统计_累计弱点击破");
    int intRecord2 = this.GetIntRecord("行为统计_收集宝箱的个数", "int_开箱次数");
    if (intRecord2 > 0)
    {
      Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_行为统计_收集宝箱的个数_64500018(levelId, intRecord2);
      imessage.Log.Add(generic10ArgsLog);
    }
    GameRecordManager.CleanRecord("行为统计_收集宝箱的个数");
    int intRecord3 = this.GetIntRecord("行为统计_破解谜题", "int_破解谜题的次数");
    int intRecord4 = this.GetIntRecord("行为统计_破解谜题", "int_破解时间");
    if (intRecord3 > 0)
    {
      Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_行为统计_破解谜题_64500016(levelId, intRecord3, intRecord4);
      imessage.Log.Add(generic10ArgsLog);
    }
    GameRecordManager.CleanRecord("行为统计_破解谜题");
  }

  private void SendActionRecord(LogPushRequest imessage)
  {
    int levelId = Singleton<LevelManager>.GetInstance().levelID;
    Dictionary<int, string> dictionaryIntStringRecord1 = this.GetDictionaryIntStringRecord("行为统计", "int_武器ID__string_武器造成的伤害");
    Dictionary<int, string> dictionaryIntStringRecord2 = this.GetDictionaryIntStringRecord("行为统计", "int_战甲ID__string_技能造成的伤害");
    Dictionary<int, int> dictionaryIntIntRecord1 = this.GetDictionaryIntIntRecord("行为统计", "int_战甲ID__int_技能使用次数");
    string stringRecord1 = this.GetStringRecord("行为统计", "string_随从造成的伤害");
    string stringRecord2 = this.GetStringRecord("行为统计", "string_机甲造成的伤害");
    int intRecord1 = this.GetIntRecord("行为统计", "int_切换成机甲的次数");
    Dictionary<int, string> dictionaryIntStringRecord3 = this.GetDictionaryIntStringRecord("行为统计", "int_角色受到的伤害来源ID__string_伤害值");
    Dictionary<int, int> dictionaryIntIntRecord2 = this.GetDictionaryIntIntRecord("行为统计", "int_风格技ID__int_风格技使用次数");
    int intRecord2 = this.GetIntRecord("行为统计", "int_Dash使用次数");
    Dictionary<int, string> dictionaryIntStringRecord4 = this.GetDictionaryIntStringRecord("行为统计", "int_机甲受到的伤害来源ID__string_伤害值");
    Dictionary<int, string> int_武器ID__string_武器造成的伤害 = dictionaryIntStringRecord1;
    Dictionary<int, string> int_战甲ID__string_技能造成的伤害 = dictionaryIntStringRecord2;
    Dictionary<int, int> int_战甲ID__int_技能使用次数 = dictionaryIntIntRecord1;
    string string_随从造成的伤害 = stringRecord1;
    string string_机甲造成的伤害 = stringRecord2;
    int int_切换成机甲的次数 = intRecord1;
    Dictionary<int, string> int_角色受到的伤害来源ID__string_伤害值 = dictionaryIntStringRecord3;
    Dictionary<int, int> int_风格技ID__int_风格技使用次数 = dictionaryIntIntRecord2;
    int int_Dash使用次数 = intRecord2;
    Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_行为统计_64500004(levelId, int_武器ID__string_武器造成的伤害, int_战甲ID__string_技能造成的伤害, int_战甲ID__int_技能使用次数, string_随从造成的伤害, string_机甲造成的伤害, int_切换成机甲的次数, int_角色受到的伤害来源ID__string_伤害值, int_风格技ID__int_风格技使用次数, int_Dash使用次数);
    imessage.Log.Add(generic10ArgsLog);
    this.SaveCharaDamageRecord(dictionaryIntStringRecord1, dictionaryIntStringRecord2, stringRecord2);
    this.SaveServantDamageRecord(stringRecord1);
    this.SaveCharaHurtRecord(dictionaryIntStringRecord3, dictionaryIntStringRecord4);
    GameRecordManager.CleanRecord("行为统计");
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

  private void SaveCharaDamageRecord(
    Dictionary<int, string> weaponDmgDic,
    Dictionary<int, string> frameDmgDic,
    string mechaDmg)
  {
    string str = "0";
    if (weaponDmgDic != null)
    {
      foreach (KeyValuePair<int, string> keyValuePair in weaponDmgDic)
        str = Utility.Add(str.ToCharArray(), keyValuePair.Value.ToCharArray());
    }
    if (frameDmgDic != null)
    {
      foreach (KeyValuePair<int, string> keyValuePair in frameDmgDic)
        str = Utility.Add(str.ToCharArray(), keyValuePair.Value.ToCharArray());
    }
    GameRecordManager.SaveRecord("结算展示", "角色造成伤害", Utility.Add(str.ToCharArray(), mechaDmg.ToCharArray()));
  }

  private void SaveServantDamageRecord(string servantDmg)
  {
    GameRecordManager.SaveRecord("结算展示", "随从造成伤害", servantDmg);
  }

  private void SaveCharaHurtRecord(
    Dictionary<int, string> charaHarmDic,
    Dictionary<int, string> mechaHarmDic)
  {
    string str = "0";
    if (charaHarmDic != null)
    {
      foreach (KeyValuePair<int, string> keyValuePair in charaHarmDic)
        str = Utility.Add(str.ToCharArray(), keyValuePair.Value.ToCharArray());
    }
    if (mechaHarmDic != null)
    {
      foreach (KeyValuePair<int, string> keyValuePair in mechaHarmDic)
        str = Utility.Add(str.ToCharArray(), keyValuePair.Value.ToCharArray());
    }
    GameRecordManager.SaveRecord("结算展示", "角色受到伤害", str);
  }
}
