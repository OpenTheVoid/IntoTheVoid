// Decompiled with JetBrains decompiler
// Type: TPS.Lua.LuaCSharpBridgeUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.Decorate;
using CODEROR.Scripts.SDKManager.Payment;
using CODEROR.Scripts.UI.SystemUI;
using EasyExcel;
using Frame.Render;
using GameFramework.Procedure;
using Google.Protobuf;
using Google.Protobuf.Collections;
using LuaInterface;
using MyInk;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using TPS.DesData;
using TPS.GameCheat.Runtime;
using TPS.Net;
using TPS.Runtime;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.UI;
using TPS.Utility;
using TPSData;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using UnityEngine.Video;
using UnityGameFramework.Runtime;
using Vuplex.WebView;
using ZXing;
using ZXing.Common;
using ZXing.QrCode.Internal;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace TPS.Lua;

public static class LuaCSharpBridgeUtil
{
  public static BattleUtilInitialData battleUtilData;
  public static Queue<BuffDataUtil> buffUtilQue;
  private static object eventLock = new object();
  public static int UseInterEntityID = 0;
  private static Dictionary<int, Dictionary<int, int>> buffRareSubDic;
  private static BattleModelLuaData battleModelLuaData;
  private static bool _openNextDetail;
  private static string enterPort = "NormalEnter";
  private static string leavePort = "BackToMain";
  private static bool _antiAddictionState = true;
  private static float[] elementValues;
  private const int ChargeWpElementMaxNum = 11;
  private static List<UnitFinalOutAttrResult> weaponAttrList;
  private static readonly string ChargeDmgPrefix = "ChargeWPElement";
  private static readonly string RangeDmgPrefix = "RangeWPElement";
  private static List<UnitFinalOutAttrResult> cacheAttrList;
  private static List<int> cacheList = new List<int>(7);
  private static List<int> _parseItems;
  public static string tapCacheAgeRange = string.Empty;
  public static string deviceName = SystemInfo.deviceModel;
  public static GameObject _mainCamera;
  public static bool _MainCameraState = true;
  private static Regex _characterRegex;
  private static Regex _accountRegex;
  private static Regex _pswRegex;
  private static Regex _idNumRegex;
  private static readonly Regex ColorRegex = new Regex("^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);
  public static bool showExamUI = false;
  private static Dictionary<string, string>[] splitDictionaries;
  private static TeamComponent _teamComponent;
  public static string TableVersion = TableVersionData.GetClientTableVersion();

  static LuaCSharpBridgeUtil()
  {
    LuaCSharpBridgeUtil.battleUtilData = new BattleUtilInitialData();
    LuaCSharpBridgeUtil.buffUtilQue = new Queue<BuffDataUtil>();
  }

  public static void EnterNextRoom() => GlobalEvent.DispatchEvent(nameof (EnterNextRoom));

  public static void DispatchInitBattleModelEvent(LevelType levelType)
  {
    GlobalEvent.DispatchEvent("InitBattleModelData", (object) levelType);
  }

  public static BattleUtilInitialData ResetBattleUtilData(BeUnit beUnit, List<BuffDataUtil> buffs = null)
  {
    if (LuaCSharpBridgeUtil.battleUtilData == null)
      LuaCSharpBridgeUtil.battleUtilData = new BattleUtilInitialData();
    lock (LuaCSharpBridgeUtil.battleUtilData)
    {
      LuaCSharpBridgeUtil.battleUtilData.m_beUnit = beUnit;
      LuaCSharpBridgeUtil.battleUtilData.m_buffs.Clear();
      if (buffs != null)
        LuaCSharpBridgeUtil.battleUtilData.m_buffs = buffs;
      return LuaCSharpBridgeUtil.battleUtilData;
    }
  }

  public static BattleUtilInitialData ResetBattleUtilData(BeUnit beUnit, BuffDataUtil buff)
  {
    if (LuaCSharpBridgeUtil.battleUtilData == null)
      LuaCSharpBridgeUtil.battleUtilData = new BattleUtilInitialData();
    if (buff != null)
    {
      LuaCSharpBridgeUtil.battleUtilData.m_buffs.Clear();
      LuaCSharpBridgeUtil.battleUtilData.m_buffs.Add(buff);
    }
    LuaCSharpBridgeUtil.battleUtilData.m_beUnit = beUnit;
    return LuaCSharpBridgeUtil.battleUtilData;
  }

  public static BuffDataUtil ResetBuffData(BuffFlagEnum buffFlag, BuffUnit buffUtil)
  {
    lock (LuaCSharpBridgeUtil.buffUtilQue)
    {
      BuffDataUtil buffDataUtil = new BuffDataUtil();
      buffDataUtil.buffFlag = buffFlag;
      buffDataUtil.buffUtil = buffUtil;
      LuaCSharpBridgeUtil.buffUtilQue.Enqueue(buffDataUtil);
      return buffDataUtil;
    }
  }

  public static void DispatchCurrentCharacter()
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    Dictionary<int, BuffUnit> buffs1 = TPS.RunTime.Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) character);
    if (buffs1 != null && buffs1.Count > 0)
    {
      List<BuffDataUtil> buffs2 = new List<BuffDataUtil>();
      foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs1)
      {
        int num;
        BuffUnit buffUtil;
        keyValuePair.Deconstruct(out num, out buffUtil);
        BuffDataUtil buffDataUtil = LuaCSharpBridgeUtil.ResetBuffData(BuffFlagEnum.AddFlag, buffUtil);
        buffs2.Add(buffDataUtil);
      }
      character.DispatchInitialLuaEvent(LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) character, buffs2));
    }
    else
      character.DispatchInitialLuaEvent(LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) character));
  }

  public static void AddUtil(LuaBattleTargetEnum targetEnum, BattleUtilInitialData utilData)
  {
    string str;
    switch (targetEnum)
    {
      case LuaBattleTargetEnum.Boss:
        str = "BossInitialEvent";
        break;
      case LuaBattleTargetEnum.Character:
        str = "CharInitialEvent";
        break;
      case LuaBattleTargetEnum.Player:
        str = "PlayerInitialEvent";
        break;
      default:
        str = string.Empty;
        break;
    }
    string eventKey = str;
    lock (LuaCSharpBridgeUtil.eventLock)
    {
      if (utilData == null || targetEnum == LuaBattleTargetEnum.Null)
        return;
      GlobalEvent.DispatchEvent(eventKey, (object) utilData);
    }
  }

  public static void RemoveUtil(LuaBattleTargetEnum targetEnum, BattleUtilInitialData data = null)
  {
    string str;
    switch (targetEnum)
    {
      case LuaBattleTargetEnum.Boss:
        str = "BossRemoveEvent";
        break;
      case LuaBattleTargetEnum.Character:
        str = "CharRemoveEvent";
        break;
      case LuaBattleTargetEnum.Player:
        str = "PlayerRemoveEvent";
        break;
      default:
        str = string.Empty;
        break;
    }
    string eventKey = str;
    lock (LuaCSharpBridgeUtil.eventLock)
    {
      if (targetEnum == LuaBattleTargetEnum.Null)
        return;
      GlobalEvent.DispatchEvent(eventKey, (object) data);
    }
  }

  public static void UpdateUtil(
    LuaBattleTargetEnum targetEnum,
    LuaDirty luaDirty,
    BattleUtilInitialData battleUtil)
  {
    string str;
    switch (targetEnum)
    {
      case LuaBattleTargetEnum.Boss:
        str = "BossAttrEvent";
        break;
      case LuaBattleTargetEnum.Character:
        str = "CharAttrEvent";
        break;
      case LuaBattleTargetEnum.Player:
        str = "PlayerAttrEvent";
        break;
      default:
        str = string.Empty;
        break;
    }
    string eventKey = str;
    lock (LuaCSharpBridgeUtil.eventLock)
    {
      if (targetEnum == LuaBattleTargetEnum.Null || battleUtil == null || string.IsNullOrEmpty(eventKey))
        return;
      GlobalEvent.DispatchEvent(eventKey, (object) battleUtil, (object) luaDirty);
    }
  }

  public static void ExitBattle() => LuaCSharpBridgeUtil.RemoveAllUtil();

  private static void RemoveAllUtil()
  {
    LuaCSharpBridgeUtil.RemoveUtil(LuaBattleTargetEnum.Boss);
    LuaCSharpBridgeUtil.RemoveUtil(LuaBattleTargetEnum.Drone);
    LuaCSharpBridgeUtil.RemoveUtil(LuaBattleTargetEnum.Character);
  }

  public static void ChangeTagValue(Dictionary<string, TagData> tagDatas)
  {
    GlobalEvent.DispatchEvent("QuestTagChange", (object) tagDatas);
  }

  public static void ClearAndReset(string questTag, int questID)
  {
    GlobalEvent.DispatchEvent(nameof (ClearAndReset), (object) questTag, (object) questID);
  }

  public static void HideUILevel(int nodeID)
  {
    GlobalEvent.DispatchEvent(nameof (HideUILevel), (object) nodeID);
  }

  public static void ShowUILevel(int nodeID)
  {
    GlobalEvent.DispatchEvent(nameof (ShowUILevel), (object) nodeID);
  }

  public static void StepTimerEvent(int stepID, int second)
  {
    GlobalEvent.DispatchEvent("GameUpdateStepTimerEvent", (object) stepID, (object) second);
  }

  public static void StepDistanceEvent(int stepID, int distance)
  {
    GlobalEvent.DispatchEvent("GameUpdateStepDistanceEvent", (object) stepID, (object) distance);
  }

  public static void GamePause(bool ignoreCharaTime = false)
  {
    CursorManager.SetCursor(true);
    GameGlobalManager.Pause(PauseFlag.UI, ignoreCharaTime ? PauseType.IgnoreCharacterScale : PauseType.Null);
    CameraRotateRatioManager.AddState(CameraRatioType.Town);
    SkillActiveFlagEx.AddFlag(SkillActiveFlag.UI);
    SelfObject characterObj = TPS.RunTime.Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    Opsive.UltimateCharacterController.Character.Abilities.FocusState focusStateAbility = characterObj.FocusStateAbility;
    if (focusStateAbility == null)
      return;
    characterObj.CharacterLocomotion.TryStopAbility((Ability) focusStateAbility);
  }

  public static void GameResume()
  {
    CursorManager.SetCursor(false);
    if (TPS.RunTime.Singleton<DecorateManager>.instance.IsPreview)
      return;
    GameGlobalManager.Resume(PauseFlag.UI, PauseType.IgnoreCharacterScale);
    CameraRotateRatioManager.RemoveState(CameraRatioType.Town);
    SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.UI);
  }

  public static void LuaCharacterPause() => GameGlobalManager.CharacterPause(PauseFlag.UI);

  public static void LuaCharacterResume() => GameGlobalManager.CharacterResume(PauseFlag.UI);

  public static void LuaChatPause() => GameGlobalManager.CharacterInputPause(PauseFlag.Chat);

  public static void LuaChatResume() => GameGlobalManager.CharacterResume(PauseFlag.Chat);

  public static void SetCursor(bool bShow, CursorFlag flag = CursorFlag.System)
  {
    CursorManager.SetCursor(bShow, flag);
  }

  public static void SetPlayerCanvasActive(bool bShow)
  {
    TPS.RunTime.Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(bShow);
  }

  public static bool SetAccountData(
    string uid,
    string token,
    string name,
    string secret,
    string sign)
  {
    return TPS.RunTime.Singleton<CharacterManager>.GetInstance().SetAccountData(uid, token, name, secret, sign);
  }

  public static void SetAccountData(string account, string token)
  {
    string key = LuaCSharpBridgeUtil.LuaGetLoginChannel().ToString();
    RecordManager.SaveRecord("RecordName", key, account);
    RecordManager.SaveRecord("RecordToken", key, token);
  }

  public static void UserNewModel(bool isUse)
  {
  }

  public static float GetMouseScale(bool is_X)
  {
    return !is_X ? TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord.mouse_y : TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord.mouse_x;
  }

  public static FireType GetCurFireType() => FireType.Fire6;

  public static bool GetCamPostIsOpen()
  {
    return TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord.isOpenCamPost;
  }

  public static bool GetCamShakeIsOpen()
  {
    return TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord.isOpenCamShake;
  }

  public static void ChangeFireType(FireType fireType)
  {
    TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord?.RecordFireType(fireType);
  }

  public static void SetOpenCamerShake(bool isShake)
  {
    GlobalConfig.instance.bCameraShaker = isShake;
    TPS.RunTime.Singleton<GameRecordManager>.instance.setingRecord.RecordCamShake(isShake);
  }

  public static string GetPlayerNameRecord()
  {
    return RecordManager.GetStringRecord("RecordName", LuaCSharpBridgeUtil.LuaGetLoginChannel().ToString(), "");
  }

  public static string GetTokenRecord()
  {
    return RecordManager.GetStringRecord("RecordToken", LuaCSharpBridgeUtil.LuaGetLoginChannel().ToString(), "");
  }

  public static string GetPasswordRecord()
  {
    return RecordManager.GetStringRecord("RecordPassword", LuaCSharpBridgeUtil.LuaGetLoginChannel().ToString(), "");
  }

  public static void CleanRecordAccountToken() => RecordManager.CleanRecord("RecordToken");

  public static void TestLuaCleanRecord(string str) => RecordManager.CleanRecord(str);

  public static int GetEliteEmyCount() => GameRecordManager.GetIntRecord("杀敌统计", "int_击败精英小怪数量", 0);

  public static int GetCreepEmyCount()
  {
    return GameRecordManager.GetIntRecord("杀敌统计", "int_击败非精英小怪数量", 0);
  }

  public static bool GetDamageDone(out int dmg)
  {
    dmg = 0;
    string stringRecord = GameRecordManager.GetStringRecord("伤害统计", "string_角色造成的伤害", "");
    if (!string.IsNullOrEmpty(stringRecord))
      return int.TryParse(stringRecord, out dmg);
    dmg = 0;
    return false;
  }

  public static void RecordAddPuzzleCount()
  {
    GameRecordManager.SaveRecord("行为统计_破解谜题", "int_破解谜题的次数", GameRecordManager.GetIntRecord("行为统计_破解谜题", "int_破解谜题的次数", 0) + 1);
  }

  public static void RecordAddPuzzleTime(int time)
  {
    GameRecordManager.SaveRecord("行为统计_破解谜题", "int_破解时间", GameRecordManager.GetIntRecord("行为统计_破解谜题", "int_破解时间", 0) + time);
  }

  public static void CleanRecord()
  {
    GameRecordManager.CleanRecord("杀敌统计");
    GameRecordManager.CleanRecord("伤害统计");
    GameRecordManager.CleanRecord("道具统计");
    GameRecordManager.CleanRecord("房间统计");
  }

  public static void LuaExitGame()
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.LoginOut();
    TPS.RunTime.Singleton<CharacterManager>.instance.ReLoginToLaunch();
  }

  public static void LoginOut() => TPS.RunTime.Singleton<global::SDKManager>.instance.LoginOut();

  public static void SDKSwitchAccount() => TPS.RunTime.Singleton<global::SDKManager>.instance.SwitchAccount();

  public static bool HasSDKQuit() => TPS.RunTime.Singleton<global::SDKManager>.instance.HasQuit();

  public static void LuaExitToDesktop() => TPS.RunTime.Singleton<global::SDKManager>.instance.Quit();

  public static void LuaCreateRole(string userName, string uid)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.CreateRole(userName, uid);
  }

  public static int LuaPlatform()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
        return 0;
      case RuntimePlatform.IPhonePlayer:
        return 2;
      case RuntimePlatform.Android:
        return 1;
      default:
        return -1;
    }
  }

  public static void LuaSetKeyboardSetting(
    int frameID,
    SkillConfig.CustomKeyboardType type,
    int startType,
    KeyCode key1,
    KeyCode key2)
  {
    TPS.RunTime.Singleton<GameSettingManager>.instance.SetKeyboardSetting(frameID, type, startType, key1, key2);
  }

  public static bool LuaGetKeyBoardSetting(
    SkillConfig.CustomKeyboardType type,
    out GameSettingKeyboard.KeyboardSetData data)
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(type, out data);
  }

  public static void LuaResetKeyboardSetting(int frameID)
  {
    TPS.RunTime.Singleton<GameSettingManager>.instance.ResetKeyboardSetting(frameID);
  }

  public static List<int> LuaGetAllFrameID() => TPS.RunTime.Singleton<ExcelDataLoader>.instance.GetAllFrameID();

  public static Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> LuaGetUserSystemKeyboardDic()
  {
    return !(bool) (UnityEngine.Object) TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData ? (Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>) null : TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData.SystemKeyboardDic;
  }

  public static Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> LuaGetUserCommonKeyboardDic()
  {
    return !(bool) (UnityEngine.Object) TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData ? (Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>) null : TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData.CommonKeyboardDic;
  }

  public static Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> LuaGetUserRouletteKeyboardDic()
  {
    return !(bool) (UnityEngine.Object) TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData ? (Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>) null : TPS.RunTime.Singleton<GameSettingManager>.instance.keyboardData.RouletteKeyboardDic;
  }

  public static bool LuaGetKeyCodeBySkillType(
    SkillType skillType,
    out GameSettingKeyboard.KeyboardSetData data)
  {
    data = new GameSettingKeyboard.KeyboardSetData();
    SkillIndex key;
    SkillConfig.CustomKeyboardType type;
    return SkillConfig.ZoneTypeDic.TryGetValue(skillType, out key) && SkillConfig.CustomKeyboardTypeDic.TryGetValue(key, out type) && TPS.RunTime.Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(type, out data);
  }

  public static string LuaGetTextByKeyCode(KeyCode keyCode)
  {
    string textByKeyCode = string.Empty;
    SkillConfig.BtnHintData keyboardMap = SkillConfig.GetKeyboardMap(keyCode);
    if (!string.IsNullOrEmpty(keyboardMap.text))
      textByKeyCode = keyboardMap.text;
    else if (!string.IsNullOrEmpty(keyboardMap.iconSpriteIdx))
      textByKeyCode = keyboardMap.iconSpriteIdx;
    return textByKeyCode;
  }

  public static void SetAimOptionActive(bool active)
  {
    TPS.RunTime.Singleton<GameSettingManager>.instance.SetAllAimAssistActive(active);
    QuestEvent.AimAssistOptionClosed();
  }

  public static void SetPresetType(int index)
  {
    TPS.RunTime.Singleton<GameSettingManager>.instance.SetPresetType(index);
  }

  public static void AddGold(int number)
  {
    TPS.RunTime.Singleton<CharacterManager>.instance.Character?.AddAttrValue(AttributeType.Gold, (float) number);
  }

  public static void CurrencyChange(int currencyType, int lastNum, int nowNum)
  {
    if (lastNum == nowNum)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int>(nameof (CurrencyChange), currencyType, lastNum, nowNum);
  }

  public static bool GetIsPreChara(int charaID)
  {
    return TPS.RunTime.Singleton<LevelManager>.GetInstance().GetPreCharacter(charaID) != null;
  }

  public static int GetEmyCount(EnmType emyType) => FightDataManager.GetEmyCount(emyType);

  public static Dictionary<int, int> GetKillsEmyNum() => FightDataManager.emyNumDict;

  public static Dictionary<int, FrameExpData> GetCharaExpDict()
  {
    return FightDataManager.fightExpDataRecord.charaExpDict;
  }

  public static Dictionary<int, int> GetAccompanyBoostExpDict(ItemType itemType)
  {
    return CollectionExtensions.GetValueOrDefault<ItemType, Dictionary<int, int>>((IReadOnlyDictionary<ItemType, Dictionary<int, int>>) FightDataManager.fightExpDataRecord.curStageAccompanyBoostExpDict, itemType);
  }

  public static List<Tuple<int, float>> GetCharacterHp() => FightDataManager.GetCharacterHp();

  public static Dictionary<int, int> GetDroppedItemDict() => FightDataManager.DroppedAwardItems;

  public static Dictionary<int, int> GetEndlessDroppedItemDict()
  {
    return FightDataManager.TmpDroppedAwardItems;
  }

  public static BattleModelLuaData GetBattleModelData()
  {
    BattleModeData battleModeData = TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData();
    LuaCSharpBridgeUtil.battleModelLuaData.Reset();
    if (battleModeData == null)
      return LuaCSharpBridgeUtil.battleModelLuaData;
    LuaCSharpBridgeUtil.battleModelLuaData.levelType = battleModeData.levelSht.LevelType;
    if (battleModeData is TimeLimitMode timeLimitMode)
    {
      LuaCSharpBridgeUtil.battleModelLuaData.timer = timeLimitMode.allSecond;
      LuaCSharpBridgeUtil.battleModelLuaData.emyCount = timeLimitMode.liveEmyCount;
      LuaCSharpBridgeUtil.battleModelLuaData.isShow = true;
    }
    else if (battleModeData is SurvivalMode survivalMode)
    {
      LuaCSharpBridgeUtil.battleModelLuaData.timer = survivalMode.allSecond;
      LuaCSharpBridgeUtil.battleModelLuaData.isShow = true;
    }
    return LuaCSharpBridgeUtil.battleModelLuaData;
  }

  public static long GetSettleGainExp() => 0;

  public static IList<BackPackItem> GetSettleRewardInfos() => (IList<BackPackItem>) null;

  public static List<int> GetSettleTaskInfos() => (List<int>) null;

  public static InteractiveUnit GetTowerPurchaseInteractive()
  {
    return TowerPurchaseComponent.interactiveUnit;
  }

  public static Dictionary<int, AccompanyExpInfo> GetAccompanyExp(ItemType type)
  {
    Dictionary<int, AccompanyExpInfo> dictionary;
    return FightDataManager.fightExpDataRecord.allAccompanyExpDict.TryGetValue(type, out dictionary) ? dictionary : (Dictionary<int, AccompanyExpInfo>) null;
  }

  public static int GetRareSubIconID(int buffID)
  {
    BuffSht buffSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<BuffSht>(buffID);
    if (buffSht != null)
    {
      if (LuaCSharpBridgeUtil.buffRareSubDic == null)
        LuaCSharpBridgeUtil.SetRareSubDic();
      Dictionary<int, int> dictionary;
      if (LuaCSharpBridgeUtil.buffRareSubDic.TryGetValue(buffSht.Rare, out dictionary))
      {
        int subBuffType = (int) buffSht.SubBuffType;
        if (dictionary.ContainsKey(subBuffType))
          return dictionary[subBuffType];
      }
    }
    return 0;
  }

  private static void SetRareSubDic()
  {
    LuaCSharpBridgeUtil.buffRareSubDic = new Dictionary<int, Dictionary<int, int>>();
    string[] strArray1 = "1_1_61270101,2_1_61270102,3_1_61270103,1_2_61270104,2_2_61270105,3_2_61270106,1_3_61270107,2_3_61270108,3_3_61270109,1_4_61270110,2_4_61270111,3_4_61270112,1_5_61270113,2_5_61270114,3_5_61270115".Split(',', StringSplitOptions.None);
    if (strArray1 == null || strArray1.Length == 0)
      return;
    for (int index = 0; index < strArray1.Length; ++index)
    {
      string[] strArray2 = strArray1[index].Split('_', StringSplitOptions.None);
      if (strArray2.Length != 3)
      {
        LogManager.LogError($"@策划 GameConfig 的RareElementIcon 配置有问题  index{index}");
      }
      else
      {
        int result1;
        int result2;
        int result3;
        if (int.TryParse(strArray2[0], out result1) & int.TryParse(strArray2[1], out result2) & int.TryParse(strArray2[2], out result3))
        {
          if (!LuaCSharpBridgeUtil.buffRareSubDic.ContainsKey(result1))
            LuaCSharpBridgeUtil.buffRareSubDic[result1] = new Dictionary<int, int>();
          LuaCSharpBridgeUtil.buffRareSubDic[result1][result2] = result3;
        }
        else
          LogManager.LogError($"@策划 GameConfig 的RareElementIcon 解析出现问题  index{index}");
      }
    }
  }

  public static List<BuffManager.KeepBuffData> GetAllBuffs()
  {
    return TPS.RunTime.Singleton<BuffManager>.GetInstance().GetCharacterBuffs();
  }

  public static void RemoveCharaBuff(int buffID, int layer = -1)
  {
    if (buffID <= 0)
      LogManager.LuaLogError("移除buff数据有问题");
    else
      TPS.RunTime.Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) TPS.RunTime.Singleton<CharacterManager>.instance.Character, buffID, layer);
  }

  public static void SelectBuff(List<int> allBuff, int selectID)
  {
    TPS.RunTime.Singleton<BuffManager>.instance.AddBuffData(allBuff, selectID);
  }

  public static bool GetCharacterBuffUnit(int buffID, out BuffUnit data)
  {
    return TPS.RunTime.Singleton<BuffManager>.instance.GetCharacterBuff(buffID, out data);
  }

  public static List<int> GetShopRelics() => TPS.RunTime.Singleton<BuffManager>.instance.shopRelicList;

  public static List<int> GetRoomShopRelics() => TPS.RunTime.Singleton<BuffManager>.instance.roomRelicList;

  public static bool CharaRandomGetRelic(out int oldBuffID, out int newBuffID)
  {
    return TPS.RunTime.Singleton<BuffManager>.instance.CharaRandomGetRelic(out oldBuffID, out newBuffID);
  }

  public static void ChangeCharaCard(int oldID, int newID)
  {
    TPS.RunTime.Singleton<BuffManager>.instance.ChangeCharaCard(oldID, newID);
  }

  public static float GetRemainDurationTime(BuffUnit buffUnit)
  {
    return buffUnit == null ? 0.0f : buffUnit.RemainDurationTime;
  }

  public static int GetAllPointNum() => TPS.RunTime.Singleton<MapManager>.instance.maxLayer;

  public static int GetMapCurLayer() => TPS.RunTime.Singleton<MapManager>.instance.curRoomIndex;

  public static void InteractionEnd(int entityID)
  {
    EntityUnit unit = TPS.RunTime.Singleton<EntityManager>.instance.GetUnit(entityID);
    if (unit == null)
      LogManager.LuaLogError($"没有发现 UID={entityID} 的EntityUnit");
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) unit, nameof (InteractionEnd), 2);
  }

  public static void UseInterEnd(int entityID, int useType)
  {
    EntityUnit unit = TPS.RunTime.Singleton<EntityManager>.instance.GetUnit(entityID);
    if (unit == null)
    {
      LogManager.LuaLogError($"没有发现 UID={entityID} 的EntityUnit");
    }
    else
    {
      LuaCSharpBridgeUtil.UseInterEntityID = entityID;
      if (useType == 1)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) unit, "InteractionEnd", useType);
    }
  }

  public static float CalculateRogueItemPrice(float basePrice, int wave)
  {
    return FormulaCalculate.GetRogueShopPrice(TPS.RunTime.Singleton<CharacterManager>.instance.Character.GetAttrValue(AttributeType.Discount, AttributeStateType.Final, false), basePrice, wave);
  }

  public static void PutRogueItemsToPools(List<BuildItemData> itemList, int enumIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return;
    battleModeData.poolData?.PutItemsToPool(itemList, enumIndex);
  }

  public static void RecordLockRogueItems(List<BuildItemData> itemList, int enumIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return;
    battleModeData.poolData?.RecordLockItems(itemList, enumIndex);
  }

  public static void SelectRoguePoolItems(List<BuildItemData> itemList, int enumIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return;
    battleModeData.poolData?.SelectBuildItemFromRogueReward(itemList, enumIndex);
  }

  public static List<BuildItemData> GetRoguePoolItems(int count, int enumIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return (List<BuildItemData>) null;
    return battleModeData.poolData?.GetRogueRewardItems(count, enumIndex);
  }

  public static List<(int, int)> GetLevelModItems()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.levelModData?.allLevelMods;
  }

  public static List<(int, int)> GetOwnerLevelModItems()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.levelModData?.ownerLevelMods;
  }

  public static void SelectLevelModItem(int itemID, int lv = 1)
  {
    TPS.RunTime.Singleton<LevelManager>.instance.levelModData?.SelectLevelModItem(itemID, lv);
  }

  public static void SelectRandomUpgradeModItem(int itemID, int lv = 1)
  {
    TPS.RunTime.Singleton<LevelManager>.instance.levelModData?.SelectRandomUpgradeModItem(itemID, lv);
  }

  public static Dictionary<int, int> GetOwnerRandomUpgradeItems()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.levelModData?.GetOwnerRandomUpgradeMods();
  }

  public static List<BuildItemData> GetLockRogueItems(int enumIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return (List<BuildItemData>) null;
    return battleModeData.poolData?.GetLockRogueItems(enumIndex);
  }

  public static List<int> GetHadSelectRogueItems(int typeIndex)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return (List<int>) null;
    return battleModeData.poolData?.selectItems;
  }

  public static int GetRogueGoldNum()
  {
    int rogueGoldNum = 0;
    if (TPS.RunTime.Singleton<TeamManager>.instance.TeamUnit != null)
      rogueGoldNum = (int) TPS.RunTime.Singleton<TeamManager>.instance.TeamUnit.GetAttrValue(AttributeType.Gold, AttributeStateType.Final, false);
    return rogueGoldNum;
  }

  public static void ChangeRogueGold(int changeNum)
  {
    TPS.RunTime.Singleton<TeamManager>.instance.TeamUnit.AddAttrValue(AttributeType.Gold, (float) changeNum);
  }

  public static int GetRogueBuildCount() => RoguePoolData.CurBuildCount;

  public static void DispatchRogueBuildItem() => QuestEvent.GetRogueBuildAward();

  public static int GetOwnerBuildItemNum(int itemID)
  {
    if (!(TPS.RunTime.Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData))
      return 0;
    RoguePoolData poolData = battleModeData.poolData;
    return poolData == null ? 0 : poolData.GetOwnerNum(itemID);
  }

  public static void BlockAim()
  {
    TPS.RunTime.Singleton<UIGuidManager>.instance.SetActive(false);
    GameEventInteractBubble.SetCanvasActive(false);
  }

  public static void ReleaseAim()
  {
    TPS.RunTime.Singleton<UIGuidManager>.instance.SetActive(true);
    GameEventInteractBubble.SetCanvasActive(true);
  }

  public static void SetInteractiveUICanvasActive(bool show)
  {
    GameEventInteractBubble.SetCanvasActive(show);
  }

  public static void StartProcedure(string procedureName)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("LuaProcedure", procedureName);
  }

  public static void SetMainSceneIncipientUIName(string name)
  {
  }

  public static void OpenLoading()
  {
    TPS.RunTime.Singleton<VideoManager>.instance.PlayLoadingMedia();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoadingWindow);
    GameEntry.Lua.TryOpenBroadcastWindow();
  }

  public static void UpdateLoading(int progress)
  {
    GlobalEvent.DispatchEvent("UIUpdateLoading", (object) progress);
  }

  public static void CloseLoading() => GlobalEvent.DispatchEvent("UICloseLoading");

  public static bool IsProcedureBattle() => GameEntry.Procedure.CurrentProcedure is ProcedureBattle;

  public static bool IsProcedureBattleTest()
  {
    return GameEntry.Procedure.CurrentProcedure is ProcedureBattleTest;
  }

  public static bool IsProcedureMain() => GameEntry.Procedure.CurrentProcedure is ProcedureCity;

  public static bool IsInMainCity() => TPS.RunTime.Singleton<LevelManager>.instance.isInMainCity;

  public static bool IsInProcedureLaunch()
  {
    return GameEntry.Procedure.CurrentProcedure is ProcedureLaunch;
  }

  public static bool IsNormalLoading()
  {
    LevelSht levelSht = TPS.RunTime.Singleton<LevelManager>.instance.levelSht;
    bool flag = levelSht != null && levelSht.LoadingType == 0;
    return !VideoManager.GetLoadingVideoIsPlaying() & flag;
  }

  public static void StartFungus(int fungusID)
  {
    FungusSht fungusSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<FungusSht>(fungusID);
    if (fungusSht == null)
      LogManager.LogError($"@策划 没有获取到FungusSht数据 ID={fungusID}");
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) null);
  }

  public static bool LuaGetDialogueState()
  {
    return MonoSingleton<DialogueManager>.Instance.GetIsPlaying();
  }

  public static bool LuaGetDialogueState(DialogueType dialogueType)
  {
    return MonoSingleton<DialogueManager>.Instance.GetIsPlaying(dialogueType);
  }

  public static int GetLevelID() => TPS.RunTime.Singleton<LevelManager>.instance.levelID;

  public static int GetCityID() => TPS.RunTime.Singleton<LevelManager>.instance.chapterID;

  public static LevelSht GetLevelSht() => TPS.RunTime.Singleton<LevelManager>.instance.levelSht;

  public static bool GetIsInCity() => LevelManager.InCity;

  public static int GetMainPosition() => LevelManager.MainPosition;

  public static int GetSupport1Position() => LevelManager.Support1Position;

  public static int GetSupport2Position() => LevelManager.Support2Position;

  public static void SetChapterData(int chapterID)
  {
    if (chapterID <= 0)
      LogManager.LogError("关卡进入数据有问题");
    else
      TPS.RunTime.Singleton<LevelManager>.instance.SetChapterData(chapterID);
  }

  public static void SetChestlingData(int chestlingCount)
  {
    TPS.RunTime.Singleton<LevelManager>.instance.levelChestlingData?.SetChestlingData(chestlingCount);
  }

  public static int GetChestlingData()
  {
    LevelChestlingData levelChestlingData = TPS.RunTime.Singleton<LevelManager>.instance.levelChestlingData;
    return levelChestlingData == null ? 0 : levelChestlingData.chestlingCount;
  }

  public static int GetKillChestlingData() => FightDataManager.hadKillChestlingNum;

  public static int GetShootScore() => FightDataManager.InteractiveShootScore;

  public static int GetRangeShotCount() => FightDataManager.ShootingRangeShotCount;

  public static int GetRangeShotScore() => FightDataManager.ShootingRangeShotScore;

  public static int GetRangeCriticalShotCount() => FightDataManager.ShootingRangeCriticalShotCount;

  public static int GetRangeCriticalShotScore() => FightDataManager.ShootingRangeCriticalShotScore;

  public static int GetQuestTimerValue() => FightDataManager.questTimerData.GetQuestTimerValue();

  private static List<string> MultiplayerGetAleartBuffs()
  {
    List<int> alertLevelBuffMods = TPS.RunTime.Singleton<RoomManagerDemo>.instance.GetAlertLevelBuffMods();
    if (alertLevelBuffMods == null || alertLevelBuffMods.Count <= 0)
      return (List<string>) null;
    List<string> aleartBuffs = new List<string>();
    foreach (int key in alertLevelBuffMods)
    {
      BuffSht buffSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<BuffSht>(key);
      if (buffSht != null)
        aleartBuffs.Add(buffSht.ShowName);
    }
    return aleartBuffs;
  }

  private static List<string> MultiplayerGetAleartMods()
  {
    List<int> alertLevelBuffMods = TPS.RunTime.Singleton<RoomManagerDemo>.instance.GetAlertLevelBuffMods();
    if (alertLevelBuffMods == null || alertLevelBuffMods.Count <= 0)
      return (List<string>) null;
    List<string> aleartMods = new List<string>();
    foreach (int key in alertLevelBuffMods)
    {
      ModSht modSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ModSht>(key);
      if (modSht != null)
      {
        string modLanguageDes = modSht.GetModLanguageDes(1);
        if (!string.IsNullOrEmpty(modLanguageDes))
          aleartMods.Add(modLanguageDes);
      }
    }
    return aleartMods;
  }

  public static List<string> GetAlertBuffs()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return LuaCSharpBridgeUtil.MultiplayerGetAleartBuffs();
    List<int> alertBuffList = TPS.RunTime.Singleton<LevelManager>.instance.levelAlertInfoData?.alertBuffList;
    if (alertBuffList == null || alertBuffList.Count <= 0)
      return (List<string>) null;
    List<string> alertBuffs = new List<string>();
    foreach (int key in alertBuffList)
    {
      BuffSht buffSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<BuffSht>(key);
      if (buffSht != null)
        alertBuffs.Add(buffSht.ShowName);
      else
        LogManager.LogError($"@策划 没有获取到BuffSht数据 ID={key}");
    }
    return alertBuffs;
  }

  public static List<string> GetAlertMods()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return LuaCSharpBridgeUtil.MultiplayerGetAleartMods();
    List<int> alertModList = TPS.RunTime.Singleton<LevelManager>.instance.levelAlertInfoData?.alertModList;
    if (alertModList == null || alertModList.Count <= 0)
      return (List<string>) null;
    List<string> alertMods = new List<string>();
    foreach (int key in alertModList)
    {
      ModSht modSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ModSht>(key);
      if (modSht != null)
      {
        string modLanguageDes = modSht.GetModLanguageDes(1);
        if (!string.IsNullOrEmpty(modLanguageDes))
          alertMods.Add(modLanguageDes);
      }
      else
        LogManager.LogError($"@策划 没有获取到ModSht数据 ID={key}");
    }
    return alertMods;
  }

  public static void EnterFight(
    int levelID,
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> mechaDataList,
    Dictionary<int, ItemData> servantDataList,
    Dictionary<int, ItemData> towerDataList,
    PetItemData petItemData = null,
    List<ItemData> wheels = null)
  {
    if (characterIDs == null || levelID < 0)
    {
      LogManager.LogError("进入战斗数据有问题>>>>>>>>>>>>>>>>>>");
    }
    else
    {
      foreach (KeyValuePair<int, ItemData> characterId in characterIDs)
      {
        int num;
        ItemData itemData1;
        characterId.Deconstruct(out num, out itemData1);
        int suffix = num;
        ItemData itemData2 = itemData1;
        if (Enum.IsDefined(typeof (RoomManagerDemo.NetworkedIdSuffix), (object) suffix))
          itemData2.NetworkedId = RoomManagerDemo.ComposeNetworkedId(TPS.RunTime.Singleton<RoomManagerDemo>.instance.myNetworkedId, (RoomManagerDemo.NetworkedIdSuffix) suffix);
      }
      if (GameEntry.Procedure.CurrentProcedure is ProcedureBattle && (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.GameCalculate) != TPS.RunTime.Battle.GameState.Null)
      {
        GameEntry.Lua.CloseAllWindow();
        FightDataManager.ClearBattleData((Action) (() => FightDataManager.StartNextFight(levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels)));
      }
      else
      {
        QuestEvent.LoadStart();
        if (TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<LevelSht>(levelID).NodeType == TPSData.NodeType.Normal)
          QuestEvent.NormalLoadStart();
        if (GameEntry.Procedure.CurrentProcedure is ProcedurePlayEnterGameAnim currentProcedure)
        {
          currentProcedure.OnEnterGameAniFinish = (Action) (() =>
          {
            TPS.RunTime.Singleton<LevelManager>.instance.EnterNewLevel(levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels);
            LuaCSharpBridgeUtil.PreOpenLoadingWin();
          });
        }
        else
        {
          TPS.RunTime.Singleton<LevelManager>.instance.EnterNewLevel(levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels);
          LuaCSharpBridgeUtil.PreOpenLoadingWin();
        }
      }
    }
  }

  private static void PreOpenLoadingWin()
  {
    GameEntry.Lua.SetBgState(true);
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoadingWindow);
    GameEntry.Lua.TryOpenBroadcastWindow();
  }

  public static void EnterPlotLevel(int levelID)
  {
    TPS.RunTime.Singleton<LevelManager>.instance.EnterNewLevel(levelID, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null);
  }

  public static void ChangePositionCharacter(
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> MechaDataList,
    Dictionary<int, ItemData> ServantDataList)
  {
    TPS.RunTime.Singleton<LevelManager>.instance.SetCharacterSquad(characterIDs);
    TPS.RunTime.Singleton<LevelManager>.instance.SetMechaSquad(MechaDataList);
    TPS.RunTime.Singleton<LevelManager>.instance.SetServantSquad(ServantDataList);
  }

  public static bool GetExitLevelID(out int chapterID, out int levelID)
  {
    levelID = TPS.RunTime.Singleton<LevelManager>.GetInstance().levelID;
    chapterID = TPS.RunTime.Singleton<LevelManager>.GetInstance().chapterID;
    return FightDataManager.GameState <= TPS.RunTime.Battle.GameState.GameEnd && FightDataManager.GameState > TPS.RunTime.Battle.GameState.GameFight;
  }

  public static int LuaGetLastLevelID()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.lastLevelID == 0 ? TPS.RunTime.Singleton<LevelManager>.instance.levelID : TPS.RunTime.Singleton<LevelManager>.instance.lastLevelID;
  }

  public static bool BattleIsWon() => (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.GamePass) != 0;

  public static bool BattleIsEnd() => FightDataManager.FightIsEnd();

  public static bool BattleIsCalculated()
  {
    return (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.GameCalculate) != 0;
  }

  public static List<int> GetAllFightCharacterID()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.GetAllFightCharacterID();
  }

  public static bool GetIsMainCity()
  {
    if (TPS.RunTime.Singleton<LevelManager>.instance.levelSht == null)
      return false;
    return TPS.RunTime.Singleton<LevelManager>.instance.levelSht.ID == LevelManager.MainLevelID || TPS.RunTime.Singleton<LevelManager>.instance.levelSht.ID == 43400332;
  }

  public static bool GetIsSceneCity()
  {
    return LuaCSharpBridgeUtil.GetIsInCity() && !LuaCSharpBridgeUtil.GetIsSceneGuild() && !LuaCSharpBridgeUtil.GetIsMainCity();
  }

  public static bool GetIsSceneGuild() => TPS.RunTime.Singleton<GuildSceneManager>.instance.IsGuildScene();

  public static int LuaGetActiveRoomID()
  {
    RoomBase activeRoom = TPS.RunTime.Singleton<MapManager>.instance.activeRoom;
    return activeRoom == null ? 0 : activeRoom.roomSht.ID;
  }

  public static RoomSht LuaGetActiveRoomSht() => TPS.RunTime.Singleton<MapManager>.instance.activeRoom?.roomSht;

  public static bool LuaGetIsFightingRoom()
  {
    RoomBase activeRoom = TPS.RunTime.Singleton<MapManager>.instance.activeRoom;
    return activeRoom != null && activeRoom.curRoomState == RoomState.Fighting;
  }

  public static void StartNextLevelFight(
    int nextLevelID,
    int levelID,
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> mechaDataList,
    Dictionary<int, ItemData> servantDataList,
    Dictionary<int, ItemData> towerDataList,
    PetItemData petItemData = null,
    List<ItemData> wheels = null)
  {
    if (FightDataManager.GameState == TPS.RunTime.Battle.GameState.GameCalculate)
      FightDataManager.StartNextFight(nextLevelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels);
    else
      LogManager.LogError($"严重Bug ,开始下一关卡战斗状态出错 state={FightDataManager.GameState}");
  }

  public static void RepeatCurLevelFight(int levelID)
  {
    if (FightDataManager.GameState == TPS.RunTime.Battle.GameState.GameCalculate)
      FightDataManager.RepeatCurFight();
    else
      LogManager.LogError($"严重Bug ,重新开始当前关卡战斗状态出错 state={FightDataManager.GameState}");
  }

  public static List<SettleDataResponse> GetSettleDataResponse()
  {
    return FightDataManager.settleDataRespList;
  }

  public static List<SceneGameSettleDataPush> GetSceneGameSettleDataPush()
  {
    return FightDataManager.sceneGameSettleDataPushList;
  }

  public static SettleDataResponse GetTempSettleDataResponse()
  {
    List<SettleDataResponse> settleDataRespList = FightDataManager.settleDataRespList;
    return LinqExtensions.IsNullOrEmpty<SettleDataResponse>((IList<SettleDataResponse>) settleDataRespList) ? (SettleDataResponse) null : settleDataRespList[0];
  }

  public static void ExitFightToMain() => FightDataManager.ReturnToMainState();

  public static void LeaveCityToMainCity() => FightDataManager.ToMainStateWithClearBattleData();

  public static bool GetNextDetailStatus() => LuaCSharpBridgeUtil._openNextDetail;

  public static void SetNextDetailStatus(bool isOpen)
  {
    LuaCSharpBridgeUtil._openNextDetail = isOpen;
  }

  public static void SetEnterFightPort(string type)
  {
    LuaCSharpBridgeUtil.enterPort = type;
    if (type == "NormalEnter")
      LuaCSharpBridgeUtil.SetLeaveFightPort("BackToMap");
    else
      LuaCSharpBridgeUtil.SetLeaveFightPort("BackToMain");
  }

  public static string GetEnterFightPort() => LuaCSharpBridgeUtil.enterPort;

  public static bool CanEndFightQuickly()
  {
    return LuaCSharpBridgeUtil.enterPort == "MemoryEnter" || 43400001 != TPS.RunTime.Singleton<LevelManager>.instance.levelID;
  }

  public static void SetLeaveFightPort(string type) => LuaCSharpBridgeUtil.leavePort = type;

  public static string GetLeaveFightPort() => LuaCSharpBridgeUtil.leavePort;

  public static void SetAntiAddictionState(bool isTrue)
  {
    LuaCSharpBridgeUtil._antiAddictionState = isTrue;
  }

  public static bool GetAntiAddictionState() => LuaCSharpBridgeUtil._antiAddictionState;

  public static void BattleCalculateEnd()
  {
    if ((FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.GameCalculate) == TPS.RunTime.Battle.GameState.Null)
      LogManager.LogError($"[BattleCalculateEnd]重复结算, 关卡ID={TPS.RunTime.Singleton<LevelManager>.instance.levelID}");
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent("CalculateWinShowEnd");
  }

  public static void SetGamePass()
  {
    if (TPS.RunTime.Singleton<LevelManager>.instance.levelSht.LevelType == LevelType.Endless)
    {
      LuaCSharpBridgeUtil.EndEndlessGame();
    }
    else
    {
      LevelSht levelSht = TPS.RunTime.Singleton<LevelManager>.instance.levelSht;
      if (LuaCSharpBridgeUtil.GetEnterFightPort() != "MemoryEnter" && levelSht.EndCameraMove > 0)
        return;
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass);
    }
  }

  private static void EndEndlessGame()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", TPS.RunTime.Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    CheatCommands.CommandSetQuest(true);
    TPS.RunTime.Singleton<AudioManager>.instance.PlayBeUnitVoc(61250259, gameObject: TPS.RunTime.Singleton<CharacterManager>.GetInstance().Character.beObject.gameObject);
    TPS.RunTime.Singleton<AudioManager>.instance.PlayBeUnitVoice(61250264);
    TPS.RunTime.Singleton<CameraManager>.GetInstance().ExitEffect(GameConfigUtilities.BattleOverEffectID[0], onCompleteCB: (CallBack) (() =>
    {
      CheatCommands.CommandSetQuest(false);
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass);
    }));
  }

  public static void EndStoryGame()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", TPS.RunTime.Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    CheatCommands.CommandSetQuest(true);
    TPS.RunTime.Singleton<AudioManager>.instance.PlayBeUnitVoc(61250259);
    TPS.RunTime.Singleton<AudioManager>.instance.PlayBeUnitVoice(61250264);
    TPS.RunTime.Singleton<CameraManager>.GetInstance().ExitEffect(GameConfigUtilities.BattleOverEffectID[0], onCompleteCB: (CallBack) (() =>
    {
      CheatCommands.CommandSetQuest(false);
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass);
    }));
  }

  public static void EndBattle()
  {
    if (TPS.RunTime.Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      LuaCSharpBridgeUtil.LeaveCityToMainCity();
      if (TPS.RunTime.Singleton<RoomManagerDemo>.instance.IsInTeam())
        NetworkManager.SendProtoMessage((IMessage) new OperateTeamRequest()
        {
          Type = TeamOperateType.ExitTeam
        });
      TPS.RunTime.Singleton<QuestManager>.instance.ClearAllQuest();
      FightDataManager.SendMultiPlayerSettleDataRequest();
    }
    else
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameDefeat);
  }

  public static void SetFightCalculateOperateType(CalculateOperateType operateType)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CalculateOperateType>("CalculateOperateEvent", operateType);
  }

  public static void SetFightAgain()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CalculateOperateType>("ChangeCalculateOperateEvent", CalculateOperateType.RepeatFight);
  }

  public static int LuaGetBattleTimer()
  {
    return TPS.RunTime.Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? (int) FightDataManager.MultiplayerBattleTimer : (int) FightDataManager.BattleTimer;
  }

  public static int GetUnitWeaponItemID(int characterID)
  {
    if (characterID == 0)
      return 0;
    CharacterUnit unitByExcelId = TPS.RunTime.Singleton<CharacterManager>.instance.GetUnitByExcelID(characterID, true);
    if (unitByExcelId != null)
      return unitByExcelId.WeaponItemID;
    LogManager.LogError($"Cant Find CharacterUnit By CharacterID={characterID}");
    return 0;
  }

  public static float GetUnitFinalOutAttr(int characterID, AttributeType attrType)
  {
    ItemData dataByCharacterId = TPS.RunTime.Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterID);
    if (dataByCharacterId == null)
    {
      LogManager.LogError($"Cant Find CharacterFrameData By CharacterID={characterID}");
      return 0.0f;
    }
    CharacterUnit unitByExcelId = TPS.RunTime.Singleton<CharacterManager>.instance.GetUnitByExcelID(characterID, true);
    if (unitByExcelId == null)
    {
      LogManager.LogError($"Cant Find CharacterUnit By CharacterID={characterID}");
      return 0.0f;
    }
    ItemData weaponItemData = unitByExcelId.GetWeaponItemData();
    FriendCampUnitType friendCampType = unitByExcelId.BeUnitToFriendCampType();
    return LuaCSharpBridgeUtil.GetUnitFinalOutAttr(dataByCharacterId, weaponItemData, attrType, friendCampType);
  }

  public static Dictionary<int, float> GetWeaponSystemAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<SystemAttributeType> systemAttrs,
    FriendCampUnitType characterType,
    bool fromPoolDict = false)
  {
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context = LuaCSharpBridgeUtil.PrepareWeaponSystemAttrsContext(frameData, weaponData, systemAttrs, characterType);
    if (context == null)
      return (Dictionary<int, float>) null;
    try
    {
      Dictionary<int, float> resultDict = fromPoolDict ? IDictionaryPool<int, float>.Get() : new Dictionary<int, float>();
      LuaCSharpBridgeUtil.CalculateSystemAttributes(context, resultDict);
      LuaCSharpBridgeUtil.ProcessElementFlagDamage(context, resultDict);
      return resultDict;
    }
    finally
    {
      LuaCSharpBridgeUtil.ReleasePooledResources(context.AttributeList, context.SystemAttrList);
    }
  }

  public static List<UnitFinalOutAttrResult> GetListWeaponSystemAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<SystemAttributeType> systemAttrs,
    FriendCampUnitType characterType)
  {
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context = LuaCSharpBridgeUtil.PrepareWeaponSystemAttrsContext(frameData, weaponData, systemAttrs, characterType);
    if (context == null)
      return (List<UnitFinalOutAttrResult>) null;
    Dictionary<int, float> modValDic = IDictionaryPool<int, float>.Get();
    try
    {
      LuaCSharpBridgeUtil.CalculateSystemAttributes(context, modValDic);
      WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
      float[] resultElementNumbers1;
      ElementFlagUtility.CalculateSystemAttributeCombine(shtByItemLinkId.ID, AttributeCalculateUtility.GetWeaponElementAttr(weaponData), context.FixedNum, ref modValDic, true, out ElementFlag[] _, out resultElementNumbers1, true);
      float[] resultElementNumbers2;
      ElementFlagUtility.CalculateSystemAttributeCombine(shtByItemLinkId.ID, AttributeCalculateUtility.GetWeaponElementAttr(weaponData), context.FixedNum, ref modValDic, false, out ElementFlag[] _, out resultElementNumbers2, true);
      float[] elementNumbers = context.CalculateWeaponElementFlagDmg ? resultElementNumbers2 : resultElementNumbers1;
      if (LuaCSharpBridgeUtil.ShouldProcessElementFlagDamage(context, elementNumbers))
        LuaCSharpBridgeUtil.ProcessElementFlagDamage(context, modValDic);
      LuaCSharpBridgeUtil.ConvertDictionaryToList(modValDic);
      return LuaCSharpBridgeUtil.weaponAttrList;
    }
    finally
    {
      if (modValDic != null)
        IDictionaryPool<int, float>.Release(modValDic);
      LuaCSharpBridgeUtil.ReleasePooledResources(context.AttributeList, context.SystemAttrList);
    }
  }

  public static void GetSkillAttrForLinkWeapon(
    AllSkillSht skillSht,
    ItemData weaponData,
    FriendCampUnitType characterType,
    out float critResult,
    out float multResult,
    out float triggerRateResult)
  {
    critResult = skillSht != null ? skillSht.SkillCrit : 0.0f;
    multResult = skillSht != null ? skillSht.SkillCritMult : 0.0f;
    triggerRateResult = skillSht != null ? skillSht.SkillTriggerRate : 0.0f;
    List<AttributeType> attributeTypeList = IPool<AttributeType>.Get();
    attributeTypeList.Add(AttributeType.Crit);
    attributeTypeList.Add(AttributeType.CritMult);
    attributeTypeList.Add(AttributeType.TriggerRate);
    Dictionary<int, float> resultDict = IDictionaryPool<int, float>.Get();
    AttributeCalculateUtility.GetWeaponModMultNum(weaponData, attributeTypeList, ref resultDict);
    IPool<AttributeType>.Release(attributeTypeList);
    float num1;
    resultDict.TryGetValue(8, out num1);
    critResult *= 1f + num1;
    float num2;
    resultDict.TryGetValue(9, out num2);
    multResult *= 1f + num2;
    IDictionaryPool<int, float>.Release(resultDict);
  }

  private static void ConvertDictionaryToList(Dictionary<int, float> dict)
  {
    // ISSUE: explicit non-virtual call
    if (dict == null || (dict.Count) <= 0)
      return;
    if (LuaCSharpBridgeUtil.weaponAttrList == null)
      LuaCSharpBridgeUtil.weaponAttrList = new List<UnitFinalOutAttrResult>(dict.Count);
    LuaCSharpBridgeUtil.weaponAttrList.Clear();
    if (LuaCSharpBridgeUtil.weaponAttrList.Capacity < dict.Count)
      LuaCSharpBridgeUtil.weaponAttrList.Capacity = dict.Count;
    foreach (KeyValuePair<int, float> keyValuePair in dict)
      LuaCSharpBridgeUtil.weaponAttrList.Add(new UnitFinalOutAttrResult()
      {
        attributeKey = keyValuePair.Key,
        finalNum = keyValuePair.Value
      });
  }

  private static void AttrDict2List(Dictionary<int, float> dict)
  {
    LuaCSharpBridgeUtil.ConvertDictionaryToList(dict);
  }

  private static LuaCSharpBridgeUtil.WeaponSystemAttrsContext PrepareWeaponSystemAttrsContext(
    ItemData frameData,
    ItemData weaponData,
    List<SystemAttributeType> systemAttrs,
    FriendCampUnitType characterType)
  {
    if (LinqExtensions.IsNullOrEmpty<SystemAttributeType>((IList<SystemAttributeType>) systemAttrs))
      return (LuaCSharpBridgeUtil.WeaponSystemAttrsContext) null;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find WeaponSht By ItemID={weaponData.ItemID}");
      return (LuaCSharpBridgeUtil.WeaponSystemAttrsContext) null;
    }
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context = new LuaCSharpBridgeUtil.WeaponSystemAttrsContext()
    {
      WeaponSht = shtByItemLinkId,
      AttributeList = IPool<AttributeType>.Get(),
      SystemAttrList = IPool<SystemAttributeType>.Get()
    };
    context.AttributeList.Capacity = systemAttrs.Count + 1;
    context.SystemAttrList.Capacity = systemAttrs.Count + 1;
    LuaCSharpBridgeUtil.ProcessSystemAttributes(systemAttrs, context);
    LuaCSharpBridgeUtil.ProcessElementAttributes(context);
    LuaCSharpBridgeUtil.PrepareCalculationData(frameData, weaponData, characterType, context);
    return context;
  }

  private static void ProcessSystemAttributes(
    List<SystemAttributeType> systemAttrs,
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context)
  {
    for (int index = 0; index < systemAttrs.Count; ++index)
    {
      switch (systemAttrs[index])
      {
        case SystemAttributeType.ChargeWeaponElementFlagDmg:
          context.CalculateWeaponElementFlagDmg = true;
          context.ContainElementAttr = true;
          break;
        case SystemAttributeType.RangeWeaponElementFlagDmg:
          context.CalculateRangeWeaponElementFlagDmg = true;
          context.ContainElementAttr = true;
          break;
        default:
          AttributeType attributeType = ExcelUtility.SystemAttr2AttrType((int) systemAttrs[index], out bool _);
          if (attributeType > AttributeType.Null && attributeType < AttributeType.MaxCount)
          {
            if (ElementFlagUtility.AttributeTypeToElement(attributeType) != ElementFlag.Null)
              context.ContainElementAttr = true;
            context.AttributeList.Add(attributeType);
            context.SystemAttrList.Add(systemAttrs[index]);
            break;
          }
          break;
      }
    }
  }

  private static void ProcessElementAttributes(
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context)
  {
    if (context.CalculateWeaponElementFlagDmg)
      LuaCSharpBridgeUtil.ProcessElementAttributesByType("ChargeWPElement", context);
    if (!context.CalculateRangeWeaponElementFlagDmg)
      return;
    LuaCSharpBridgeUtil.ProcessElementAttributesByType("RangeWPElement", context);
  }

  private static void ProcessElementAttributesByType(
    string elementPrefix,
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context)
  {
    for (int index = 0; index <= 10; ++index)
    {
      SystemAttributeType attributeType1;
      if (AttributeTypeUtility.GetSystemAttributeByString($"{elementPrefix}{index}Dmg", out attributeType1) && !context.SystemAttrList.Contains(attributeType1))
      {
        AttributeType attributeType2 = ExcelUtility.SystemAttr2AttrType((int) attributeType1, out bool _);
        if (attributeType2 > AttributeType.Null && attributeType2 < AttributeType.MaxCount)
        {
          context.AttributeList.Add(attributeType2);
          context.SystemAttrList.Add(attributeType1);
        }
      }
    }
  }

  private static void PrepareCalculationData(
    ItemData frameData,
    ItemData weaponData,
    FriendCampUnitType characterType,
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context)
  {
    context.FinalOutDict = LuaCSharpBridgeUtil.GetUnitFinalOutAttrs(frameData, weaponData, context.AttributeList, characterType);
    context.FixedNum = context.ContainElementAttr ? TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.WeaponElementFlagDmgFix, out float _, out float _, out float _, out float _, out float _, characterType) : 1f;
    context.ElementMods = context.ContainElementAttr ? AttributeCalculateUtility.GetWeaponElementAttr(weaponData) : (List<(AttributeType, float)>) null;
  }

  private static void CalculateSystemAttributes(
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context,
    Dictionary<int, float> resultDict)
  {
    for (int index = 0; index < context.SystemAttrList.Count; ++index)
    {
      SystemAttributeType systemAttr = context.SystemAttrList[index];
      AttributeType attribute = context.AttributeList[index];
      UnitFinalOutAttrResult finalOutAttrResult;
      float finalOutNum = context.FinalOutDict.TryGetValue((int) attribute, out finalOutAttrResult) ? finalOutAttrResult.finalNum : 0.0f;
      float systemFinalNum;
      bool singleSystemAttr = LuaCSharpBridgeUtil.CalculateSingleSystemAttr(systemAttr, attribute, context.WeaponSht, context.ElementMods, context.FixedNum, finalOutNum, finalOutAttrResult.weaponBase, finalOutAttrResult.modMult, finalOutAttrResult.modAdd, out systemFinalNum);
      resultDict[(int) systemAttr] = singleSystemAttr ? systemFinalNum : 0.0f;
    }
  }

  private static bool ShouldProcessElementFlagDamage(
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context,
    float[] elementNumbers)
  {
    return context.CalculateWeaponElementFlagDmg || context.CalculateRangeWeaponElementFlagDmg;
  }

  private static void ProcessElementFlagDamage(
    LuaCSharpBridgeUtil.WeaponSystemAttrsContext context,
    Dictionary<int, float> resultDict)
  {
    if (context.CalculateWeaponElementFlagDmg)
      LuaCSharpBridgeUtil.ProcessSingleElementFlagDamage(LuaCSharpBridgeUtil.ChargeDmgPrefix, SystemAttributeType.ChargeWeaponElementFlagDmg, resultDict);
    if (!context.CalculateRangeWeaponElementFlagDmg)
      return;
    LuaCSharpBridgeUtil.ProcessSingleElementFlagDamage(LuaCSharpBridgeUtil.RangeDmgPrefix, SystemAttributeType.RangeWeaponElementFlagDmg, resultDict);
  }

  private static void ProcessSingleElementFlagDamage(
    string elementPrefix,
    SystemAttributeType targetSystemAttr,
    Dictionary<int, float> resultDict)
  {
    if (LuaCSharpBridgeUtil.elementValues == null)
      LuaCSharpBridgeUtil.elementValues = new float[11];
    Array.Clear((Array) LuaCSharpBridgeUtil.elementValues, 0, LuaCSharpBridgeUtil.elementValues.Length);
    for (int index = 0; index <= 10; ++index)
    {
      SystemAttributeType attributeType;
      if (AttributeTypeUtility.GetSystemAttributeByString($"{elementPrefix}{index}Dmg", out attributeType))
        resultDict.TryGetValue((int) attributeType, out LuaCSharpBridgeUtil.elementValues[index]);
    }
    float weaponElementFlagDmg = FormulaCalculate.GetChargeWeaponElementFlagDmg(LuaCSharpBridgeUtil.elementValues);
    resultDict[(int) targetSystemAttr] = weaponElementFlagDmg;
  }

  private static void ReleasePooledResources(
    List<AttributeType> attributeList,
    List<SystemAttributeType> systemAttrList)
  {
    IPool<AttributeType>.Release(attributeList);
    IPool<SystemAttributeType>.Release(systemAttrList);
  }

  private static bool CalculateSingleSystemAttr(
    SystemAttributeType systemAttributeType,
    AttributeType attributeType,
    WeaponSht weaponSht,
    List<(AttributeType, float)> elementMods,
    float elementFixNum,
    float finalOutNum,
    float weaponBaseNum,
    float modMult,
    float modAdd,
    out float systemFinalNum)
  {
    systemFinalNum = 0.0f;
    ElementFlag element = ElementFlagUtility.AttributeTypeToElement(attributeType);
    if (element != ElementFlag.Null)
    {
      float modVal = 0.0f;
      for (int index = 0; index < elementMods.Count; ++index)
      {
        if (elementMods[index].Item1 == attributeType)
          modVal += elementMods[index].Item2;
      }
      bool isEqual = LuaCSharpBridgeUtil.EqualWithFinalOut(finalOutNum, elementFixNum, modVal, weaponSht, systemAttributeType, attributeType);
      if (ElementFlagUtility.IsCompositeElement(element))
      {
        systemFinalNum = LuaCSharpBridgeUtil.CalculateCompositeElementAttr(weaponSht, systemAttributeType, attributeType, isEqual, elementFixNum, elementMods);
        return (double) systemFinalNum > 0.0;
      }
      systemFinalNum = LuaCSharpBridgeUtil.CalculateNotCompositeElementAttr(weaponSht, systemAttributeType, attributeType, isEqual, elementFixNum, elementMods);
      return (double) systemFinalNum > 0.0;
    }
    float[] finalNum;
    if (!ExcelUtility.GetWeaponSystemAttributeFixed(weaponSht, systemAttributeType, out finalNum) || finalNum.Length < 2)
      return false;
    systemFinalNum = FormulaCalculate.GetTimeAddFormula(weaponBaseNum, finalNum[0], finalNum[1]) * (1f + modMult) + modAdd;
    return true;
  }

  public static bool GetWeaponSystemAttribute(
    ItemData frameData,
    ItemData weaponData,
    SystemAttributeType systemAttribute,
    FriendCampUnitType characterType,
    out float num)
  {
    num = 0.0f;
    if (systemAttribute == SystemAttributeType.ChargeWeaponElementFlagDmg)
    {
      List<SystemAttributeType> systemAttrs = IPool<SystemAttributeType>.Get();
      systemAttrs.Add(systemAttribute);
      Dictionary<int, float> weaponSystemAttrs = LuaCSharpBridgeUtil.GetWeaponSystemAttrs(frameData, weaponData, systemAttrs, characterType, true);
      // ISSUE: explicit non-virtual call
      if (weaponSystemAttrs == null || !(weaponSystemAttrs.TryGetValue((int) systemAttribute, out num)))
        return false;
      IDictionaryPool<int, float>.Release(weaponSystemAttrs);
      return true;
    }
    AttributeType attributeType = ExcelUtility.SystemAttr2AttrType((int) systemAttribute, out bool _);
    if (attributeType <= AttributeType.Null || attributeType >= AttributeType.MaxCount)
      return false;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find WeaponSht By ItemID={weaponData.ItemID}");
      return false;
    }
    float num1;
    float weaponBase;
    float num2;
    float modAdd;
    float modMult;
    float unitFinalOutAttr1 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, attributeType, out num1, out weaponBase, out num2, out modAdd, out modMult, characterType);
    if (ElementFlagUtility.AttributeTypeToElement(attributeType) == ElementFlag.Null)
      return LuaCSharpBridgeUtil.CalculateSingleSystemAttr(systemAttribute, attributeType, shtByItemLinkId, (List<(AttributeType, float)>) null, 1f, unitFinalOutAttr1, weaponBase, modMult, modAdd, out num);
    float unitFinalOutAttr2 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.WeaponElementFlagDmgFix, out num2, out num1, out float _, out float _, out float _, characterType);
    List<(AttributeType, float)> weaponElementAttr = AttributeCalculateUtility.GetWeaponElementAttr(weaponData);
    return LuaCSharpBridgeUtil.CalculateSingleSystemAttr(systemAttribute, attributeType, shtByItemLinkId, weaponElementAttr, unitFinalOutAttr2, unitFinalOutAttr1, weaponBase, modMult, modAdd, out num);
  }

  private static bool EqualWithFinalOut(
    float finalOut,
    float wpFlagFix,
    float modVal,
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType)
  {
    float oriElementNum;
    float oriAllElementNum;
    ExcelUtility.GetSystemWeaponElementAttr(weaponSht, (int) systemAttribute, out float _, out float _, out oriElementNum, out oriAllElementNum);
    float num = wpFlagFix * (oriElementNum + oriAllElementNum * modVal);
    return (double) Mathf.Abs(finalOut - num) < 0.10000000149011612;
  }

  private static float CalculateCompositeElementAttr(
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType,
    bool isEqual,
    float fixedNum,
    List<(AttributeType, float)> elementMod)
  {
    return !isEqual ? LuaCSharpBridgeUtil.ElementCalculate1(weaponSht, systemAttribute, attrType, fixedNum, elementMod) : LuaCSharpBridgeUtil.ElementCalculate2(weaponSht, systemAttribute, attrType, elementMod);
  }

  private static float CalculateNotCompositeElementAttr(
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType,
    bool isEqual,
    float fixedNum,
    List<(AttributeType, float)> elementMods)
  {
    return !isEqual ? 0.0f : LuaCSharpBridgeUtil.ElementCalculate1(weaponSht, systemAttribute, attrType, fixedNum, elementMods);
  }

  private static float ElementCalculate1(
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType,
    float fixedNum,
    List<(AttributeType, float)> elementMods)
  {
    (float, float) attributeElementAttr = LuaCSharpBridgeUtil.GetSystemAttributeElementAttr(weaponSht, systemAttribute, attrType);
    ElementFlag element1 = ElementFlagUtility.AttributeTypeToElement(attrType);
    int el1;
    int el2;
    ElementFlagUtility.GetCompositeElementSource(element1, out el1, out el2);
    float num = 0.0f;
    if (!LinqExtensions.IsNullOrEmpty<(AttributeType, float)>((IList<(AttributeType, float)>) elementMods))
    {
      for (int index = 0; index < elementMods.Count; ++index)
      {
        ElementFlag element2 = ElementFlagUtility.AttributeTypeToElement(elementMods[index].Item1);
        if (element2 != ElementFlag.Null && (element2 == element1 || element2 == (ElementFlag) el1 || element2 == (ElementFlag) el2))
          num += elementMods[0].Item2;
      }
    }
    return (float) ((double) attributeElementAttr.Item1 * (double) fixedNum + (double) attributeElementAttr.Item2 * (double) fixedNum * (double) num);
  }

  private static float ElementCalculate2(
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType,
    List<(AttributeType, float)> elementMods)
  {
    float fixedAllElementNum = 0.0f;
    float elementFixedNum = 0.0f;
    ExcelUtility.GetSystemWeaponElementAttr(weaponSht, (int) systemAttribute, out elementFixedNum, out fixedAllElementNum, out float _, out float _);
    int index = elementMods != null ? elementMods.FindIndex((Predicate<(AttributeType, float)>) (x => x.Item1 == attrType)) : -1;
    float num = index > 0 ? elementMods[index].Item2 : 0.0f;
    return elementFixedNum + fixedAllElementNum * num;
  }

  private static (float, float) GetSystemAttributeElementAttr(
    WeaponSht weaponSht,
    SystemAttributeType systemAttribute,
    AttributeType attrType)
  {
    float fixedAllElementNum = 0.0f;
    float elementFixedNum1 = 0.0f;
    float elementFixedNum2 = 0.0f;
    float elementFixedNum3 = 0.0f;
    float num1;
    float num2;
    ExcelUtility.GetSystemWeaponElementAttr(weaponSht, (int) systemAttribute, out elementFixedNum1, out fixedAllElementNum, out num1, out num2);
    int element = (int) ElementFlagUtility.AttributeTypeToElement(attrType);
    bool isRSystemAttr = ExcelUtility.IsRSystemAttr(systemAttribute);
    int num3 = 0;
    ref int local1 = ref num3;
    int num4 = 0;
    ref int local2 = ref num4;
    if (ElementFlagUtility.GetCompositeElementSource((ElementFlag) element, out local1, out local2))
    {
      int attributeType1 = (int) ElementFlagUtility.ElementToAttributeType((ElementFlag) num3);
      AttributeType attributeType2 = ElementFlagUtility.ElementToAttributeType((ElementFlag) num4);
      int num5 = isRSystemAttr ? 1 : 0;
      SystemAttributeType systemAttrType1 = ExcelUtility.AttrType2SystemAttr(attributeType1, num5 != 0);
      SystemAttributeType systemAttrType2 = ExcelUtility.AttrType2SystemAttr((int) attributeType2, isRSystemAttr);
      ExcelUtility.GetSystemWeaponElementAttr(weaponSht, (int) systemAttrType1, out elementFixedNum2, out fixedAllElementNum, out num2, out num1);
      ExcelUtility.GetSystemWeaponElementAttr(weaponSht, (int) systemAttrType2, out elementFixedNum3, out fixedAllElementNum, out num1, out num2);
    }
    return (elementFixedNum1 + elementFixedNum3 + elementFixedNum2, fixedAllElementNum);
  }

  public static float GetUnitFinalOutAttr(
    ItemData frameData,
    ItemData weaponData,
    AttributeType attrType,
    FriendCampUnitType characterType)
  {
    return TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, attrType, out float _, out float _, out float _, out float _, out float _, characterType);
  }

  public static Dictionary<int, UnitFinalOutAttrResult> GetUnitFinalOutAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<AttributeType> attrs,
    FriendCampUnitType characterType)
  {
    return TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttrs(frameData, weaponData, attrs, characterType);
  }

  public static List<UnitFinalOutAttrResult> GetListUnitFinalOutAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<AttributeType> attrs,
    FriendCampUnitType characterType)
  {
    Dictionary<int, UnitFinalOutAttrResult> unitFinalOutAttrs = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttrs(frameData, weaponData, attrs, characterType);
    if (unitFinalOutAttrs == null || unitFinalOutAttrs.Count <= 0)
      return (List<UnitFinalOutAttrResult>) null;
    if (LuaCSharpBridgeUtil.cacheAttrList == null)
      LuaCSharpBridgeUtil.cacheAttrList = new List<UnitFinalOutAttrResult>();
    LuaCSharpBridgeUtil.cacheAttrList.Clear();
    foreach (KeyValuePair<int, UnitFinalOutAttrResult> keyValuePair in unitFinalOutAttrs)
    {
      float changeVal;
      if (LuaCSharpBridgeUtil.OverrideSpecialAttr(frameData, weaponData, characterType, keyValuePair.Key, out changeVal))
        LuaCSharpBridgeUtil.cacheAttrList.Add(new UnitFinalOutAttrResult()
        {
          attributeKey = keyValuePair.Key,
          finalNum = changeVal,
          charaBase = keyValuePair.Value.charaBase,
          weaponBase = keyValuePair.Value.weaponBase,
          frameBase = keyValuePair.Value.frameBase,
          modAdd = keyValuePair.Value.modAdd,
          modMult = keyValuePair.Value.modMult
        });
      else
        LuaCSharpBridgeUtil.cacheAttrList.Add(keyValuePair.Value);
    }
    unitFinalOutAttrs.Clear();
    return LuaCSharpBridgeUtil.cacheAttrList;
  }

  public static List<UnitFinalOutAttrResult> GetPetListUnitFinalOutAttrs(
    PetItemData petData,
    List<AttributeType> attrs)
  {
    return LuaCSharpBridgeUtil.GetListUnitFinalOutAttrs((ItemData) petData, (ItemData) null, attrs, FriendCampUnitType.Pet);
  }

  private static bool OverrideSpecialAttr(
    ItemData frameData,
    ItemData weaponData,
    FriendCampUnitType characterType,
    int attrType,
    out float changeVal)
  {
    changeVal = 0.0f;
    if (weaponData == null)
      return false;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
      return false;
    switch (attrType)
    {
      case 102:
        float num1;
        float num2;
        float frameBase1;
        float num3;
        float num4;
        float unitFinalOutAttr1 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.ElementWeaponDmgShow, out num1, out num2, out frameBase1, out num3, out num4, characterType);
        float unitFinalOutAttr2 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.SwordWaveDmgFix, out num4, out num3, out frameBase1, out num2, out num1, characterType);
        changeVal = (float) FormulaCalculate.GetSwordWaveDmgFixShow(unitFinalOutAttr2, unitFinalOutAttr1);
        return true;
      case 164:
        float num5;
        float num6;
        float frameBase2;
        float num7;
        float num8;
        float unitFinalOutAttr3 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.ElementWeaponDmgShow, out num5, out num6, out frameBase2, out num7, out num8, characterType);
        float unitFinalOutAttr4 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.HADmgFix, out num8, out num7, out frameBase2, out num6, out num5, characterType);
        changeVal = (float) FormulaCalculate.GetHADmgFixShow(unitFinalOutAttr4, unitFinalOutAttr3);
        return true;
      case 165:
        float num9;
        float num10;
        float frameBase3;
        float num11;
        float num12;
        float unitFinalOutAttr5 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.ElementWeaponDmgShow, out num9, out num10, out frameBase3, out num11, out num12, characterType);
        float unitFinalOutAttr6 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.SlamDmgFix, out num12, out num11, out frameBase3, out num10, out num9, characterType);
        changeVal = (float) FormulaCalculate.GetSlamDmgFixShow(unitFinalOutAttr6, unitFinalOutAttr5);
        return true;
      case 166:
        float num13;
        float num14;
        float frameBase4;
        float num15;
        float num16;
        float unitFinalOutAttr7 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.ElementWeaponDmgShow, out num13, out num14, out frameBase4, out num15, out num16, characterType);
        float unitFinalOutAttr8 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.HeavySlamDmgFix, out num16, out num15, out frameBase4, out num14, out num13, characterType);
        changeVal = (float) FormulaCalculate.GetHeavySlamDmgFixShow(unitFinalOutAttr8, unitFinalOutAttr7);
        return true;
      case 208 /*0xD0*/:
        float num17;
        float num18;
        float frameBase5;
        float num19;
        float num20;
        float unitFinalOutAttr9 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.VertRecoilFix, out num17, out num18, out frameBase5, out num19, out num20, characterType);
        float unitFinalOutAttr10 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.HoriRecoilFix, out num20, out num19, out frameBase5, out num18, out num17, characterType);
        changeVal = LuaCSharpBridgeUtil.LuaGetRecoil(shtByItemLinkId.VertRecoil, unitFinalOutAttr9, shtByItemLinkId.HoriRecoil, unitFinalOutAttr10);
        return true;
      case 290:
        float unitFinalOutAttr11 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.CrosshairRange, out float _, out float _, out float _, out float _, out float _, characterType);
        changeVal = LuaCSharpBridgeUtil.LuaGetCrosshairRangeShow(unitFinalOutAttr11, shtByItemLinkId.RealCrossHair);
        return true;
      case 421:
        changeVal = (float) shtByItemLinkId.FireMode;
        return true;
      default:
        return false;
    }
  }

  public static float GetCharacterFinalOut(
    ItemData weaponData,
    ItemData frameData,
    AttributeType attrType,
    FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter)
  {
    if (weaponData == null || frameData == null)
      return 0.0f;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
      return 0.0f;
    float num1;
    float num2;
    float frameBase1;
    float num3;
    float num4;
    switch (attrType)
    {
      case AttributeType.Recoil:
        float num5;
        float num6;
        float frameBase2;
        float num7;
        float num8;
        float unitFinalOutAttr1 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.VertRecoilFix, out num5, out num6, out frameBase2, out num7, out num8, characterType);
        float unitFinalOutAttr2 = TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.HoriRecoilFix, out num8, out num7, out frameBase2, out num6, out num5, characterType);
        return LuaCSharpBridgeUtil.LuaGetRecoil(shtByItemLinkId.VertRecoil, unitFinalOutAttr1, shtByItemLinkId.HoriRecoil, unitFinalOutAttr2);
      case AttributeType.CrosshairRangeShow:
        return LuaCSharpBridgeUtil.LuaGetCrosshairRangeShow(TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.CrosshairRange, out num1, out num2, out frameBase1, out num3, out num4, characterType), shtByItemLinkId.RealCrossHair);
      case AttributeType.FireMode:
        return (float) shtByItemLinkId.FireMode;
      default:
        return TPS.RunTime.Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(frameData, weaponData, attrType, out num4, out num3, out frameBase1, out num2, out num1, characterType);
    }
  }

  public static string LuaGetCharaTotalDamage()
  {
    return GameRecordManager.GetStringRecord("结算展示", "角色造成伤害", "0");
  }

  public static string LuaGetServantTotalDamage()
  {
    return GameRecordManager.GetStringRecord("结算展示", "随从造成伤害", "0");
  }

  public static string LuaGetTotalHarm()
  {
    return GameRecordManager.GetStringRecord("结算展示", "角色受到伤害", "0");
  }

  public static int LuaGetNormalKillCount()
  {
    return GameRecordManager.GetIntRecord("杀敌统计", "int_武器击杀数量", 0);
  }

  public static int LuaGetSkillKillCount()
  {
    return GameRecordManager.GetIntRecord("杀敌统计", "int_技能击杀数量", 0);
  }

  public static int LuaGetServantKillCount()
  {
    return 0 + GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败精英小怪数量", 0) + GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败BOSS数量", 0) + GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败非精英小怪数量", 0);
  }

  public static void CleanRecordByName(string recordName)
  {
    if (recordName == null)
      return;
    GameRecordManager.CleanRecord(recordName);
  }

  public static WeaponSht GetWeaponShtByItemID(int itemID)
  {
    ItemSht itemSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID);
    if (itemSht == null)
    {
      LogManager.LogError($"@策划 weaponID = {itemID}获取itemSht失败!");
      return (WeaponSht) null;
    }
    WeaponSht weaponShtByItemId = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(itemSht.LinkID);
    if (weaponShtByItemId != null)
      return weaponShtByItemId;
    LogManager.LogError($"@策划 weaponID = {itemSht.LinkID}获取weaponSht失败!");
    return (WeaponSht) null;
  }

  public static float GetCharacterBattleAttr(AttributeType attrType, AttributeStateType stateType)
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (character != null)
      return character.GetAttrValue(attrType, stateType, false);
    LogManager.LogError("Character Is Null");
    return 0.0f;
  }

  public static float GetCharacterBattleAttr(
    int characterID,
    AttributeType attrType,
    AttributeStateType stateType)
  {
    if (characterID <= 0)
      return 0.0f;
    CharacterUnit unitByExcelId = TPS.RunTime.Singleton<CharacterManager>.instance.GetUnitByExcelID(characterID, true);
    if (unitByExcelId != null)
      return unitByExcelId.GetAttrValue(attrType, stateType, false);
    LogManager.LogError("Character Is Null");
    return 0.0f;
  }

  public static float GetMechaBattleAttr(AttributeType attrType, AttributeStateType stateType)
  {
    CharacterUnit mechaUnit = TPS.RunTime.Singleton<CharacterManager>.instance.GetMechaUnit();
    return mechaUnit != null ? mechaUnit.GetAttrValue(attrType, stateType, false) : 0.0f;
  }

  private static Dictionary<int, CharaModData> ModDict2CharaModData(
    Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    Dictionary<int, CharaModData> dictionary1 = new Dictionary<int, CharaModData>();
    foreach (KeyValuePair<int, Dictionary<System.Type, float>> keyValuePair in modValDic)
    {
      Dictionary<System.Type, float> dictionary2 = keyValuePair.Value;
      if (dictionary2 != null && dictionary2.Count > 0)
      {
        CharaModData charaModData = new CharaModData();
        charaModData.attriType = keyValuePair.Key;
        float num1;
        dictionary2.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out num1);
        float num2;
        dictionary2.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num2);
        charaModData.modAdd = num1;
        charaModData.modMult = num2;
        dictionary1[charaModData.attriType] = charaModData;
      }
    }
    return dictionary1;
  }

  public static Dictionary<int, (float, string)> GetModAllAttrDes(int modID, int modLv)
  {
    Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(modID, modLv);
    if (modTypeValue == null || modTypeValue.Count <= 0)
      return (Dictionary<int, (float, string)>) null;
    Dictionary<int, (float, string)> modAllAttrDes = new Dictionary<int, (float, string)>();
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modTypeValue)
      modAllAttrDes[keyValuePair.Key] = (keyValuePair.Value.Item2, keyValuePair.Value.Item3);
    IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
    return modAllAttrDes;
  }

  public static ItemData LuaGetMechaData()
  {
    ItemData itemData = (ItemData) null;
    TPS.RunTime.Singleton<LevelManager>.instance.levelMechaData?.GetMechaData(out itemData);
    return itemData;
  }

  public static ItemData[] LuaGetServantData()
  {
    return TPS.RunTime.Singleton<LevelManager>.instance.levelServantData?.GetServantData();
  }

  public static bool LuaGetHasServantData()
  {
    ItemData[] servantData = TPS.RunTime.Singleton<LevelManager>.instance.levelServantData?.GetServantData();
    return servantData != null && servantData.Length != 0;
  }

  public static bool TeamPosDelayRespawn(float delayTime, bool canInput = true)
  {
    return TPS.RunTime.Singleton<TeamManager>.instance.TryDelayRespawn(delayTime, canInput);
  }

  public static void ChangeCharacter(int seqID, int seqID2, int mechaCha, int petSeqID)
  {
    int characterId1 = TPS.RunTime.Singleton<TeamManager>.instance.GetCharacterID(0);
    int characterId2 = TPS.RunTime.Singleton<TeamManager>.instance.GetCharacterID(1);
    ItemData dataByCharacterId1 = TPS.RunTime.Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterId1);
    ItemData dataByCharacterId2 = TPS.RunTime.Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterId2);
    if (TPS.RunTime.Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager levelInterface)
    {
      bool flag1 = levelInterface.ExistFlag(CharaSystemAttrChangeType.SkillChange, seqID) || dataByCharacterId1 == null || dataByCharacterId1.SeqID != seqID;
      int num = levelInterface.ExistFlag(CharaSystemAttrChangeType.SkillChange, seqID2) || dataByCharacterId2 == null ? 1 : (dataByCharacterId2.SeqID != seqID2 ? 1 : 0);
      if (flag1)
        levelInterface.DisposeFrameSkillDataBySeqID(seqID);
      if (num != 0)
        levelInterface.DisposeFrameSkillDataBySeqID(seqID2);
      bool flag2 = levelInterface.ExistFlag(CharaSystemAttrChangeType.SkillChange);
      if ((num | (flag1 ? 1 : 0) | (flag2 ? 1 : 0)) != 0)
      {
        levelInterface.DisposeFrameSkillDataBySeqID(seqID2);
        levelInterface.RefreshCharacterItemData();
      }
      TPS.RunTime.Singleton<TeamManager>.instance.ChangeTrainingCharacter(seqID, seqID2, mechaCha, petSeqID);
      levelInterface.ClearTrainFlag();
    }
    else
      LogManager.LogError("非训练场不支持换角或其他角色相关操作");
  }

  public static int GetMainCharacterSeqID()
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return 0;
    ItemData itemDataByCharacter = TPS.RunTime.Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) character);
    return itemDataByCharacter == null ? 0 : itemDataByCharacter.SeqID;
  }

  public static float GetDroneBattleAttr(AttributeType attrType, AttributeStateType stateType)
  {
    return 0.0f;
  }

  public static float GetServantBattleAttr(
    int alliedLevelID,
    AttributeType attrType,
    AttributeStateType stateType)
  {
    ItemData[] servantData = TPS.RunTime.Singleton<LevelManager>.GetInstance().levelServantData?.GetServantData();
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) servantData))
      return 0.0f;
    for (int index = 0; index < servantData.Length; ++index)
    {
      ItemData itemData = servantData[index];
      if (itemData != null)
      {
        ItemSht itemSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.ItemID);
        if (itemSht != null)
        {
          AlliedLevelSht alliedLevelSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<AlliedLevelSht>(itemSht.LinkID);
          if (alliedLevelSht != null && alliedLevelSht.ID == alliedLevelID)
          {
            AlliedUnit unitByExcelId = TPS.RunTime.Singleton<AlliedManager>.instance.GetUnitByExcelID(alliedLevelSht.AlliedID);
            if (unitByExcelId != null)
              return unitByExcelId.GetAttrValue(attrType, stateType, false);
            break;
          }
        }
      }
    }
    return 0.0f;
  }

  public static bool IsExistDrone()
  {
    return ((IReadOnlyCollection<AlliedUnit>) TPS.RunTime.Singleton<AlliedManager>.instance.GetAllUnit()).Count > 0;
  }

  public static bool GetInteractiveHpInfo(
    int levelID,
    out int hp,
    out int maxHp,
    out int shd,
    out int maxShd)
  {
    InteractiveUnit unitByLevelId = TPS.RunTime.Singleton<InteractiveManager>.instance.GetUnitByLevelID(levelID);
    if (unitByLevelId == null)
    {
      hp = 0;
      maxHp = 0;
      shd = 0;
      maxShd = 0;
      return false;
    }
    hp = (int) unitByLevelId.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    maxHp = (int) unitByLevelId.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
    shd = (int) unitByLevelId.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
    maxShd = (int) unitByLevelId.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
    return true;
  }

  public static void EnterWinCalculate() => QuestEvent.EnterWinCalculate();

  public static void EnterLoseCalculate() => QuestEvent.EnterLoseCalculate();

  public static void NormalCalculateLose() => QuestEvent.NormalCalculateLose();

  public static void StartCraft(int typeIndex) => QuestEvent.StartCraft(typeIndex);

  public static void GetCraft(int typeIndex) => QuestEvent.GetCraft(typeIndex);

  public static void FinishCraft(int weaponID) => QuestEvent.FinishCraft(weaponID);

  public static void GetItem(int itemID) => QuestEvent.GetItem(itemID);

  public static void GetContractExp(int exp) => QuestEvent.GetContractExp(exp);

  public static void LuaNamingSuccess() => QuestEvent.NamingSuccess();

  public static void LuaGetAnyItem(int typeIndex, int categoryIndex, int rareLv, int amount)
  {
    QuestEvent.GetAnyItem(typeIndex, categoryIndex, rareLv, amount);
  }

  public static void LuaOpenRewardBox(int boxNum) => QuestEvent.OpenRewardBox(boxNum);

  public static void InstallMod(int modID) => QuestEvent.InstallMod(modID);

  public static void WeaponInstallMod(int typeIndex) => QuestEvent.WeaponInstallMod(typeIndex);

  public static void FrameInstallMod() => QuestEvent.FrameInstallMod();

  public static void SellAnyItem() => QuestEvent.SellAnyItem();

  public static void UpgradeWeapon() => QuestEvent.UpgradeWeapon();

  public static void UpgradeMod() => QuestEvent.UpgradeMod();

  public static void UpgradeFrame() => QuestEvent.UpgradeFrame();

  public static void MasteryRankUp() => QuestEvent.MasteryRankUp();

  public static void CurrentMR(int level) => QuestEvent.CurrentMR(level);

  public static void CurrentRR(int level) => QuestEvent.CurrentRR(level);

  public static void DailySign() => QuestEvent.DailySign();

  public static void UIPanelActive(string name, bool active)
  {
    QuestEvent.UIPanelActive(name, active);
  }

  public static void UILevelPanelActive(bool active) => QuestEvent.UILevelPanelActive(active);

  public static void RoleEquipPanelActive(bool active) => QuestEvent.RoleEquipPanelActive(active);

  public static void CraftDoubleCheckPanelActive(bool active)
  {
    QuestEvent.CraftDoubleCheckPanelActive(active);
  }

  public static void RoleMRLimitPanelActive(bool active)
  {
    QuestEvent.RoleMRLimitPanelActive(active);
  }

  public static void MapStageInfoPanelActive(bool active)
  {
    QuestEvent.MapStageInfoPanelActive(active);
  }

  public static void NavigationBarActive(bool active) => QuestEvent.NavigationBarActive(active);

  public static void LuaEquipItem(int itemID) => QuestEvent.EquipItem(itemID);

  public static void TeamChooseCharacterDetailPanelActive(bool active)
  {
    QuestEvent.TeamChooseCharacterDetailPanelActive(active);
  }

  public static void TeamChooseWindowCharPanelActive(bool active)
  {
    QuestEvent.TeamChooseWindowCharPanelActive(active);
  }

  public static void RoleModPanelActive(bool active) => QuestEvent.RoleModPanelActive(active);

  public static void RoleExchangePanelActive(bool active)
  {
    QuestEvent.RoleExchangePanelActive(active);
  }

  public static void LuaCalculateWindowWinActive(bool active)
  {
    QuestEvent.CalculateWindowWinActive(active);
  }

  public static void ItemFinish_RoleChara(int winNameSht, int charaID)
  {
    QuestEvent.ItemFinish_RoleChara(winNameSht, charaID);
  }

  public static void ItemFinish_CraftBluePrint(int winNameSht, int itemID)
  {
    QuestEvent.ItemFinish_CraftBluePrint(winNameSht, itemID);
  }

  public static void ItemFinish_Frame(int winNameSht, int itemID)
  {
    QuestEvent.ItemFinish_Frame(winNameSht, itemID);
  }

  public static void ItemFinish_TeamChooseChara(int winNameSht, int itemID)
  {
    QuestEvent.ItemFinish_TeamChooseChara(winNameSht, itemID);
  }

  public static void GameEndDataExist()
  {
    QuestEvent.GameEndDataExist();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("StopBeUnitAudio");
  }

  public static void WindowOnStackTop(int windID)
  {
    string winName;
    LuaWindowConfig.GetWindowNameByID(windID, out winName);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("WindowStackChange", windID);
    GlobalEvent.DispatchEvent("WindowOpen", (object) winName);
    QuestEvent.WindowOnStackTop(winName);
  }

  public static void WindowClose(int winID)
  {
    string winName;
    LuaWindowConfig.GetWindowNameByID(winID, out winName);
    QuestEvent.WindowClose(winName);
  }

  public static void WindowRecycle(int winID)
  {
    string winName;
    LuaWindowConfig.GetWindowNameByID(winID, out winName);
    QuestEvent.WindowClose(winName);
  }

  public static void UnloadUnusedAssets() => UnityEngine.Resources.UnloadUnusedAssets();

  public static void LoginFinish() => QuestEvent.LoginFinish();

  public static void BackendSquadFinish() => QuestEvent.BackendSquadFinish();

  public static void OnRefreshLoopViewItem(int itemID, GameObject obj)
  {
  }

  public static void LuaExamAvailable() => QuestEvent.ExamAvailable(new ValuePars());

  public static void LuaInstallModIntoAnItem(int value) => QuestEvent.InstallModIntoAnItem(value);

  public static void LuaFinishNode() => QuestEvent.FinishNode();

  public static void LuaOwnFrameLevel(int level) => QuestEvent.OwnFrameLevel(level);

  public static void LuaOwnWeaponLevel(int level) => QuestEvent.OwnWeaponLevel(level);

  public static void LuaReachModLevel(int level, int id) => QuestEvent.ReachModLevel(level, id);

  public static void LuaOwnDifferentMod() => QuestEvent.OwnDifferentMod();

  public static void LuaDestructibleMod(int num) => QuestEvent.DestructibleMod(num);

  public static void LuaOwnDifferentMaterial() => QuestEvent.OwnDifferentMaterial();

  public static void LuaCurrentCityLevelFinish(int cityID)
  {
    QuestEvent.CurrentCityLevelFinish(cityID);
  }

  public static void LuaItemLevelCheck(int itemID, int levelLv)
  {
    QuestEvent.ItemLevelCheck(itemID, levelLv);
  }

  public static void LuaFakeSlotNumber(int val) => QuestEvent.FakeSlotNumber(val);

  public static void LuaStayOnCity(int cityID) => QuestEvent.StayOnCity(cityID);

  public static void GuildLevel(int level)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.GuildLevel = level;
    QuestEvent.GuildLevel(level);
  }

  public static void CreatMapEntity(CitySht citySht, Action<GameObject> sucessCbFun = null)
  {
    if (citySht == null)
      LogManager.LogError("地图创建失败,传入CitySht为空!!!!!!!!!!!!!!!");
    else
      UILevelManager.CreateMapEntity(citySht, sucessCbFun);
  }

  public static void CreatMapDroneEntity(int nodeID, Action<GameObject> sucessCbFun = null)
  {
    UILevelManager.CreateMapDroneEntity(nodeID, sucessCbFun);
  }

  public static void DestroyMapEntity() => UILevelManager.DestroyMapEntity();

  public static Camera GetMapCamera()
  {
    return !((UnityEngine.Object) Exploder.Singleton<UIMapManager>.Instance.MapCamera == (UnityEngine.Object) null) ? Exploder.Singleton<UIMapManager>.Instance.MapCamera : (Camera) null;
  }

  public static List<MapCityItem> GetMapCityItems()
  {
    return Exploder.Singleton<UIMapManager>.Instance.MapCityItems;
  }

  public static void SetMapLoadFinishAction(Action action)
  {
    Exploder.Singleton<UIMapManager>.Instance.MapLoadFinishCB = action;
  }

  public static Dictionary<int, List<int>> GetTrackList()
  {
    return TPS.RunTime.Singleton<TrackManager>.instance?.QuestData?.trackDataList;
  }

  public static BeUnit GetTrackUnit()
  {
    Dictionary<int, List<int>> trackDataList = TPS.RunTime.Singleton<TrackManager>.instance?.QuestData?.trackDataList;
    if (trackDataList == null || trackDataList.Count == 0)
      return (BeUnit) null;
    foreach (KeyValuePair<int, List<int>> keyValuePair in trackDataList)
    {
      InteractiveUnit unitByLevelId = TPS.RunTime.Singleton<InteractiveManager>.instance.GetUnitByLevelID(keyValuePair.Key);
      if (unitByLevelId != null && !unitByLevelId.Invalid() && unitByLevelId.beObject.Available)
        return (BeUnit) unitByLevelId;
    }
    return (BeUnit) null;
  }

  public static void TrackMapInteractiveUnit(InteractiveUnit unit)
  {
    TPS.RunTime.Singleton<TrackManager>.instance.StartManualNavigation((BeUnit) unit);
  }

  public static void SetTrackNavgation(int InteractiveLevelID)
  {
    TPS.RunTime.Singleton<TrackManager>.instance.StartManualNavigation(InteractiveLevelID);
  }

  public static void LuaOpenGlobalQuest(
    int questID,
    int poolID,
    Dictionary<int, Protos.StepData> reconnectSteps)
  {
    TPS.RunTime.Singleton<QuestManager>.instance.OpenGlobalQuest(questID, poolID, reconnectSteps);
  }

  public static void LuaFinishGlobalQuest(int questID)
  {
    TPS.RunTime.Singleton<QuestManager>.instance.FinishGlobalQuest(questID);
  }

  public static void LuaRemoveGlobalQuest(int questID)
  {
    TPS.RunTime.Singleton<QuestManager>.instance.RemoveGlobalQuest(questID);
  }

  public static void CacheSetQuestStep(RepeatedField<Protos.StepData> stepDataList)
  {
    QuestReport.AddStepState(stepDataList);
  }

  public static void LuaClearQuest() => TPS.RunTime.Singleton<QuestManager>.instance.ClearAllQuest();

  public static void LuaConnectNode(int node) => QuestEvent.ConnectNode(node);

  public static void LuaUnlockCity(int city) => QuestEvent.UnlockCity(city);

  public static bool LuaGetOpenedStep(int questID, out List<TPS.RunTime.Quest.StepData> stepList)
  {
    return TPS.RunTime.Singleton<QuestManager>.instance.GetOpenedStep(questID, out stepList);
  }

  public static List<TPS.RunTime.Quest.StepData> LuaGetLevelStepList()
  {
    return TPS.RunTime.Singleton<QuestManager>.instance.GetLevelStep();
  }

  public static List<TPS.RunTime.Quest.StepData> LuaGetExtraStepList()
  {
    return TPS.RunTime.Singleton<QuestManager>.instance.GetExtraStep();
  }

  public static bool LuaGetStepDataShow(TPS.RunTime.Quest.StepData stepData)
  {
    return stepData != null && stepData.GetShow();
  }

  public static bool LuaTryGetInteractionInfo(
    InteractiveUnit interactiveUnit,
    out GameEventInteractionInfoUI.SpecialStatusInfo info)
  {
    info = (GameEventInteractionInfoUI.SpecialStatusInfo) null;
    if (interactiveUnit == null || !(TPS.RunTime.Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) interactiveUnit, "GameEventInteractionInfoUI") is GameEventInteractionInfoUI specifyGameEvents))
      return false;
    info = specifyGameEvents.info;
    return true;
  }

  public static List<int> LuaGetGoingStepExcels(int questID)
  {
    LuaCSharpBridgeUtil.cacheList.Clear();
    List<TPS.RunTime.Quest.StepData> stepList;
    if (TPS.RunTime.Singleton<QuestManager>.instance.GetOngoingStep(questID, out stepList) && !LinqExtensions.IsNullOrEmpty<TPS.RunTime.Quest.StepData>((IList<TPS.RunTime.Quest.StepData>) stepList))
    {
      for (int index = 0; index < stepList.Count; ++index)
        LuaCSharpBridgeUtil.cacheList.Add(stepList[index].ExcelID);
    }
    return LuaCSharpBridgeUtil.cacheList;
  }

  public static StageType GetInGameQuestStageType(int questID)
  {
    return TPS.RunTime.Singleton<QuestManager>.instance.GetInGameQuestStageType(questID);
  }

  public static string LuaGetPathByExcelID(int excelID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(excelID, ref path);
    return path;
  }

  private static void SendBattleQuestRewardReq(QuestRewardRequest rewardRequest)
  {
    if (rewardRequest == null)
      return;
    FightDataManager.SendBattleQuestRewardReq(rewardRequest, true);
  }

  public static void SendGameQuestRewardInfo(
    int questPoolID,
    int questID,
    Dictionary<string, int> statData)
  {
    QuestRewardRequest rewardRequest = new QuestRewardRequest();
    QuestRewardData questRewardData1 = new QuestRewardData();
    questRewardData1.QuestID = questPoolID;
    questRewardData1.LineID.Add(questID);
    QuestRewardData questRewardData2 = questRewardData1;
    rewardRequest.QuestData.Add(questRewardData2);
    foreach (KeyValuePair<string, int> keyValuePair in statData)
    {
      StatActionData statActionData = new StatActionData()
      {
        Value = keyValuePair.Value,
        StatType = keyValuePair.Key
      };
      rewardRequest.StatData.Add(statActionData);
    }
    LuaCSharpBridgeUtil.SendBattleQuestRewardReq(rewardRequest);
  }

  public static void ReplayAnimation(Animation animation)
  {
    if ((UnityEngine.Object) animation == (UnityEngine.Object) null)
      return;
    animation.Rewind();
    animation.Play();
  }

  public static List<int> ParseItemPool(ItemPoolSht itemPoolSht)
  {
    if (itemPoolSht == null)
      return (List<int>) null;
    if (LuaCSharpBridgeUtil._parseItems == null)
      LuaCSharpBridgeUtil._parseItems = new List<int>();
    else
      LuaCSharpBridgeUtil._parseItems.Clear();
    GetSubItemPool(itemPoolSht);
    return LuaCSharpBridgeUtil._parseItems;

    static void GetSubItemPool(ItemPoolSht poolSht)
    {
      if (poolSht == null)
        return;
      for (int index = 0; index < poolSht.SubItem.Length; ++index)
      {
        int key = poolSht.SubItem[index];
        if (poolSht.PoolType == PoolType.ItemSht)
        {
          if (!LuaCSharpBridgeUtil._parseItems.Contains(key))
            LuaCSharpBridgeUtil._parseItems.Add(key);
        }
        else if (poolSht.PoolType == PoolType.ItemPoolSht)
          GetSubItemPool(TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(key));
      }
    }
  }

  public static void LuaInitRewardChest(
    GameObject rewardInterface,
    PlayableDirector director,
    Action<PlayableDirector> endCb = null)
  {
    UIRewardManager.InitRewardChest(rewardInterface, director, endCb);
  }

  public static void LuaEnterRewardChest(int voidRelicID, bool isEnd)
  {
    UIRewardManager.EnterRewardChest(voidRelicID, isEnd);
  }

  public static void LuaOpenRewardChest() => UIRewardManager.OpenChest();

  public static void LuaSkipOpeningRewardChest() => UIRewardManager.SkipOpeningChest();

  public static void LuaSwitchRewardChest(int voidRelicID)
  {
    UIRewardManager.SwitchRewardChest(voidRelicID);
  }

  public static void LuaExitRewardChest(UIDisplayRTComponent displayRTComponent)
  {
    UIRewardManager.ExitRewardChest(displayRTComponent);
  }

  public static void LuaHideRewardChest() => UIRewardManager.HideCurrentChest();

  public static void LuaShowRewardChest() => UIRewardManager.ShowCurrentChest();

  public static void LuaSkipCameramove(int state)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("CameraMoveSkipEvent", state);
  }

  public static float LuaGetPlayableTime(Playable playable)
  {
    return PlayableExtensions.IsNull<Playable>(playable) ? 0.0f : (float) PlayableExtensions.GetTime<Playable>(playable);
  }

  public static void LuaSetPlayableSpeed(Playable playable, double value)
  {
    if (PlayableExtensions.IsNull<Playable>(playable))
      return;
    PlayableExtensions.SetSpeed<Playable>(playable, value);
  }

  public static void LuaSetQTE(Playable playable)
  {
    LuaCSharpBridgeUtil.LuaSetPlayableSpeed(playable, 1.0);
  }

  public static void TimelineMaskFadeInFinished()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (TimelineMaskFadeInFinished));
  }

  public static void TimelineMaskFadeOutFinished()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (TimelineMaskFadeOutFinished));
  }

  public static void CloseTimelineMask() => Opsive.Shared.Events.EventHandler.ExecuteEvent("TimelineMaskCloseEvent");

  public static bool BuffTagContains(BuffTag[] buffTag, BuffTag checkTag)
  {
    return buffTag != null && buffTag.Length != 0 && ((IEnumerable<BuffTag>) buffTag).Contains<BuffTag>(checkTag);
  }

  public static bool IsLocalPlayer(BeUnit beUnit) => beUnit.IsLocalPlayer();

  public static bool IsNetworkedPlayer(BeUnit beUnit) => beUnit.IsNetworkedPlayer();

  public static BattleUtilInitialData GetBattleUtilInitialData(BeUnit beUnit)
  {
    Dictionary<int, BuffUnit> buffs1 = TPS.RunTime.Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) beUnit);
    if (buffs1 == null || buffs1.Count == 0)
      return (BattleUtilInitialData) null;
    List<BuffDataUtil> buffs2 = new List<BuffDataUtil>();
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs1)
    {
      int num;
      BuffUnit buffUtil;
      keyValuePair.Deconstruct(out num, out buffUtil);
      BuffDataUtil buffDataUtil = LuaCSharpBridgeUtil.ResetBuffData(BuffFlagEnum.AddFlag, buffUtil);
      buffs2.Add(buffDataUtil);
    }
    return LuaCSharpBridgeUtil.ResetBattleUtilData(beUnit, buffs2);
  }

  public static void WaitingComeRoom(SceneRoomType type, string awaitRoomID)
  {
    TPS.RunTime.Singleton<RoomManagerDemo>.instance.WaitingComeRoom(type, awaitRoomID);
  }

  public static bool IsInRoom() => RoomManagerDemo.IsInRoom;

  public static string GetRoomID()
  {
    return !RoomManagerDemo.IsInRoom ? (string) null : RoomManagerDemo.roomId;
  }

  public static void ExitRoom(int uid) => TPS.RunTime.Singleton<RoomManagerDemo>.instance.ExitRoom(uid);

  public static bool CheckIsInMultiplayerBattle() => RoomManagerDemo.IsInMultiplayerGameOrWaiting();

  public static bool IsInTown() => TPS.RunTime.Singleton<RoomManagerDemo>.instance.IsInTown;

  public static void ReadyToExitLevelBattle() => FightDataManager.ReadyToExitLevelBattle();

  public static int LoadProgressMaxCount()
  {
    return TPS.RunTime.Singleton<RoomManagerDemo>.instance.LoadProgressMaxCount();
  }

  public static int GetPlayerIconID(int uid)
  {
    BeUnit unit = TPS.RunTime.Singleton<RoomManagerDemo>.instance.GetUnit(RoomManagerDemo.GetPrimaryCharacterNetId(uid));
    if (unit != null && unit is CharacterUnit characterUnit && characterUnit.frameItemID != 0)
    {
      ItemSht itemSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<ItemSht>(characterUnit.frameItemID);
      if (itemSht != null)
        return itemSht.Icon;
    }
    return 0;
  }

  public static void RequestOnlineRevive(bool isRevive)
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      CS_Resurrection msg;
      if (!isRevive)
        msg = new CS_Resurrection() { GiveUp = true };
      else
        msg = new CS_Resurrection();
      RoomManagerDemo.SendActionSubMsg<CS_Resurrection>(msg);
    }
    else if (isRevive)
      TPS.RunTime.Singleton<TeamManager>.instance.TeamUnit.Resurrect();
    else
      QuestEvent.Defeat(new ValuePars());
    if (!isRevive)
      return;
    TPS.RunTime.Singleton<SkillUIManager>.GetInstance().SetOnlineDeadUIActive(true);
  }

  public static bool PlayerIsDead(CharacterUnit unit)
  {
    return RoomManagerDemo.IsInMultiplayerGameOrWaiting() && unit != null && unit.IsDead;
  }

  public static bool PlayerIsStopAbility(CharacterUnit unit)
  {
    return RoomManagerDemo.IsInMultiplayerGameOrWaiting() && unit != null && (unit.IsDead || TPS.RunTime.Singleton<RoomManagerDemo>.instance.IsStopSkill && unit == TPS.RunTime.Singleton<CharacterManager>.instance.Character);
  }

  public static S_SettleStatus GetSettleStatus()
  {
    return RoomManagerDemo.IsInMultiplayerGameOrWaiting() ? TPS.RunTime.Singleton<RoomManagerDemo>.instance.StateMachine.SettleStatus : (S_SettleStatus) null;
  }

  public static bool IsCreateInteractive()
  {
    return !TPS.RunTime.Singleton<RoomManagerDemo>.instance.IsInTown || (double) TPS.RunTime.Singleton<RoomManagerDemo>.instance.TownInteractCount() < 30.0;
  }

  public static void SetCharaCampMapField(Dictionary<int, int> charaCampMapField)
  {
    TPS.RunTime.Singleton<RoomManagerDemo>.instance.SetCharaCampMapField(charaCampMapField);
  }

  public static void SetEvacuationSettlement()
  {
    TPS.RunTime.Singleton<RoomManagerDemo>.instance.SetEvacuationSettlement();
    LuaCSharpBridgeUtil.SetFightCalculateOperateType(CalculateOperateType.ToBeContinue);
    LuaCSharpBridgeUtil.ReadyToExitLevelBattle();
  }

  public static void SendEnterGuildScene(int state)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.SendEnterGuildScene(state);
  }

  public static void SetGuildRepairInfos(GuildRepairInfo[] guildRepairInfos)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.SetGuildRepairInfos(guildRepairInfos);
  }

  public static void SetInteractionState()
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.SetInteractionState();
  }

  public static void AddGuildRepairInfo(GuildRepairInfo guildRepairInfo)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.AddGuildRepairInfo(guildRepairInfo);
  }

  public static string GetSdkAvatar() => TPS.RunTime.Singleton<GuildSceneManager>.instance.GetSdkAvatar();

  public static void SetIconTexture(RawImage rawImage, string iconAvatar)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.SetIconTexture(rawImage, iconAvatar);
  }

  public static int GetGuildRoomID() => TPS.RunTime.Singleton<GuildSceneManager>.instance.SelGuildRoomID;

  public static void ChangeGuildSelfType(int type)
  {
    TPS.RunTime.Singleton<GuildSceneManager>.instance.ChangeGuildSelfType(type);
  }

  public static bool IsShowDecorateButton()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.IsCameraInConstraint();
  }

  public static void SetPlacementMode(int mode)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.SetPlacementMode(mode);
  }

  public static void DecorationPreview(bool isActive)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.DecorationPreview(isActive);
  }

  public static void ChangeDecorationMode(
    bool isActive,
    bool isPc,
    int furnitureID = 0,
    long deviceUId = 0,
    bool isBlueprint = false)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.ChangeDecorationMode(isActive, isPc, furnitureID, deviceUId, isBlueprint);
  }

  public static void SetTopValue(RectTransform rect, float value)
  {
    rect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, value, rect.rect.height);
  }

  public static bool IsShowMouse() => CursorManager.GetMouseIsShow();

  public static void StartMouseLeft() => TPS.RunTime.Singleton<DecorateManager>.instance.StartMouseLeft();

  public static void StartMouseRight() => TPS.RunTime.Singleton<DecorateManager>.instance.StartMouseRight();

  public static bool IsShowFurBuildBtn() => TPS.RunTime.Singleton<DecorateManager>.instance.IsShowFurBuildBtn();

  public static int ShowPlacementType() => TPS.RunTime.Singleton<DecorateManager>.instance.ShowPlacementType();

  public static void OpenFurBuildWindow()
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.OpenFurBuildWindow();
  }

  public static void SetFirstRotation() => TPS.RunTime.Singleton<DecorateManager>.instance.SetFirstRotation();

  public static bool IsAlreadyDecorated()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.IsAlreadyDecorated();
  }

  public static void ResetDecoratePos() => TPS.RunTime.Singleton<DecorateManager>.instance.ResetDecoratePos();

  public static int GetFurnitureCount(int furnitureID)
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetFurnitureCount(furnitureID);
  }

  public static int GetSelRoomId() => TPS.RunTime.Singleton<DecorateManager>.instance.GetSelRoomId();

  public static FurnitureItem GetGuildFurnitureItem()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetGuildFurnitureItem();
  }

  public static void SetGuildFurnitureItem(FurnitureItem item)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.SetGuildFurnitureItem(item);
  }

  public static void EnterSwitch() => TPS.RunTime.Singleton<DecorateManager>.instance.EnterSwitch();

  public static void ChangeSelectScene(int belongTag)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.ChangeSelectScene(belongTag);
  }

  public static void ChangeSelectFurniture(int decorateSwitchID)
  {
    TPS.RunTime.Singleton<DecorateManager>.instance.ChangeSelectFurniture(decorateSwitchID);
  }

  public static int GetCurrentSwitchID(int belongTag)
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetCurrentSwitchID(belongTag);
  }

  public static int[] GetSwitchIDs() => TPS.RunTime.Singleton<DecorateManager>.instance.GetSwitchIDs();

  public static void ExitSwitch() => TPS.RunTime.Singleton<DecorateManager>.instance.ExitSwitch();

  public static ProductionDevice GetCurrentProduction()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetSelectProduction();
  }

  public static int GetCurrentFactoryLv()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetCurrentFactoryLv();
  }

  public static bool IsPutDeviceMax() => TPS.RunTime.Singleton<DecorateManager>.instance.IsPutDeviceMax();

  public static List<ProductionDevice> GetAssignDeviceList(int deviceID)
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetAssignDeviceList(deviceID);
  }

  public static int[] GetWorkAndMaxCount(int deviceID)
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetWorkAndMaxCount(deviceID);
  }

  public static List<ProductionDevice> GetAllDeviceList()
  {
    return TPS.RunTime.Singleton<DecorateManager>.instance.GetAllDeviceList();
  }

  public static void EnterNewCity()
  {
    float[] factoryGoPosition = GameConfigUtilities.FactoryGoPosition;
    LuaCSharpBridgeUtil.TransferInfo(new float[3]
    {
      factoryGoPosition[0],
      factoryGoPosition[1],
      factoryGoPosition[2]
    }, new float[3]
    {
      factoryGoPosition[3],
      factoryGoPosition[4],
      factoryGoPosition[5]
    });
    GameEntry.Lua.CloseUIWindow(LuaWindowConfig.PadWindow);
    GameEntry.Lua.CloseUIWindow(LuaWindowConfig.ProductionControlWindow);
  }

  public static void TransferInfo(float[] pos, float[] rot)
  {
    Vector3 position = new Vector3(pos[0], pos[1], pos[2]);
    Quaternion rotation = Quaternion.Euler(new Vector3(rot[0], rot[1], rot[2]));
    SelfObject characterObj = TPS.RunTime.Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    characterObj.CharacterLocomotion.SetPositionAndRotation(position, rotation, false, false);
  }

  public static int GetPutCount() => TPS.RunTime.Singleton<DecorateManager>.instance.GetPutCount();

  public static TechTreeBuffType GetTreeEnumToInt(string subTag)
  {
    return (TechTreeBuffType) Enum.Parse(typeof (TechTreeBuffType), subTag);
  }

  public static void LuaSetLayer(GameObject gameObject, string layerName)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    gameObject.SetLayer(LayerMask.NameToLayer(layerName));
  }

  public static int LuaGetLayer(string layerName) => LayerMask.NameToLayer(layerName);

  public static void ShowTips(int languageID)
  {
    GameEntry.Lua.ShowTips(TipType.Tips, 0, LanguageManager.GetText(languageID));
  }

  public static void ShowTips(TipType tipType, int languageID)
  {
    GameEntry.Lua.ShowTips(tipType, 0, LanguageManager.GetText(languageID));
  }

  public static void ShowTips(string message) => GameEntry.Lua.ShowTips(TipType.Tips, 0, message);

  public static void ShowTips(TipType tipType, string message)
  {
    GameEntry.Lua.ShowTips(tipType, 0, message);
  }

  public static void ShowTips(
    int languageID,
    bool awakePos,
    TipType tipType,
    Action confirmCallBack,
    Action cancelCallBack)
  {
    GameEntry.Lua.ShowTips(TipType.Tips, 0, LanguageManager.GetText(languageID), confirmCallBack, cancelCallBack, awakePos);
  }

  public static void ShowTips(
    string message,
    bool awakePos,
    TipType tipType,
    Action confirmCallBack,
    Action cancelCallBack)
  {
    GameEntry.Lua.ShowTips(tipType, 0, message, confirmCallBack, cancelCallBack, awakePos);
  }

  public static void ShowTips(int languageID, LuaCSharpBridgeUtil.BattleToastTypeEnums toastType)
  {
    LuaCSharpBridgeUtil.DispatchBattleToastEvent(LanguageManager.GetText(languageID), toastType);
  }

  public static void ShowTips(string message, LuaCSharpBridgeUtil.BattleToastTypeEnums toastType)
  {
    LuaCSharpBridgeUtil.DispatchBattleToastEvent(message, toastType);
  }

  private static void DispatchBattleToastEvent(
    string tipMsg,
    LuaCSharpBridgeUtil.BattleToastTypeEnums toastType)
  {
    GlobalEvent.DispatchEvent("ShowBattleToast", (object) tipMsg, (object) toastType);
  }

  public static void DispatchShowExpRateEvent(bool active)
  {
    GlobalEvent.DispatchEvent("ShowExpRate", (object) active);
  }

  public static void CSharpLog(string message)
  {
  }

  public static void CSharpLogError(string message) => LogManager.LogError(message);

  public static bool GetWindowNameByID(int id, out string winName)
  {
    return LuaWindowConfig.GetWindowNameByID(id, out winName);
  }

  public static EERowData GetSht(int key, System.Type type)
  {
    return TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get(key, type);
  }

  public static List<EERowData> GetShtList(System.Type type)
  {
    if (type == (System.Type) null)
      return (List<EERowData>) null;
    if (type.IsSubclassOf(typeof (EERowData)))
      return TPS.RunTime.Singleton<ExcelDataLoader>.instance.GetListByType(type);
    LogManager.LogError("获取表数据类型错误," + type.FullName);
    return (List<EERowData>) null;
  }

  public static bool CompareCommonAccShtTypeIsSame(
    CommonAccessoryType commonAccessoryType,
    int commonAccShtID)
  {
    FrameCommonAccessorySht commonAccessorySht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonAccShtID);
    return commonAccessorySht != null && commonAccessorySht.CommonAccessoryType == commonAccessoryType;
  }

  public static string GetMediaPlayerPath(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    return $"{Application.streamingAssetsPath}/{path}";
  }

  public static string GetResPathByID(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    return path;
  }

  public static GameFrameworkComponent GetFrameworkComponent(string compName)
  {
    return UnityGameFramework.Runtime.GameEntry.GetComponent(compName);
  }

  public static bool CanLuaDebug()
  {
    bool isDebuf = false;
    if ((bool) (UnityEngine.Object) GlobalConfig.instance)
      isDebuf = !LogManager.BlockLog(LOGTYPE.Lua);
    LuaCSharpBridgeUtil.SetLuaDebug(isDebuf);
    return isDebuf;
  }

  public static void SetLuaDebug(bool isDebuf) => Debugger.useLog = isDebuf;

  public static void AddCameraToCtrlCameraStack(string path, int index = 0)
  {
    if (path == null)
      return;
    TPS.RunTime.Singleton<UICameraManager>.instance.AddCameraToCtrlCameraStack(GameObject.Find(path).GetComponent<Camera>(), index);
  }

  public static void RmvCameraToCtrlCameraStack(string path)
  {
    if (path == null)
      return;
    TPS.RunTime.Singleton<UICameraManager>.instance.RmvCameraToCtrlCameraStack(GameObject.Find(path).GetComponent<Camera>());
  }

  public static ByteString StringToBytes(string str)
  {
    return ByteString.CopyFrom(Encoding.Default.GetBytes(str));
  }

  public static string BytesToString(ByteString bytes) => bytes.ToStringUtf8();

  public static bool ChangeCharacterWeapon(
    Transform entity,
    int weaponID,
    Action<Transform> sucessCbFun)
  {
    if (!((UnityEngine.Object) entity == (UnityEngine.Object) null))
      return TPS.RunTime.Singleton<CharacterManager>.instance.ChangeCharacterWeaponByOrder(entity.transform, weaponID, sucessCbFun);
    LogManager.LogError("charaObj is Null");
    return false;
  }

  public static bool ChangeCharacterAccessory(
    Transform entity,
    int suitID,
    int accessoryID,
    int index,
    Action<Transform> sucessCbFun)
  {
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
    {
      LogManager.LogError("charaObj is Null");
      return false;
    }
    if (!TPS.RunTime.Singleton<CharacterManager>.instance.AreaIsCommonAccessory(index))
      return TPS.RunTime.Singleton<CharacterManager>.instance.ChangeCharacterAccessoryByOrder(entity.transform, suitID, accessoryID, index, sucessCbFun);
    if (accessoryID > 0)
    {
      FrameCommonAccessorySht commonAccessorySht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(accessoryID);
      if (commonAccessorySht == null)
        return false;
      int num = (int) TPS.RunTime.Singleton<CharacterManager>.instance.CommonAccessoryType2AccessoryType(commonAccessorySht.CommonAccessoryType);
      if (commonAccessorySht.CommonAccessoryType == CommonAccessoryType.Cloak)
        UniRx.Async.UniTaskExtensions.Forget(TPS.RunTime.Singleton<CharacterManager>.instance.SetCloakCommonAcc(entity, accessoryID, suitID, AccessoryLoadGroupFlag.Show));
      else
        TPS.RunTime.Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByOrder(entity.transform, suitID, accessoryID, index, sucessCbFun);
      TPS.RunTime.Singleton<CharacterManager>.instance.CloseConflictForTargetAcc(entity.transform, commonAccessorySht.CommonAccessoryType);
    }
    else
    {
      if (index == 9)
        TPS.RunTime.Singleton<CharacterManager>.instance.RemoveCloak(entity);
      TPS.RunTime.Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(entity.transform, index);
    }
    return true;
  }

  public static void ChangeSceneCharacterAccessory(
    int seqID,
    int skinID,
    int areaID,
    int accessoryShtID)
  {
    if (TPS.RunTime.Singleton<CharacterManager>.instance.AreaIsCommonAccessory(areaID))
    {
      if (accessoryShtID <= 0)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int>("CloseSceneCommonAccessory", seqID, skinID, areaID);
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int>("ChangeSceneCommonAccessory", seqID, skinID, areaID, accessoryShtID);
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int>("ChangeCharacterAccessoryPrefab", seqID, skinID, areaID, accessoryShtID);
  }

  public static void DissolveCharacter(Transform targetTrans, float value)
  {
  }

  public static void AddWeaponEffect(Transform weaponTrans, int weaponShtID, Action sucessCbFun = null)
  {
    if ((UnityEngine.Object) weaponTrans == (UnityEngine.Object) null)
      LogManager.LogError("AddWeaponEffect weaponTrans is Null");
    else if (weaponShtID <= 0)
    {
      LogManager.LogError("AddWeaponEffect weaponShtID is Null");
    }
    else
    {
      string weaponAssetPath = AssetPathUtility.GetWeaponAssetPath(weaponShtID);
      if (string.IsNullOrEmpty(weaponAssetPath))
        return;
      ResourceManager.LoadAsset<WeaponAsset>(weaponAssetPath, (CallBack<WeaponAsset>) (asset =>
      {
        if (asset.showEffects == null)
          return;
        foreach (ShowWeaponEffectConf showEffect in asset.showEffects)
        {
          ShowWeaponEffectConf conf = showEffect;
          if (conf.showWeaponResID > 0)
            EntityExtension.Show3DUIEntity(conf.showWeaponResID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
            {
              if (!(bool) (UnityEngine.Object) entity)
              {
                LogManager.LogError($"加载武器特效模型失败 id={conf.showWeaponResID}");
              }
              else
              {
                entity.transform.SetParent(weaponTrans);
                entity.transform.localRotation = Quaternion.Euler(conf.showWeaponEffectRotation.x, conf.showWeaponEffectRotation.y, conf.showWeaponEffectRotation.z);
                entity.transform.localPosition = conf.showWeaponEffectPos;
                if ((double) conf.showWeaponEffectScale.x > 0.0 && (double) conf.showWeaponEffectScale.y > 0.0)
                {
                  entity.transform.localScale = new Vector3(conf.showWeaponEffectScale.x, conf.showWeaponEffectScale.y, conf.showWeaponEffectScale.z);
                }
                else
                {
                  entity.transform.localScale = Vector3.one;
                  LogManager.LogError($"武器特效模型id={conf.showWeaponResID} showWeaponEffectScale没有配置");
                }
                int layer = weaponTrans.gameObject.layer;
                entity.gameObject.layer = layer;
                entity.gameObject.CustomActive(true);
                foreach (TMP_Text componentsInChild in entity.gameObject.GetComponentsInChildren<TextMeshPro>())
                  componentsInChild.text = WeaponNickNameEffect.ParseTextFont(GameEntry.Lua.GetUserName());
                Action action = sucessCbFun;
                if (action == null)
                  return;
                action();
              }
            }));
        }
      }));
    }
  }

  public static void DispatchFramePreviewColor(
    GameObject roleObj,
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    FrameColorData[] colorDataList)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AccessoryType, int, int, FrameColorData[]>((object) roleObj, "ChangeFrameColor", accessoryType, suitID, seqID, colorDataList);
  }

  public static void DispatchFramePreviewAdvanceColor(
    GameObject roleObj,
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    int areaID,
    int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AccessoryType, int, int, int, int>((object) roleObj, "ChangeFrameAdvanceColor", accessoryType, suitID, seqID, areaID, itemID);
  }

  public static void DispatchRmvAdvanceColor(
    GameObject roleObj,
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    int areaID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AccessoryType, int, int, int>((object) roleObj, "RmvFrameAdvanceColor", accessoryType, suitID, seqID, areaID);
  }

  public static void ReplaceCharacterFrame(int newFrameID)
  {
    CheatCommands.ReplaceCharacterFrame(newFrameID);
  }

  public static void DispatchWindowRootAdjust(int windID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("WindowRootAdjust", windID);
  }

  public static int GetOnShowCharacterID()
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.GetInstance().Character;
    return character != null ? character.characterSht.ID : 0;
  }

  public static string GetUserUid() => TPS.RunTime.Singleton<CharacterManager>.instance.accountData.uid;

  public static string GetUserSecret() => TPS.RunTime.Singleton<CharacterManager>.instance.accountData.secret;

  public static string GetUserName() => TPS.RunTime.Singleton<CharacterManager>.instance.accountData.account;

  public static void CameraTestMove() => Opsive.Shared.Events.EventHandler.ExecuteEvent("StartPDATimeLine");

  public static void CameraTestMoveResume() => Opsive.Shared.Events.EventHandler.ExecuteEvent("ExitPDATimeLine");

  public static void SetLoginSquadInfo(CharacterSquadInfoResponse squadInfoResponse)
  {
    if (squadInfoResponse == null)
    {
      LogManager.LogError("编队信息不能为空");
    }
    else
    {
      int currentSquadId = squadInfoResponse.CurrentSquadID;
      if (currentSquadId > squadInfoResponse.SquadInfo.Count)
        return;
      CharacterSquadFormat characterSquadFormat = squadInfoResponse.SquadInfo[currentSquadId - 1];
      int hashCode = CampType.Char.GetHashCode();
      SquadEntity squadEntity1;
      int num1;
      if (characterSquadFormat.Squads.TryGetValue(CampType.Pet.GetHashCode(), out squadEntity1) && squadEntity1.Members.TryGetValue(1, out num1) && num1 > 0)
        TPS.RunTime.Singleton<CharacterManager>.instance.mainPosPetSeqID = num1;
      SquadEntity squadEntity2;
      if (characterSquadFormat.Squads.TryGetValue(hashCode, out squadEntity2))
      {
        for (int index = 1; index <= LevelManager.Support2Position; ++index)
        {
          int num2;
          if (squadEntity2.Members.TryGetValue(index, out num2) && num2 > 0)
          {
            TPS.RunTime.Singleton<CharacterManager>.instance.mainPosFrameSeqID = num2;
            break;
          }
        }
      }
      else
        Debug.LogError((object) $"没有在 CharacterSquadInfoResponse 回包中找到key={hashCode}的数据");
    }
  }

  public static bool HasState(BeUnit beUnit, StateFlag flag)
  {
    return beUnit != null && beUnit.HasState(flag);
  }

  public static float LuaGetUpLvCostExp(int ascendExp, int modRare)
  {
    return FormulaCalculate.GetUpLvCostExp(ascendExp, modRare);
  }

  public static float LuaGetModCostGold(int modExp) => FormulaCalculate.GetModCostGold(modExp);

  public static float LuaGetModSellGold(int modLevel, int basePrice)
  {
    return FormulaCalculate.GetModSellGold(modLevel, basePrice);
  }

  public static float LuaGetModDestructed(int dealAmount, int modLv)
  {
    return FormulaCalculate.GetModDestructed(dealAmount, modLv);
  }

  public static float LuaGetFrameRCost(float baseCost, float finalCost)
  {
    return FormulaCalculate.GetSkillRCost(baseCost, finalCost);
  }

  public static int LuaGetBuildVipSpeed(float intialRushCost, float finishPct)
  {
    return FormulaCalculate.GetBuildVipSpeed(intialRushCost, finishPct);
  }

  public static float LuaGetRecoil(
    float vertRecoil,
    float vertRecoilFix,
    float horiRecoil,
    float horiRecoilFix)
  {
    return FormulaCalculate.GetRecoil(vertRecoil, vertRecoilFix, horiRecoil, horiRecoilFix);
  }

  public static float LuaGetCrosshairRangeShow(float crosshairRange, float realCrossHair)
  {
    return FormulaCalculate.GetCrosshairRangeShow(crosshairRange, realCrossHair);
  }

  public static float LuaGetElementWeaponDmgShow(
    float val0,
    float val1,
    float val2,
    float val3,
    float val4,
    float val5,
    float val6,
    float val7,
    float val8,
    float val9,
    float val10)
  {
    return FormulaCalculate.GetElementWeaponDmgShow(val0, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10);
  }

  public static float LuaGetModPoint(int basePoint, int modLevel)
  {
    return FormulaCalculate.GetModPoint(basePoint, modLevel);
  }

  public static int LuaGetActivityRewardsFormula(
    int baseVal,
    int growthVal,
    int playerLevel,
    int stageIndex)
  {
    return FormulaCalculate.GetActivityRewardsFormula(baseVal, growthVal, playerLevel, stageIndex);
  }

  public static float LuaGetWeaponBaseAttr(int weaponShtID, AttributeType attrType)
  {
    float weaponBaseAttr = 0.0f;
    if (weaponShtID <= 0)
      return weaponBaseAttr;
    float attrNum;
    AttributeCalculateUtility.GetWeaponBaseAttr(weaponShtID, attrType, out attrNum);
    return attrNum;
  }

  public static float LuaGetFrameBaseAttr(int frameShtID, AttributeType attrType)
  {
    float frameBase = 0.0f;
    if (frameShtID <= 0)
      return frameBase;
    AttributeCalculateUtility.GetFrameShtAttr(frameShtID, attrType, out frameBase);
    return frameBase;
  }

  public static void LuaPlayDialogue(int fungusID, Action callBack)
  {
    if (fungusID <= 0)
      return;
    FungusSht fungusSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<FungusSht>(fungusID);
    if (fungusSht == null)
      return;
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, callBack);
  }

  public static bool IsMaskKeywordOperate(
    KeywordBtnType keywordBtnType,
    KeywordOperateType compType)
  {
    return GameSettingManager.IsMaskKeywordOperate(keywordBtnType, compType);
  }

  public static Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> GetKeywordSetData(
    int index)
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.GetKeywordSetData(index).keywordDict;
  }

  public static Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> GetKeywordOriginalSetData(
    int index)
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.GetKeywordSetOriginalData(index).keywordDict;
  }

  public static void SetKeywordData(
    int selectIndex,
    Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> setData,
    float w,
    float h)
  {
    if (setData == null || setData.Count <= 0)
      return;
    string key = KeywordConstHelper.KeywordIndex2Name(selectIndex);
    if (string.IsNullOrEmpty(key))
      return;
    SingleKeywordData keywordSetData1 = TPS.RunTime.Singleton<GameSettingManager>.instance.GetKeywordSetData(selectIndex);
    foreach (KeyValuePair<KeywordBtnType, SingleKeywordData.KeywordSetData> keyValuePair in setData)
    {
      SingleKeywordData.KeywordSetData keywordSetData2 = keyValuePair.Value;
      keywordSetData2.xPivot = keywordSetData2.yPivot = 0.5f;
      keywordSetData2.anchorsMinX = keywordSetData2.anchorsMinY = keywordSetData2.anchorsMaxX = keywordSetData2.anchorsMaxY = 0.5f;
      keywordSetData1.keywordDict[keyValuePair.Key] = keywordSetData2;
    }
    LuaCSharpBridgeUtil.SetKeywordSelectIndex(selectIndex);
    TPS.RunTime.Singleton<GameSettingManager>.instance.SaveKeywordRootSize(selectIndex, Mathf.RoundToInt(w), Mathf.RoundToInt(h));
    TPS.RunTime.Singleton<GameSettingManager>.instance.SaveDefinedKeyword(key, keywordSetData1);
  }

  public static Dictionary<KeywordBtnType, string> GetKeywordNames()
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.GetKeywordNames();
  }

  public static bool GetKeywordUIRootSize(int selectIndex, out int w, out int h)
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.GetKeywordUIRootSize(selectIndex, out w, out h);
  }

  public static bool KeywordIsShowByShowMode(KeywordBtnType btnType, bool isOnline)
  {
    KeywordShowMode showMode = isOnline ? KeywordShowMode.Online : KeywordShowMode.NotOnline;
    return TPS.RunTime.Singleton<GameSettingManager>.instance.IsShowBtnByShowMode(btnType, showMode);
  }

  public static int GetKeywordSelectIndex()
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.keywordSelectIndex;
  }

  public static void SetKeywordSelectIndex(int index)
  {
    TPS.RunTime.Singleton<GameSettingManager>.instance.SaveKeywordSelectIndex(index);
  }

  public static bool CanShowKeywordUI(KeywordBtnType uiType)
  {
    return TPS.RunTime.Singleton<GameSettingManager>.instance.CanShowKeywordUI(uiType, false);
  }

  public static bool ScreenPointToUICanvasLocalPos(
    float posX,
    float posY,
    out float finalX,
    out float finalY)
  {
    finalX = finalY = 0.0f;
    RectTransform component = GameEntry.Lua.Get2DUICanvas()?.GetComponent<RectTransform>();
    Camera uiCamera = GameEntry.Lua.GetUICamera();
    Vector2 pos = new Vector2(posX, posY);
    Camera camera = uiCamera;
    Vector2 vector2 = default;
    ref Vector2 local = ref vector2;
    int num = UGUITool.ScreenPointToLocalPoint(component, pos, camera, out local) ? 1 : 0;
    if (num == 0)
      return num != 0;
    finalX = vector2.x;
    finalY = vector2.y;
    return num != 0;
  }

  public static void KeywordPosFromSettingToUI(
    float posX,
    float posY,
    out float finalX,
    out float finalY)
  {
    Rect rect = GameEntry.Lua.Get2DUICanvas().GetComponent<RectTransform>().rect;
    float width = rect.width;
    float height = rect.height;
    float canvasWidth = (float) UGUITool.canvasWidth;
    float canvasHeight = (float) UGUITool.canvasHeight;
    finalX = posX * (width / canvasWidth);
    finalY = posY * (height / canvasHeight);
  }

  public static void KeywordPosFromUIToSetting(
    float posX,
    float posY,
    out float finalX,
    out float finalY)
  {
    Rect rect = GameEntry.Lua.Get2DUICanvas().GetComponent<RectTransform>().rect;
    float width = rect.width;
    float height = rect.height;
    float canvasWidth = (float) UGUITool.canvasWidth;
    float canvasHeight = (float) UGUITool.canvasHeight;
    finalX = posX * (canvasWidth / width);
    finalY = posY * (canvasHeight / height);
  }

  public static bool GetCompositeElementSource(
    int weaponID,
    int compositeEl,
    float attrNum,
    out int el1,
    out int el2)
  {
    el1 = el2 = 0;
    WeaponSht weaponSht = TPS.RunTime.Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null || !LuaCSharpBridgeUtil.AttrIsCompositeElement(compositeEl))
      return false;
    ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) compositeEl);
    ElementFlag[] weaponElementFlag = weaponSht.WeaponElementFlag;
    float[] weaponElementFlagDmg = weaponSht.WeaponElementFlagDmg;
    for (int index = 0; index < weaponElementFlag.Length; ++index)
    {
      if (weaponElementFlagDmg.Length <= index || weaponElementFlag[index] == element && (double) Mathf.Abs(attrNum - weaponElementFlagDmg[index]) < 1.0 / 1000.0)
        return false;
    }
    return ElementFlagUtility.GetCompositeElementSource(element, out el1, out el2);
  }

  public static bool AttrIsCompositeElement(int compositeEl)
  {
    ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) compositeEl);
    return element != ElementFlag.Null && ElementFlagUtility.IsCompositeElement(element);
  }

  public static float GetbatteryLevel() => 1f;

  public static void LuaEnterGame()
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.EnterGame();
    LuaCSharpBridgeUtil.ReviewSliceRecord();
  }

  private static void ReviewSliceRecord()
  {
    if (APPCofing.instance.channelType != APPCofing.ChannelType.Steam || !APPCofing.instance.isReview)
      return;
    string userUid = LuaCSharpBridgeUtil.GetUserUid();
    if (string.IsNullOrEmpty(userUid))
      return;
    string key = "SteamReviewSliceRecord" + userUid;
    if (PlayerPrefs.GetInt(key, 0) != 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatSetSliceRequest()
    {
      SliceID = 81000022.ToString()
    });
    PlayerPrefs.SetInt(key, 1);
  }

  public static void LuaStartUpSDK(string uid)
  {
    if (string.IsNullOrEmpty(uid))
      return;
    TPS.RunTime.Singleton<global::SDKManager>.GetInstance().SubmitRealNameUid(uid);
  }

  public static bool LuaGetPlatformIsEditor()
  {
    return Application.platform == RuntimePlatform.WindowsEditor;
  }

  public static Texture2D EncodeQrImage(string content, int width, int height)
  {
    MultiFormatWriter multiFormatWriter = new MultiFormatWriter();
    Dictionary<EncodeHintType, object> dictionary1 = new Dictionary<EncodeHintType, object>()
    {
      {
        (EncodeHintType) 4,
        (object) "UTF-8"
      },
      {
        (EncodeHintType) 3,
        (object) ErrorCorrectionLevel.M
      }
    };
    string str = content;
    int num1 = width;
    int num2 = height;
    Dictionary<EncodeHintType, object> dictionary2 = dictionary1;
    BitMatrix bitMatrix = LuaCSharpBridgeUtil.DeleteWhite(multiFormatWriter.encode(str, (BarcodeFormat) 2048 /*0x0800*/, num1, num2, (IDictionary<EncodeHintType, object>) dictionary2));
    int width1 = bitMatrix.Width;
    int height1 = bitMatrix.Height;
    Texture2D texture2D = new Texture2D(width1, height1);
    for (int y = 0; y < height1; ++y)
    {
      for (int x = 0; x < width1; ++x)
        texture2D.SetPixel(x, y, bitMatrix[y, x] ? Color.black : Color.white);
    }
    texture2D.Apply();
    texture2D.filterMode = FilterMode.Point;
    return texture2D;
  }

  private static BitMatrix DeleteWhite(BitMatrix matrix)
  {
    int[] enclosingRectangle = matrix.getEnclosingRectangle();
    int num1 = enclosingRectangle[2];
    int num2 = enclosingRectangle[3];
    BitMatrix bitMatrix = new BitMatrix(num1, num2);
    bitMatrix.clear();
    for (int index1 = 0; index1 < num1; ++index1)
    {
      for (int index2 = 0; index2 < num2; ++index2)
      {
        if (matrix[index1 + enclosingRectangle[0], index2 + enclosingRectangle[1]])
          bitMatrix.flip(index1, index2);
      }
    }
    return bitMatrix;
  }

  public static bool SetImageMaterial(ref Image img, Texture2D texture2D)
  {
    if ((UnityEngine.Object) img == (UnityEngine.Object) null || (UnityEngine.Object) texture2D == (UnityEngine.Object) null)
      return false;
    Sprite sprite = Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), Vector2.zero);
    img.sprite = sprite;
    return true;
  }

  public static async Task UpdateWebView(GameObject obj, string url, Action loadOverFunction)
  {
    CanvasWebViewPrefab script;
    if (!(bool) (UnityEngine.Object) obj)
    {
      script = (CanvasWebViewPrefab) null;
    }
    else
    {
      script = obj.GetComponent<CanvasWebViewPrefab>();
      if (!(bool) (UnityEngine.Object) script)
      {
        script = (CanvasWebViewPrefab) null;
      }
      else
      {
        if (script.WebView == null)
        {
          script.ScrollingEnabled = false;
          await script.WaitUntilInitialized();
          script.WebView.PageLoadScripts.Add("var styleElement = document.createElement('style');styleElement.innerText = 'body::-webkit-scrollbar { display: none; }';document.head.appendChild(styleElement);");
        }
        if (script.WebView == null)
        {
          script = (CanvasWebViewPrefab) null;
        }
        else
        {
          script.WebView.LoadUrl(url);
          try
          {
            await script.WebView.WaitForNextPageLoadToFinish();
          }
          catch (Exception ex)
          {
            Debug.Log((object) (nameof (UpdateWebView) + ex.Message));
          }
          if (loadOverFunction == null)
          {
            script = (CanvasWebViewPrefab) null;
          }
          else
          {
            loadOverFunction();
            script = (CanvasWebViewPrefab) null;
          }
        }
      }
    }
  }

  public static void ChangeInputSign(bool value)
  {
    if (value)
      Input.imeCompositionMode = IMECompositionMode.On;
    else
      Input.imeCompositionMode = IMECompositionMode.Off;
  }

  public static void ClearWebView(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    CanvasWebViewPrefab component = obj.GetComponent<CanvasWebViewPrefab>();
    if (!(bool) (UnityEngine.Object) component || component.WebView == null)
      return;
    component.WebView.LoadUrl("about:blank");
    component.WebView.WaitForNextPageLoadToFinish();
  }

  public static void RefreshWebView(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    CanvasWebViewPrefab component = obj.GetComponent<CanvasWebViewPrefab>();
    if (!(bool) (UnityEngine.Object) component || component.WebView == null)
      return;
    component.WebView.Reload();
  }

  public static void GoForwardWebView(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    CanvasWebViewPrefab component = obj.GetComponent<CanvasWebViewPrefab>();
    if (!(bool) (UnityEngine.Object) component || component.WebView == null)
      return;
    component.WebView.GoForward();
  }

  public static void GoBackWebView(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    CanvasWebViewPrefab component = obj.GetComponent<CanvasWebViewPrefab>();
    if (!(bool) (UnityEngine.Object) component || component.WebView == null)
      return;
    component.WebView.GoBack();
  }

  public static void CallAndroidPay(string data, PaymentChannelType type)
  {
  }

  public static bool IsWeChatInstalled() => TPS.RunTime.Singleton<PaymentManager>.instance.IsWeChatInstalled();

  public static bool IsAlipayInstalled() => TPS.RunTime.Singleton<PaymentManager>.instance.IsAlipayInstalled();

  public static void FinishIOSPay(string OutOrderNo)
  {
  }

  public static void CalIOSPay(string data, Action<string> callBack)
  {
  }

  public static bool LuaGetPlatformIsIOS() => false;

  public static bool LuaGetPlatformIsPC() => true;

  public static bool UsePcWindowAsset(int windID)
  {
    return (windID <= 0 || LuaWindowConfig.ExistPcConfig(windID)) && LuaCSharpBridgeUtil.LuaGetPlatformIsPC();
  }

  public static bool UsePcAsset() => LuaCSharpBridgeUtil.LuaGetPlatformIsPC();

  public static RuntimePlatform LuaGetPlatform() => Application.platform;

  public static void LuaCallSdkLogin() => TPS.RunTime.Singleton<global::SDKManager>.instance.Login();

  public static string LuaGetSDKToken() => TPS.RunTime.Singleton<global::SDKManager>.instance.GetToken();

  public static string GetPlayerName() => TPS.RunTime.Singleton<global::SDKManager>.instance.GetPlayerName();

  public static bool SdkHasPay() => TPS.RunTime.Singleton<global::SDKManager>.instance.HasPay();

  public static void CallSdkPay(string shopId, string outOrderNo, Action<bool, int> callBack)
  {
    shopId = "intothevoid_" + shopId;
    TPS.RunTime.Singleton<global::SDKManager>.instance.SdkPay(shopId, outOrderNo, callBack);
  }

  public static void CallSdkPayUrl(
    string shopId,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> callBack)
  {
    shopId = "intothevoid_" + shopId;
    TPS.RunTime.Singleton<global::SDKManager>.instance.SdkPayUrl(shopId, outOrderNo, url, signature, callBack);
  }

  public static void CallObtainOwnedPurchases()
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.ObtainOwnedPurchases();
  }

  public static void ReportOrderComplete(string order)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.ReportOrderComplete(order);
  }

  public static int LuaGetTapAgeRange() => TPS.RunTime.Singleton<global::SDKManager>.instance.GetAgeRange();

  public static void CheckPaymentLimit(long amount, Action<bool> action)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.CheckPaymentLimit(amount, action);
  }

  public static void SubmitPayment(long amount)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.SubmitPayment(amount);
  }

  public static void ReportUserGameInfo(string id, string name, int level, string jsonData)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.ReportUserGameInfo(id, name, level, jsonData);
  }

  public static void SetTapCacheRangeIndex()
  {
    int tapAgeRange = LuaCSharpBridgeUtil.LuaGetTapAgeRange();
    if (tapAgeRange <= -1)
      return;
    LuaCSharpBridgeUtil.tapCacheAgeRange = tapAgeRange.ToString();
  }

  private static int GetPlatformIndex() => TPS.RunTime.Singleton<ChannelManager>.instance.GetPlatformIndex();

  public static int GetClientPlatformInfo() => LuaCSharpBridgeUtil.GetPlatformIndex();

  public static string GetDeviceInfo() => LuaCSharpBridgeUtil.deviceName;

  public static string GetInstallChannelInfo() => string.Empty;

  public static string LBTest() => "我是乐变测试 C#流程取消测试";

  public static string GetClientDeviceInfo() => LuaCSharpBridgeUtil.deviceName;

  public static string GetClientIdentifier() => SystemInfo.deviceUniqueIdentifier;

  public static string GetSDKOaid() => TPS.RunTime.Singleton<global::SDKManager>.instance.GetSDKOaid();

  public static void SetSDKTrack(string name, string jsonData)
  {
    TPS.RunTime.Singleton<global::SDKManager>.instance.SetTrack(name, jsonData);
  }

  public static void SetSDKLog(bool sign) => TPS.RunTime.Singleton<global::SDKManager>.instance.SetLog(sign);

  public static void LuaSetUserData(string account, string psd)
  {
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.SetString(account, psd);
    component.Save();
  }

  public static string LuaGetUserData(string account)
  {
    string userData = "";
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      userData = component.GetString(account, "");
    return userData;
  }

  public static void LuaSaveRecord(string recordName, string key, int value)
  {
    RecordManager.SaveRecord(recordName, key, value);
  }

  public static void LuaSaveRecord(string recordName, string key, string value)
  {
    RecordManager.SaveRecord(recordName, key, value);
  }

  public static int LuaGetRecord(string recordName, string key, int value)
  {
    return RecordManager.GetTRecord<int>(recordName, key, value);
  }

  public static string LuaGetRecord(string recordName, string key, string value)
  {
    return RecordManager.GetStringRecord(recordName, key, value);
  }

  public static Vector3 LuaScreenPointToWorld(Camera camera, Vector3 pos)
  {
    return (UnityEngine.Object) camera != (UnityEngine.Object) null ? camera.ScreenToWorldPoint(pos) : Vector3.zero;
  }

  public static Vector2 LuaWorldPosToScreen(Vector3 pos) => UGUITool.GetUGUIForScreenPos(pos);

  public static void LuaSetMainCameraState(bool bOpen)
  {
    if ((UnityEngine.Object) LuaCSharpBridgeUtil._mainCamera == (UnityEngine.Object) null)
      LuaCSharpBridgeUtil._mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
    if ((UnityEngine.Object) LuaCSharpBridgeUtil._mainCamera != (UnityEngine.Object) null)
      LuaCSharpBridgeUtil._mainCamera.gameObject.SetActive(bOpen);
    LuaCSharpBridgeUtil._MainCameraState = bOpen;
  }

  public static bool GetMainCameraState() => LuaCSharpBridgeUtil._MainCameraState;

  public static void LuaSetBuglyUid()
  {
    int num = int.Parse(LuaCSharpBridgeUtil.GetUserUid()) + 60000000;
    if (!(num.ToString() != string.Empty))
      return;
    CrashSightAgent.SetUserId(num.ToString());
  }

  public static void SaveSetting() => TPS.RunTime.Singleton<GameSettingManager>.GetInstance().Save();

  public static string LuaCallIllegalWordFilter(string text)
  {
    return TPS.RunTime.Singleton<global::SDKManager>.instance.IllegalWordFilter(text);
  }

  public static bool LuaCallIllegalWordsExist(string text)
  {
    return TPS.RunTime.Singleton<global::SDKManager>.instance.IllegalWordsExist(text);
  }

  public static void LuaPlayVoice(int resID, int index)
  {
    if (resID <= 0 || !TPS.RunTime.Singleton<AudioManager>.HasInstance())
      return;
    TPS.RunTime.Singleton<AudioManager>.instance.PlayVoice(resID, index);
  }

  public static void LuaPlayVoice(int resID)
  {
    if (resID <= 0 || !TPS.RunTime.Singleton<AudioManager>.HasInstance())
      return;
    TPS.RunTime.Singleton<AudioManager>.instance.PlayVoice(resID);
  }

  public static void LuaPlayVoice(string clipName)
  {
    if (!(clipName != string.Empty) || !TPS.RunTime.Singleton<AudioManager>.HasInstance())
      return;
    TPS.RunTime.Singleton<AudioManager>.instance.PlayVoice(clipName);
  }

  public static void StopVoiceByEventName(string eventName)
  {
    TPS.RunTime.Singleton<AudioManager>.instance.StopVoiceByEventName(eventName);
  }

  public static void PlayIndexVoice(int resID, int index)
  {
    if (resID <= 0 || !TPS.RunTime.Singleton<AudioManager>.HasInstance())
      return;
    TPS.RunTime.Singleton<AudioManager>.instance.PlayIndexVoice(resID, index);
  }

  public static void LuaPlayBeUnitVoice(
    int resID,
    int beUnitID,
    int StateValue,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    TPS.RunTime.Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, beUnitID, StateValue, gameObject, cb, eventNameCbFun);
  }

  public static void LuaPlayFrameVoice(
    int resID,
    int beUnitID,
    int frameShtID,
    int index,
    int suitOrder,
    bool frameSuitIndex,
    VoicePlayType voicePlayType = VoicePlayType.Event,
    int itemIndex = 0,
    Action<int> callBack = null)
  {
    LuaCSharpBridgeUtil.StopUICharacterVoice2();
    if (!frameSuitIndex)
      suitOrder = -1;
    if (voicePlayType == VoicePlayType.Event)
      TPS.RunTime.Singleton<AudioManager>.instance.PlayUICharacterVoiceEvent(resID, beUnitID, frameShtID, suitOrder, index, cb: (AudioCtrl.EventCallback) (() =>
      {
        Action<int> action = callBack;
        if (action == null)
          return;
        action(itemIndex);
      }));
    else
      TPS.RunTime.Singleton<AudioManager>.instance.PlayUICharacterVoice(resID, beUnitID, frameShtID, suitOrder - 1, cb: (AudioCtrl.EventCallback) (() =>
      {
        Action<int> action = callBack;
        if (action == null)
          return;
        action(itemIndex);
      }));
  }

  public static void PlayUICharacterVoice(
    int resID,
    int beUnitID,
    int frameID = 0,
    int suitOrder = -1,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    LuaCSharpBridgeUtil.StopUICharacterVoice2();
    TPS.RunTime.Singleton<AudioManager>.instance.PlayUICharacterVoice(resID, beUnitID, frameID, suitOrder, gameObject, cb, eventNameCbFun);
  }

  public static void StopUICharacterVoice()
  {
    TPS.RunTime.Singleton<AudioManager>.instance.StopUICharacterVoice();
  }

  public static void StopUICharacterVoice2()
  {
    TPS.RunTime.Singleton<AudioManager>.instance.StopUICharacterVoice2();
  }

  public static void PlayBGM(int resID) => TPS.RunTime.Singleton<AudioManager>.GetInstance().PlayBGM(resID);

  public static void LuaPlayLPF() => TPS.RunTime.Singleton<AudioManager>.GetInstance().PlayLPF();

  public static void LuaStopLPF() => TPS.RunTime.Singleton<AudioManager>.GetInstance().StopLPF();

  public static void LuaSetLowPassFilter()
  {
    TPS.RunTime.Singleton<AudioManager>.GetInstance().PauseEnemyVoice();
  }

  public static void LuaResetLowPassFilter()
  {
    TPS.RunTime.Singleton<AudioManager>.GetInstance().ResumeEnemyVoice();
  }

  public static void LoadModelBank(string bankName)
  {
    TPS.RunTime.Singleton<AudioManager>.instance.LoadBank(bankName);
  }

  public static void UnLoadModelBank(List<string> bankList)
  {
    foreach (string bank in bankList)
      TPS.RunTime.Singleton<AudioManager>.instance.UnloadBank(bank);
  }

  public static void LuaPlayAMB(int resID) => TPS.RunTime.Singleton<AudioManager>.GetInstance().PlayAMB(resID);

  public static void LuaResetAMB()
  {
    if (!TPS.RunTime.Singleton<MapManager>.HasInstance())
      return;
    RoomBase activeRoom = TPS.RunTime.Singleton<MapManager>.instance.activeRoom;
    if (activeRoom == null || activeRoom.roomSht == null)
      return;
    TPS.RunTime.Singleton<MapManager>.instance.PlayerAmbientMusic(activeRoom.roomSht);
  }

  public static void DispatchShowWindowEvent(int windowID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ShowUIWindow", windowID);
  }

  public static void InitLayerManager(Transform uiRoot)
  {
    TPS.RunTime.Singleton<UILayerManager>.instance.Initial(uiRoot);
  }

  public static void TriggerWindowAnimEvent(bool isOpen, int windowID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>(isOpen ? "PlayWindowOpenAnimator" : "PlayWindowCloseAnimator", windowID);
  }

  public static void GetChatAsset(Action<ChatShortcutAsset> CallBack)
  {
    ResourceManager.LoadScriptObject<ChatShortcutAsset>("Assets/ABResources/Data/Scriptables/ChatData/ChatShortcut.asset", (CallBack<ChatShortcutAsset>) (asset => CallBack(asset)));
  }

  public static bool LuaRegexIllegalCharacter(string word)
  {
    if (string.IsNullOrEmpty(word))
      return true;
    if (LuaCSharpBridgeUtil._characterRegex == null)
      LuaCSharpBridgeUtil._characterRegex = new Regex("^[0-9a-zA-Z一-龥]{1,15}$");
    return LuaCSharpBridgeUtil._characterRegex == null || !LuaCSharpBridgeUtil._characterRegex.IsMatch(word);
  }

  public static bool IsValidPhoneNumber(string phoneNumber)
  {
    if (string.IsNullOrEmpty(phoneNumber))
      return false;
    if (LuaCSharpBridgeUtil._accountRegex == null)
      LuaCSharpBridgeUtil._accountRegex = new Regex("^1[3-9]\\d{9}$");
    return LuaCSharpBridgeUtil._accountRegex.IsMatch(phoneNumber);
  }

  public static bool IsValidPassword(string psw)
  {
    if (string.IsNullOrEmpty(psw))
      return false;
    if (LuaCSharpBridgeUtil._pswRegex == null)
      LuaCSharpBridgeUtil._pswRegex = new Regex("^(?![a-zA-Z.@$!%*#_~?&^]+$)(?![0-9.@$!%*#_~?&^]+$)[0-9a-zA-Z.@$!%*#_~?&^]{8,16}");
    return LuaCSharpBridgeUtil._pswRegex.IsMatch(psw);
  }

  public static bool IsValidIDNumber(string idNumber)
  {
    if (string.IsNullOrEmpty(idNumber))
      return false;
    if (LuaCSharpBridgeUtil._idNumRegex == null)
      LuaCSharpBridgeUtil._idNumRegex = new Regex("^(1[1-5]|2[1-3]|3[1-7]|4[1-6]|5[0-4]|6[1-5]|71|8[1-2]|91)\\d{4}(19|20)\\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\\d|3[01])\\d{3}(\\d|X)$");
    return LuaCSharpBridgeUtil._idNumRegex.IsMatch(idNumber);
  }

  public static bool IsValidHexColor(string value)
  {
    return !string.IsNullOrWhiteSpace(value) && LuaCSharpBridgeUtil.ColorRegex.IsMatch(value.Trim());
  }

  public static void LuaCopyText(string text)
  {
    TextEditor textEditor = new TextEditor();
    textEditor.text = text;
    textEditor.SelectAll();
    textEditor.Copy();
  }

  public static void SetExamUIState() => LuaCSharpBridgeUtil.showExamUI = true;

  public static bool LuaGetExamUIState() => LuaCSharpBridgeUtil.showExamUI;

  public static int LuaGetIPType() => (int) APPCofing.instance.netType;

  public static int LuaGetChannelType() => TPS.RunTime.Singleton<ChannelManager>.instance.GetAppChannelType();

  public static bool GetIsTapTapPC() => TPS.RunTime.Singleton<ChannelManager>.instance.GetIsTapTapPC();

  public static int LuaGetLoginChannel() => TPS.RunTime.Singleton<ChannelManager>.instance.GetLoginChannel();

  public static void LuaSetLoginChannelType(int loginChannel)
  {
    TPS.RunTime.Singleton<ChannelManager>.instance.SetLoginChannel(loginChannel);
    TPS.RunTime.Singleton<global::SDKManager>.instance.SetUseSdk(loginChannel);
  }

  public static List<int> GetLoginTypes() => TPS.RunTime.Singleton<ChannelManager>.instance.GetLoginTypes();

  public static string GetChannelStr() => TPS.RunTime.Singleton<ChannelManager>.instance.GetLoginChannelStr();

  public static string GetAgeRange() => TPS.RunTime.Singleton<ChannelManager>.instance.GetAgeRange();

  public static bool IsShieldOfficialTo()
  {
    return TPS.RunTime.Singleton<ChannelManager>.instance.IsShieldOfficialTo();
  }

  public static void LuaCallOpenURL(string url)
  {
    if (!(url != string.Empty))
      return;
    AOTSDKManager.SDKManager.OpenURL(url);
  }

  public static bool CheckCanSetting()
  {
    CanvasGroup component;
    if (GameEntry.Lua.Get2DUICanvas().transform.TryGetComponent<CanvasGroup>(out component) && (double) component.alpha == 0.0)
      return false;
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.GetInstance().Character;
    return (character == null || !character.HasState(StateFlag.BlockInputCamera)) && (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.CutPlay) != TPS.RunTime.Battle.GameState.Null && !GameEntry.Lua.WindowIsOpen(LuaWindowConfig.LoadingWindow) && !TPS.RunTime.Singleton<TimelineManager>.GetInstance().GetIsPlaying() && !MonoSingleton<DialogueManager>.Instance.GetIsPlaying(DialogueType.Out) && !MonoSingleton<DialogueManager>.Instance.GetIsPlaying(DialogueType.Inside);
  }

  public static bool CloseOverlayUI() => TPS.RunTime.Singleton<VideoManager>.instance.ClosePlayingUI();

  public static bool GetIsGameOver()
  {
    return (FightDataManager.GameState & TPS.RunTime.Battle.GameState.FightEnd) != TPS.RunTime.Battle.GameState.Null || (FightDataManager.GameState & TPS.RunTime.Battle.GameState.GameCalculate) != TPS.RunTime.Battle.GameState.Null;
  }

  public static void SetSelectCharacterList(int[] array)
  {
  }

  public static Color TryParseHtmlString(string htmlString)
  {
    if (string.IsNullOrEmpty(htmlString))
      return Color.clear;
    if (!htmlString.Contains("#"))
      htmlString = StringUtility.UnsafeStringMultConcat("#", htmlString);
    Color color;
    return ColorUtility.TryParseHtmlString(htmlString, out color) ? color : Color.clear;
  }

  public static string ToHtmlStringRGB(Color color) => "#" + ColorUtility.ToHtmlStringRGB(color);

  public static Quaternion LuaGetAtanAngle(Vector3 tagPoint, Vector3 myPoint, float offsetAngle = 0.0f)
  {
    if ((UnityEngine.Object) TPS.RunTime.Singleton<UICameraManager>.instance.uiCamera == (UnityEngine.Object) null)
      return new Quaternion();
    Vector2 normalized = ((Vector2) tagPoint - (Vector2) myPoint).normalized;
    return Quaternion.Euler(new Vector3(0.0f, 0.0f, Mathf.Atan2(normalized.y, normalized.x) * 57.29578f + offsetAngle));
  }

  public static void EnterUISystem(int interactionID, Action callBack)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, Action>(nameof (EnterUISystem), interactionID, callBack);
  }

  public static void MoveToBeUnit(BeUnit beUnit, Action callBack = null)
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (character == null || character.HasState(StateFlag.BlockTeleport))
      return;
    ICityTranslateEffect cityRoom = TPS.RunTime.Singleton<MapManager>.instance.activeRoom as ICityTranslateEffect;
    if (cityRoom != null)
      cityRoom.PlayEnterTranslateEffect((Action) (() =>
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, Action>(nameof (MoveToBeUnit), beUnit, callBack);
        cityRoom.PlayExitTranslateEffect();
      }));
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, Action>(nameof (MoveToBeUnit), beUnit, callBack);
  }

  public static void RefreshInteractionState(
    RepeatedField<Protos.InteractionState> InteractionStateList)
  {
    foreach (Protos.InteractionState interactionState in InteractionStateList)
      TPS.RunTime.Singleton<NPCStateDataService>.instance.InteractionStateChangeResponse(interactionState);
  }

  public static List<int> GetInteractionListByLevel(LevelSht levelSht = null)
  {
    return TPS.RunTime.Singleton<TownInteractionDataService>.instance.GetActiveNPCList(levelSht);
  }

  public static bool TryGetNearestTpUnit(BeUnit target, out EntityUnit entityUnit)
  {
    entityUnit = (EntityUnit) null;
    if (target == null || (UnityEngine.Object) target.beObject == (UnityEngine.Object) null || TPS.RunTime.Singleton<EntityManager>.instance == null)
      return false;
    IReadOnlyList<EntityUnit> allUnit = TPS.RunTime.Singleton<EntityManager>.instance.GetAllUnit();
    if (allUnit == null || ((IReadOnlyCollection<EntityUnit>) allUnit).Count == 0)
      return false;
    Vector3 position = target.beObject.transform.position;
    float num1 = float.MaxValue;
    foreach (EntityUnit entityUnit1 in (IEnumerable<EntityUnit>) allUnit)
    {
      if (!((UnityEngine.Object) entityUnit1?.beObject == (UnityEngine.Object) null) && entityUnit1.linkInteractiveUnit != null && entityUnit1.linkInteractiveUnit.InteractionSht.InteractorType == InteractorType.TeleportPoint)
      {
        float num2 = Vector3.Distance(position, entityUnit1.beObject.transform.position);
        if ((double) num2 < (double) num1)
        {
          num1 = num2;
          entityUnit = entityUnit1;
        }
      }
    }
    return entityUnit != null;
  }

  public static bool GetInteractionLockState(int unitLevelID)
  {
    NPCStateData npcStateData;
    return !TPS.RunTime.Singleton<NPCStateDataService>.instance.interactionAllMap.TryGetValue(unitLevelID, out npcStateData) || !npcStateData.isActivated;
  }

  public static void SetObjectLayerToUIObject3D(GameObject obj)
  {
    if (!((UnityEngine.Object) obj != (UnityEngine.Object) null))
      return;
    obj.SetLayerRecursively(LayerManager.UIObject3D);
  }

  public static void SetRewardChestEvent(bool state)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("RewardChestWindowEvent", state);
  }

  public static void OpenRewardChestEvent() => Opsive.Shared.Events.EventHandler.ExecuteEvent("RewardChestOpenEvent");

  public static void ChangeRewardChestEvent(ItemSht itemSht)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ItemSht>("RewardChestChangeEvent", itemSht);
  }

  public static int GetUIIgnoreLayer() => LayerManager.CameraIgnore;

  public static int GetUIShowLayer() => LayerManager.UI;

  public static int Get3DUIShowLayer() => LayerManager.D3UI;

  public static List<int> LuaGetShowDropWorldPoolSht(out long refreshTime)
  {
    long refreshTime1;
    ItemPoolSht dropWorldPoolSht = TPS.RunTime.Singleton<LevelManager>.instance.GetShowDropWorldPoolSht(out refreshTime1);
    refreshTime = refreshTime1;
    return dropWorldPoolSht != null ? LuaCSharpBridgeUtil.ParseItemPool(dropWorldPoolSht) : (List<int>) null;
  }

  public static void SetLevelSelectRecord(int nodeID, int normallevelIndex)
  {
    if (nodeID <= 0)
      return;
    RecordManager.SaveRecord("LevelSelect" + LuaCSharpBridgeUtil.GetUserUid(), nodeID.ToString(), normallevelIndex);
  }

  public static void SetCityDifficultyIndexToLocal(int index)
  {
    RecordManager.SaveRecord("CityDifficulty", LuaCSharpBridgeUtil.GetUserUid(), index);
  }

  public static int GetCityDifficultyIndex()
  {
    return RecordManager.GetIntRecord("CityDifficulty", LuaCSharpBridgeUtil.GetUserUid(), 0);
  }

  public static void PlayMedia(int resID)
  {
    TPS.RunTime.Singleton<VideoManager>.instance.PlayTutorialMedia(resID);
  }

  public static int GettWifiSignalStrength()
  {
    using (new AndroidJavaClass("android.net.wifi.WifiManager"))
    {
      using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        return androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getSystemService", new object[1]
        {
          (object) "wifi"
        }).Call<AndroidJavaObject>("getConnectionInfo", Array.Empty<object>()).Call<int>("getRssi", Array.Empty<object>());
    }
  }

  public static int GetSlotMachineMaxPlayTimes()
  {
    return (int) math.clamp(math.floor((float) (GameEntry.Lua.GetBagItemCount(34100007) / 1)), 0.0f, 10f);
  }

  public static void LuaLoadAnimatorController(int resID, Animator animator)
  {
    UIProfileManager.LoadAnimatorController(resID, animator);
  }

  public static void LuaUnloadAnimatorController() => UIProfileManager.UnloadAnimatorController();

  public static void LuaResetScrollRectZoom(UIScrollRectZoom scrollRectZoom)
  {
    if (!(bool) (UnityEngine.Object) scrollRectZoom)
      return;
    scrollRectZoom.ResetZoom();
  }

  public static void LuaAddLineConnector(UILineConnector uiLineConnector, RectTransform[] points)
  {
    if ((UnityEngine.Object) uiLineConnector == (UnityEngine.Object) null || points == null)
      return;
    uiLineConnector.AddTransforms(points);
  }

  public static void LuaSendGameRecord(
    Dictionary<string, int> originalDictionary,
    Dictionary<int, int> itemInfo = null)
  {
    if (LuaCSharpBridgeUtil.splitDictionaries != null)
    {
      foreach (Dictionary<string, string> splitDictionary in LuaCSharpBridgeUtil.splitDictionaries)
        splitDictionary.Clear();
    }
    else
    {
      if (LuaCSharpBridgeUtil.splitDictionaries == null)
        LuaCSharpBridgeUtil.splitDictionaries = new Dictionary<string, string>[6];
      for (int index = 0; index < 6; ++index)
        LuaCSharpBridgeUtil.splitDictionaries[index] = new Dictionary<string, string>();
    }
    if (originalDictionary.Count < 6)
    {
      foreach (KeyValuePair<string, int> original in originalDictionary)
      {
        string key = original.Key.Replace("Window", "");
        LuaCSharpBridgeUtil.splitDictionaries[0].Add(key, original.Value.ToString());
      }
    }
    else
    {
      int num = 0;
      foreach (KeyValuePair<string, int> original in originalDictionary)
      {
        string key = original.Key.Replace("Window", "");
        LuaCSharpBridgeUtil.splitDictionaries[num % 6].Add(key, original.Value.ToString());
        ++num;
      }
    }
    Generic10ArgsLog generic10ArgsLog = RequestLogUtilities.Send_界面使用统计_64500001(LuaCSharpBridgeUtil.splitDictionaries[0], LuaCSharpBridgeUtil.splitDictionaries[1], LuaCSharpBridgeUtil.splitDictionaries[2], LuaCSharpBridgeUtil.splitDictionaries[3], LuaCSharpBridgeUtil.splitDictionaries[4], LuaCSharpBridgeUtil.splitDictionaries[5], itemInfo);
    LogPushRequest logPushRequest = new LogPushRequest();
    logPushRequest.Log.Add(generic10ArgsLog);
    NetworkManager.SendProtoMessage((IMessage) logPushRequest);
  }

  public static void SetCityGlobalVolumeState(bool isActive)
  {
    RenderMachineMgr.SetCityGlobalVolumeState(isActive);
  }

  public static void SetRenderMachine(RenderStateType stateType)
  {
    RenderMachineMgr.EnterState(stateType);
  }

  public static void SetRenderMachineToLast()
  {
    RenderMachineMgr.EnterState(RenderMachineMgr.lastState);
  }

  public static void Set3DCameraStack(bool stackTop = false)
  {
    TPS.RunTime.Singleton<UICameraManager>.instance.Set3DCameraStack(stackTop);
  }

  public static void CreateTower(
    int alliedLevelID,
    ItemData itemData,
    Vector3 bornPos,
    Quaternion rot,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    TPS.RunTime.Singleton<FightDataManager>.instance.NewBuildTower(itemData);
    TPS.RunTime.Singleton<LevelManager>.instance.SetTowerLevelData(alliedLevelID, itemData);
    TPS.RunTime.Singleton<AlliedManager>.instance.CreateTower(alliedLevelID, itemData, bornPos, rot, callBack);
  }

  public static int GetTempBuildCount(ItemData itemData)
  {
    return TPS.RunTime.Singleton<FightDataManager>.instance.GetTempBuildCount(itemData);
  }

  public static Dictionary<ItemData, int> GetTowerBuildData()
  {
    return TPS.RunTime.Singleton<FightDataManager>.instance.towerBuildList;
  }

  public static void WheelCreateTower(
    int alliedLevelID,
    ItemData itemData,
    Vector3 bornPos,
    Quaternion rot,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    AlliedLevelSht alliedLevelSht = TPS.RunTime.Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
    if (alliedLevelSht != null)
    {
      float techTreeAttribute = TPS.RunTime.Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(CampType.Tower, AttributeType.BattleSupStartTime);
      float battleSupStartTime = alliedLevelSht.BattleSupStartTime * (1f + techTreeAttribute);
      float[] startTimeLevelFix = TPS.RunTime.Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
      if (startTimeLevelFix != null && 1 < startTimeLevelFix.Length && (double) startTimeLevelFix[1] != 0.0)
        battleSupStartTime = FormulaCalculate.GetFinalBattleSupStartTime(battleSupStartTime, startTimeLevelFix[1]);
      if (!GlobalConfig.instance.NoSkillCoolDown && (double) TPS.RunTime.Singleton<FightDataManager>.instance.BattleTime < (double) battleSupStartTime / 1000.0)
      {
        LuaCSharpBridgeUtil.ShowTips("启动时间未到", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
        return;
      }
      if (TPS.RunTime.Singleton<TeamManager>.instance.IsSupportItemInCooldown(alliedLevelID))
      {
        LuaCSharpBridgeUtil.ShowTips("冷却中", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
        return;
      }
    }
    TPS.RunTime.Singleton<WheelManager>.instance.WheelCreateTower(alliedLevelID, itemData, callBack);
  }

  public static void WheelCreateServant(
    int alliedLevelID,
    ItemData itemdata,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    AlliedLevelSht alliedLevelSht = TPS.RunTime.Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
    if (alliedLevelSht != null)
    {
      float techTreeAttribute = TPS.RunTime.Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(CampType.Servant, AttributeType.BattleSupStartTime);
      float battleSupStartTime = alliedLevelSht.BattleSupStartTime * (1f + techTreeAttribute);
      float[] startTimeLevelFix = TPS.RunTime.Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
      if (startTimeLevelFix != null && 1 < startTimeLevelFix.Length && (double) startTimeLevelFix[1] != 0.0)
        battleSupStartTime = FormulaCalculate.GetFinalBattleSupStartTime(battleSupStartTime, startTimeLevelFix[1]);
      if (!GlobalConfig.instance.NoSkillCoolDown && (double) TPS.RunTime.Singleton<FightDataManager>.instance.BattleTime < (double) battleSupStartTime / 1000.0)
      {
        LuaCSharpBridgeUtil.ShowTips("启动时间未到", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
        return;
      }
      if (TPS.RunTime.Singleton<TeamManager>.instance.IsSupportItemInCooldown(alliedLevelID))
      {
        LuaCSharpBridgeUtil.ShowTips("冷却中", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
        return;
      }
    }
    List<BeUnit> unitListByLevelId = TPS.RunTime.Singleton<AlliedManager>.instance.GetBeUnitListByLevelID(alliedLevelID);
    for (int index = 0; index < unitListByLevelId.Count; ++index)
    {
      BeUnit beUnit = unitListByLevelId[index];
      if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      {
        ItemData itemData;
        bool towerSeqId = TPS.RunTime.Singleton<AlliedManager>.instance.GetTowerSeqID(beUnit.UID, out itemData);
        Vector3 beObjectPos = beUnit.beObject.GetBeObjectPos();
        RoomManagerDemo.SendActionSubMsg<CS_CreateTower>(new CS_CreateTower()
        {
          Remove = true,
          CreatorNetId = TPS.RunTime.Singleton<RoomManagerDemo>.instance.myNetworkedId,
          Pos = new v3()
          {
            X = beObjectPos.x,
            Y = beObjectPos.y,
            Z = beObjectPos.z
          },
          SeqId = towerSeqId ? (itemData != null ? itemData.SeqID : 0) : 0
        });
      }
      beUnit.SetDead();
    }
    SelfObject characterObj = TPS.RunTime.Singleton<CharacterManager>.GetInstance().CharacterObj;
    if ((UnityEngine.Object) characterObj == (UnityEngine.Object) null)
      return;
    GameObject gameObject = characterObj.gameObject;
    Quaternion rotation = gameObject.transform.rotation;
    Vector3 vector3 = gameObject.transform.position + (-2f * gameObject.transform.right + 2f * gameObject.transform.forward);
    Vector3 bornPos = AstarPath.active.GetNearest(vector3).node.ClosestPointOnNode(vector3);
    int level = TPS.RunTime.Singleton<MapManager>.instance.activeRoom == null || TPS.RunTime.Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0] == 0 ? 1 : TPS.RunTime.Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0];
    switch (TPS.RunTime.Singleton<MapManager>.instance.activeRoom)
    {
      case EndlessRoom _:
        level = EndlessRoom.multiWaveRoomSpawnerData.GetCurrentWaveEmyLv();
        break;
      case FixedRoom fixedRoom:
        level = fixedRoom.GetCurrentEmyLv();
        break;
      default:
        Debug.LogError((object) "当前房间不是endlessroom也不是fixedroom，通知策划处理！");
        break;
    }
    LuaCSharpBridgeUtil.CreateServant(itemdata, alliedLevelID, bornPos, rotation, callBack, level);
  }

  public static AlliedUnit CreateServant(
    ItemData itemdata,
    int alliedLevelID,
    Vector3 bornPos,
    Quaternion rot,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    int level = 1)
  {
    return TPS.RunTime.Singleton<AlliedManager>.instance.CreateServant(itemdata, alliedLevelID, bornPos, rot, (BeUnit) TPS.RunTime.Singleton<CharacterManager>.GetInstance().Character, callBack, level);
  }

  public static int GetWheelTowerBuildCount(ItemData itemData)
  {
    return TPS.RunTime.Singleton<FightDataManager>.instance.GetWheelTowerBuildCount(itemData);
  }

  public static bool GetIsBuildArea() => TPS.RunTime.Singleton<WheelManager>.instance.IsStayBuildArea();

  public static void WheelCreateInteractive(int levelID, TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    SelfObject characterObj = TPS.RunTime.Singleton<CharacterManager>.GetInstance().CharacterObj;
    if ((UnityEngine.Object) characterObj == (UnityEngine.Object) null)
      return;
    GameObject gameObject = characterObj.gameObject;
    Quaternion rotation = gameObject.transform.rotation;
    Vector3 vector3 = gameObject.transform.position + (0.0f * gameObject.transform.right + 1.5f * gameObject.transform.forward);
    Vector3 bornPos = AstarPath.active.GetNearest(vector3).node.ClosestPointOnNode(vector3);
    if (TPS.RunTime.Singleton<RoomManagerDemo>.instance.IsInTown)
      TPS.RunTime.Singleton<RoomManagerDemo>.instance.TownInteractCreate(levelID, bornPos, rotation);
    else if (TPS.RunTime.Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      Vector3 eulerAngles = rotation.eulerAngles;
      RoomManagerDemo.SendActionSubMsg<C_WheelCreateInteractive>(new C_WheelCreateInteractive()
      {
        LevelId = levelID,
        Pos = new v3()
        {
          X = bornPos.x,
          Y = bornPos.y,
          Z = bornPos.z
        },
        Rot = new v3()
        {
          X = eulerAngles.x,
          Y = eulerAngles.y,
          Z = eulerAngles.z
        }
      });
    }
    else
      TPS.RunTime.Singleton<InteractiveManager>.instance.Create(levelID, bornPos, rotation, callBack: callBack);
  }

  public static bool WheelAddCharacterBuff(int buffID)
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.GetInstance().Character;
    if (character == null)
      return false;
    TPS.RunTime.Singleton<BuffManager>.instance.AddBuff((IBuffTarget) character, buffID);
    return true;
  }

  public static void LuaSetWheelUIEnable(bool canUse)
  {
    TPS.RunTime.Singleton<WheelManager>.instance.SetWheelUIEnable(canUse);
  }

  public static void OutputLog(object log) => Debug.Log(log);

  public static void OutputErrorLog(object log) => Debug.LogError(log);

  public static void LuaPlayVideo(
    int resID,
    VideoPlayer player,
    RawImage rawImage,
    Action<VideoPlayer> onLoopReachedCB = null,
    int rtWidth = 1280 /*0x0500*/,
    int rtHeight = 720,
    string extraPath = null)
  {
    if (!(bool) (UnityEngine.Object) player)
      LogManager.LogError("[LuaPlayVideo]错误，未找到VideoPlayer");
    else
      VideoManager.PlayVideo(resID, player, rawImage, rtWidth, rtHeight, onLoopReachedCB, extraPath);
  }

  public static void NewLuaPlayVideo(
    int resID,
    VideoPlayer player,
    RawImage rawImage,
    Action onLoadedCB = null,
    Action<VideoPlayer> onLoopReachedCB = null,
    int rtWidth = 1280 /*0x0500*/,
    int rtHeight = 720,
    string extraPath = null)
  {
    if (!(bool) (UnityEngine.Object) player)
      LogManager.LogError("[LuaPlayVideo]错误，未找到VideoPlayer");
    else
      VideoManager.PlayVideo(resID, player, rawImage, rtWidth, rtHeight, onLoadedCB, onLoopReachedCB, extraPath);
  }

  public static void NewLuaPlayVideo2(
    int resID,
    VideoPlayer player,
    RawImage rawImage,
    Action onLoadedCB = null,
    Action<VideoPlayer> onLoopReachedCB = null,
    Action onLoadError = null,
    int rtWidth = 1280 /*0x0500*/,
    int rtHeight = 720,
    string extraPath = null)
  {
    if (!(bool) (UnityEngine.Object) player)
      LogManager.LogError("[LuaPlayVideo]错误，未找到VideoPlayer");
    else
      VideoManager.PlayVideo(resID, player, rawImage, rtWidth, rtHeight, onLoadedCB, onLoopReachedCB, onLoadError, extraPath);
  }

  public static void LuaUnloadAllVideoClip() => VideoManager.UnloadAllVideoClip();

  public static void LuaUnloadVideoClip(int resID) => VideoManager.UnloadVideoClip(resID);

  public static void LuaReleaseVideo(VideoPlayer player, RawImage rawImage = null)
  {
    if ((UnityEngine.Object) player == (UnityEngine.Object) null)
      LogManager.LogError("[LuaPlayVideo]错误，未找到VideoPlayer");
    else
      VideoManager.ReleaseTemporaryTargetTexture(player, rawImage);
  }

  public static void LuaAddEventToVideoPlayer(
    VideoPlayer videoPlayer,
    Action<VideoPlayer> onLoopReachedCB)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null)
      LogManager.LogError("[LuaAddEventToVideoPlayer]错误，未找到VideoPlayer");
    else
      videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (player =>
      {
        Action<VideoPlayer> action = onLoopReachedCB;
        if (action == null)
          return;
        action(player);
      });
  }

  public static void LuaSetVideoPlayerRT(VideoPlayer player, RenderTexture texture)
  {
    player.targetTexture = texture;
  }

  public static void LuaResetVideoPlayer(VideoPlayer videoPlayer)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null)
      LogManager.LogError("[LuaAddEventToVideoPlayer]错误，未找到VideoPlayer");
    else
      VideoManager.ResetVideoPlayer(videoPlayer);
  }

  public static void SetModelPartAnimator(
    GameObject player,
    string bodyValue,
    string facialValue,
    bool mouthValue)
  {
    ModelAnimatorHandle.SetPartAnimator(player, bodyValue, facialValue, mouthValue);
  }

  public static bool GetCanInputShortcutKey()
  {
    ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
    return !(currentProcedure is ProcedureBattlePreLoad) && !(currentProcedure is ProcedureCityPreLoad) && !TPS.RunTime.Singleton<WheelManager>.instance.isBuilding && !LuaCSharpBridgeUtil.LuaGetDialogueState(DialogueType.NPC);
  }

  public static void SetModelBodyAnimator(GameObject obj, string bodyParam)
  {
    ModelAnimatorHandle.SetBody(obj, bodyParam);
  }

  public static void SetModelMouthAnimator(GameObject obj, bool isMouth)
  {
    ModelAnimatorHandle.SetMouth(obj, isMouth);
  }

  public static void SetWheelPlayable(CharacterObject obj, WheelActionSht sht)
  {
    obj.SetPlayable(sht);
  }

  public static void SetPlayerExpression(WheelExpressionSht sht)
  {
    SelfUnit character = TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<WheelExpressionSht>((object) character, "PlayerExpressionChangeInfo", sht);
  }

  public static void SetPlayerTitle(CharacterUnit characterUnit = null)
  {
    if (characterUnit == null)
      characterUnit = (CharacterUnit) TPS.RunTime.Singleton<CharacterManager>.instance.Character;
    if (characterUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) characterUnit, "PlayerTitleChangeInfo");
  }

  public static RenderTexture CreateRenderTexture(
    int rtWidth,
    int rtHeight,
    bool isHdrEnabled,
    bool needsAlpha,
    string name)
  {
    int byGraphicsQuality = TPS.RunTime.Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality();
    RenderTexture renderTexture = RenderUtility.CreateRenderTexture(rtWidth, rtHeight, isHdrEnabled, needsAlpha, byGraphicsQuality);
    if (QualitySettings.anisotropicFiltering > AnisotropicFiltering.Disable)
      renderTexture.anisoLevel = (int) QualitySettings.anisotropicFiltering;
    renderTexture.filterMode = TPS.RunTime.Singleton<QualityManager>.instance.GetTextureFilterMode();
    renderTexture.name = name;
    return renderTexture;
  }

  public static void ReleaseRenderTexture(RenderTexture rt) => RenderTexture.ReleaseTemporary(rt);

  public static void BeginLuaSample(string sampleName)
  {
  }

  public static void EndLuaSample()
  {
  }

  public static bool ProcedureIsSupportShortcuts()
  {
    switch (GameEntry.Procedure.CurrentProcedure)
    {
      case ProcedureBattlePreLoad _:
      case ProcedureCityPreLoad _:
        return false;
      default:
        return true;
    }
  }

  public static void ShowTeamShuttleMachine(GameObject teamWin, Action successCallBack)
  {
    if ((UnityEngine.Object) teamWin == (UnityEngine.Object) null)
      return;
    LuaCSharpBridgeUtil._teamComponent = teamWin.SafeAddComponent<TeamComponent>();
    LuaCSharpBridgeUtil._teamComponent.StartLoadTeamShuttleMachine(successCallBack);
  }

  public static void HideTeamShuttleMachine()
  {
    if (!(bool) (UnityEngine.Object) LuaCSharpBridgeUtil._teamComponent)
      return;
    LuaCSharpBridgeUtil._teamComponent.DisposeSelf();
  }

  public static void EnterTeamCameraState()
  {
    if (!(bool) (UnityEngine.Object) LuaCSharpBridgeUtil._teamComponent)
      return;
    LuaCSharpBridgeUtil._teamComponent.EnterTeamCameraState();
  }

  public static void ChangeTeamCameraActiveState(bool bActive)
  {
    if (!(bool) (UnityEngine.Object) LuaCSharpBridgeUtil._teamComponent)
      return;
    LuaCSharpBridgeUtil._teamComponent.ChangeTeamCameraActiveState(bActive);
  }

  public static void RefreshTeamCharacterModelByMap(
    int activeTeamIndex,
    Dictionary<int, TeamUnitData> teamDataMap)
  {
    if ((UnityEngine.Object) LuaCSharpBridgeUtil._teamComponent == (UnityEngine.Object) null || teamDataMap == null)
      return;
    LuaCSharpBridgeUtil._teamComponent.StartLoadTeamCharacterByTeamMap(activeTeamIndex, teamDataMap);
  }

  public static int GetTeamBattlefieldAidSlotDefaultCount() => 1;

  public static UIShopDisplayComponent ShowShopShuttleMachine(GameObject shopWin)
  {
    return (UnityEngine.Object) shopWin == (UnityEngine.Object) null ? (UIShopDisplayComponent) null : shopWin.SafeAddComponent<UIShopDisplayComponent>();
  }

  public static void RecycleShopShuttleMachine(UIShopDisplayComponent shopDisplayComponent)
  {
    if (!(bool) (UnityEngine.Object) shopDisplayComponent)
      return;
    shopDisplayComponent.Recycle();
  }

  public static void DisposeShopShuttleMachine(UIShopDisplayComponent shopDisplayComponent)
  {
    if (!(bool) (UnityEngine.Object) shopDisplayComponent)
      return;
    shopDisplayComponent.Dispose();
  }

  public static void ShowShopDisplayEntity(
    UIShopDisplayComponent shopDisplayComponent,
    int resID,
    RawImage rawImage,
    Action<GameObject> callBack = null)
  {
    if (!(bool) (UnityEngine.Object) shopDisplayComponent || !(bool) (UnityEngine.Object) rawImage)
      return;
    shopDisplayComponent.StartLoad(resID, rawImage, callBack);
  }

  public static void ResetShopDisplayLightmap(UIShopDisplayComponent shopDisplayComponent)
  {
    if (!(bool) (UnityEngine.Object) shopDisplayComponent)
      return;
    shopDisplayComponent.ResetPrefabLightmapData();
  }

  public static void AddPlayableStopAction(
    UIShopDisplayComponent shopDisplayComponent,
    PlayableDirector director,
    Action stoppedCb = null)
  {
    if (!(bool) (UnityEngine.Object) shopDisplayComponent || !(bool) (UnityEngine.Object) director)
      return;
    shopDisplayComponent.AddPlayableStopAction(director, stoppedCb);
  }

  public static void AddPlayableStopAction(
    UIDisplayRTComponent uiDisplayRTComponent,
    PlayableDirector director,
    Action stoppedCb = null)
  {
    if (!(bool) (UnityEngine.Object) uiDisplayRTComponent || !(bool) (UnityEngine.Object) director)
      return;
    uiDisplayRTComponent.AddPlayableStopAction(director, stoppedCb);
  }

  public static void DisposeUIDisplayRTComponent(UIDisplayRTComponent uiDisplayRTComponent)
  {
    if (!(bool) (UnityEngine.Object) uiDisplayRTComponent)
      return;
    uiDisplayRTComponent.Dispose();
  }

  public static string GenerateStuffShareText(int itemID, ShareModInfo modInfo = default (ShareModInfo))
  {
    return ShareTextGenerator.GenerateStuffTypeShareText(itemID, modInfo);
  }

  public static string GenerateModBuildShareText(
    ItemData itemData,
    ItemData linkItemData,
    int polarizationCount,
    Dictionary<int, int> polarizationInfo,
    Dictionary<int, ShareModInfo> modsInfo,
    Dictionary<int, ShareModInfo> linkModsInfo)
  {
    return ShareTextGenerator.GenerateModBuildTypeShareText(itemData, linkItemData, polarizationCount, polarizationInfo, modsInfo, linkModsInfo);
  }

  public static string GenerateFrameExteriorShareText(
    ItemData itemData,
    Dictionary<int, int> accessory,
    Dictionary<int, ShareAccessoryItem> colorInfos,
    Dictionary<int, Dictionary<int, ShareAccessoryItem>> commonColorInfos)
  {
    return ShareTextGenerator.GenerateFrameExteriorShareText(itemData, accessory, colorInfos, commonColorInfos);
  }

  public static string[] GetShareText(string content) => LinkCompressor.AnalyzeText(content);

  public static string DecompressLink(string content) => LinkCompressor.DecompressLink(content);

  public static ShareModBuildInfo GetModBuildData(string content)
  {
    return ShareTextGenerator.GenerateModBuildDataFromShareText(content);
  }

  public static ShareFrameExteriorInfo GetFrameExteriorData(string content)
  {
    return ShareTextGenerator.GenerateFrameExteriorDataFromShareText(content);
  }

  public static void SetUseOutNet(int index) => NetworkManager.SetConnectLocation(index);

  public static string GetHttpIP() => NetworkManager.HttpIP;

  public static string GetLoginIp() => NetworkManager.LoginIP;

  public static string GetExtraWebAddress() => NetworkManager.SystemWebAddress;

  public static string GetOfficialIP() => NetworkManager.OfficialIP;

  public static int GetPort() => NetworkManager.Port;

  public static string LuaGetClusterServerIP() => NetworkManager.HttpIP + "/server";

  public static void LuaSetClusterIps(List<string> ips) => NetworkManager.SetClusterIPs(ips);

  public static bool LuaGetClusterIpsExist()
  {
    List<string> clusterIpList = AddressConfig.ClusterIPList;
    // ISSUE: explicit non-virtual call
    return clusterIpList != null && (clusterIpList.Count) > 0;
  }

  public static void InitialTcpNet() => NetworkManager.InitialTcpNet();

  public static void SetIpWithPort(string ip, int port) => NetworkManager.SetServer(ip, port);

  public static void NetConnect() => NetworkManager.Connect();

  public static bool IsConnect()
  {
    return NetworkManager.SocketIsConnect && NetworkManager.NetStateIsConnect;
  }

  public static void NetDisConnect() => NetworkManager.DisConnect();

  public static void SendProtoMessage(IMessage imessage)
  {
    NetworkManager.SendProtoMessage(imessage);
  }

  public static void SendEmptyProtoMessage(int msgId)
  {
    NetworkManager.SendEmptyProtoMessage(msgId);
  }

  public static void AddNetworkStateEventListener(
    InputEventHandle<InputNetworkConnectStatusEvent> callBack)
  {
    NetworkManager.AddNetworkStateEvent(callBack);
  }

  public static void RmvNetworkStateEventListener(
    InputEventHandle<InputNetworkConnectStatusEvent> callBack)
  {
    NetworkManager.RmvNetworkStateEvent(callBack);
  }

  private class WeaponSystemAttrsContext
  {
    public WeaponSht WeaponSht { get; set; }

    public List<AttributeType> AttributeList { get; set; }

    public List<SystemAttributeType> SystemAttrList { get; set; }

    public Dictionary<int, UnitFinalOutAttrResult> FinalOutDict { get; set; }

    public bool CalculateWeaponElementFlagDmg { get; set; }

    public bool CalculateRangeWeaponElementFlagDmg { get; set; }

    public bool ContainElementAttr { get; set; }

    public float FixedNum { get; set; }

    public List<(AttributeType, float)> ElementMods { get; set; }
  }

  public enum BattleToastTypeEnums
  {
    Default,
    NotRepeat,
  }
}
