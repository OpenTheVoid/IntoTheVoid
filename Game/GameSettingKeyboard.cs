// Decompiled with JetBrains decompiler
// Type: GameSettingKeyboard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using XLua;

#nullable disable
public class GameSettingKeyboard : SerializedScriptableObject
{
  public int resetVer;
  public int commonResetVer;
  [OdinSerialize]
  public Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> CommonKeyboardDic;
  public int battleResetVer;
  [OdinSerialize]
  public Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> BattleKeyboardDic;
  public int systemResetVer;
  [OdinSerialize]
  public Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> SystemKeyboardDic;
  public int rouletteResetVer;
  [OdinSerialize]
  public Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> RouletteKeyboardDic;

  public bool CheckValidInput(KeyCode keyCode) => SkillConfig.BtnUINameDic.ContainsKey(keyCode);

  public void CheckVersion(GameSettingKeyboard checkData)
  {
    if (this.resetVer < checkData.resetVer)
    {
      this.ResetAll(checkData);
    }
    else
    {
      int num = this.commonResetVer < checkData.commonResetVer ? 1 : 0;
      bool flag1 = this.battleResetVer < checkData.battleResetVer;
      bool flag2 = this.systemResetVer < checkData.systemResetVer;
      bool flag3 = this.rouletteResetVer < checkData.rouletteResetVer;
      if (num != 0)
        this.CheckDelete(this.CommonKeyboardDic, checkData.CommonKeyboardDic);
      if (flag1)
        this.CheckDelete(this.BattleKeyboardDic, checkData.BattleKeyboardDic);
      if (flag2)
        this.CheckDelete(this.SystemKeyboardDic, checkData.SystemKeyboardDic);
      if (flag3)
        this.CheckDelete(this.RouletteKeyboardDic, checkData.RouletteKeyboardDic);
      if (num != 0)
      {
        Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[] conflictDic = new Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[4]
        {
          this.CommonKeyboardDic,
          this.BattleKeyboardDic,
          this.SystemKeyboardDic,
          this.RouletteKeyboardDic
        };
        this.CheckAdd(this.CommonKeyboardDic, checkData.CommonKeyboardDic, conflictDic);
        this.commonResetVer = checkData.commonResetVer;
      }
      if (flag1)
      {
        Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[] conflictDic = new Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[2]
        {
          this.CommonKeyboardDic,
          this.BattleKeyboardDic
        };
        this.CheckAdd(this.BattleKeyboardDic, checkData.BattleKeyboardDic, conflictDic);
        this.battleResetVer = checkData.battleResetVer;
      }
      if (flag2)
      {
        Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[] conflictDic = new Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[2]
        {
          this.CommonKeyboardDic,
          this.SystemKeyboardDic
        };
        this.CheckAdd(this.SystemKeyboardDic, checkData.SystemKeyboardDic, conflictDic);
        this.systemResetVer = checkData.systemResetVer;
      }
      if (flag3)
      {
        Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[] conflictDic = new Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[2]
        {
          this.CommonKeyboardDic,
          this.RouletteKeyboardDic
        };
        this.CheckAdd(this.RouletteKeyboardDic, checkData.RouletteKeyboardDic, conflictDic);
        this.rouletteResetVer = checkData.rouletteResetVer;
      }
      if (this.CommonKeyboardDic != null && this.BattleKeyboardDic != null && this.SystemKeyboardDic != null && this.RouletteKeyboardDic != null)
        return;
      this.ResetCommon(checkData);
      this.ResetBattle(checkData);
      this.ResetSystem(checkData);
      this.ResetRoulette(checkData);
    }
  }

  public void ResetAll(GameSettingKeyboard checkData)
  {
    this.resetVer = checkData.resetVer;
    this.ResetCommon(checkData);
    this.ResetBattle(checkData);
    this.ResetSystem(checkData);
    this.ResetRoulette(checkData);
  }

  private void ResetCommon(GameSettingKeyboard checkData)
  {
    this.commonResetVer = checkData.commonResetVer;
    this.CommonKeyboardDic = checkData.CommonKeyboardDic.CreateDeepCopy<Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>>();
  }

  private void ResetBattle(GameSettingKeyboard checkData)
  {
    this.battleResetVer = checkData.battleResetVer;
    this.BattleKeyboardDic = checkData.BattleKeyboardDic.CreateDeepCopy<Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>>();
  }

  private void ResetSystem(GameSettingKeyboard checkData)
  {
    this.systemResetVer = checkData.systemResetVer;
    this.SystemKeyboardDic = checkData.SystemKeyboardDic.CreateDeepCopy<Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>>();
  }

  private void ResetRoulette(GameSettingKeyboard checkData)
  {
    this.rouletteResetVer = checkData.rouletteResetVer;
    this.RouletteKeyboardDic = checkData.RouletteKeyboardDic.CreateDeepCopy<Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>>();
  }

  private void CheckDelete(
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> thisDic,
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> compareDic)
  {
    if (thisDic == null || compareDic == null)
      return;
    List<SkillConfig.CustomKeyboardType> customKeyboardTypeList = new List<SkillConfig.CustomKeyboardType>();
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in thisDic)
    {
      SkillConfig.CustomKeyboardType customKeyboardType;
      GameSettingKeyboard.KeyboardSetData keyboardSetData;
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData);
      SkillConfig.CustomKeyboardType key = customKeyboardType;
      if (!compareDic.ContainsKey(key))
        customKeyboardTypeList.Add(key);
    }
    foreach (SkillConfig.CustomKeyboardType key in customKeyboardTypeList)
      thisDic.Remove(key);
  }

  private void CheckAdd(
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> thisDic,
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> compareDic,
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData>[] conflictDic)
  {
    if (thisDic == null || compareDic == null)
      return;
    List<SkillConfig.CustomKeyboardType> customKeyboardTypeList = new List<SkillConfig.CustomKeyboardType>();
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in compareDic)
    {
      SkillConfig.CustomKeyboardType customKeyboardType;
      GameSettingKeyboard.KeyboardSetData keyboardSetData;
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData);
      SkillConfig.CustomKeyboardType key = customKeyboardType;
      if (!thisDic.ContainsKey(key))
        customKeyboardTypeList.Add(key);
    }
    for (int index1 = 0; index1 < customKeyboardTypeList.Count; ++index1)
    {
      SkillConfig.CustomKeyboardType customKeyboardType = customKeyboardTypeList[index1];
      GameSettingKeyboard.KeyboardSetData keyboardSetData1 = compareDic[customKeyboardType];
      KeyCode key1 = keyboardSetData1.key1;
      bool flag = false;
      for (int index2 = 0; index2 < conflictDic.Length; ++index2)
      {
        if (this.CheckConflict(customKeyboardType, key1, conflictDic[index2]))
        {
          flag = true;
          break;
        }
      }
      if (flag)
      {
        GameSettingKeyboard.KeyboardSetData keyboardSetData2 = keyboardSetData1 with
        {
          key1 = KeyCode.None
        };
        thisDic[customKeyboardType] = keyboardSetData2;
      }
      else
        thisDic[customKeyboardType] = keyboardSetData1;
    }
  }

  private bool CheckConflict(
    SkillConfig.CustomKeyboardType type,
    KeyCode keyCode,
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> dictionary)
  {
    if (keyCode == KeyCode.None || dictionary == null)
      return false;
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in dictionary)
    {
      GameSettingKeyboard.KeyboardSetData keyboardSetData = keyValuePair.Value;
      if (type != keyValuePair.Key && (keyboardSetData.key1 == keyCode || keyboardSetData.key2 == keyCode))
        return true;
    }
    return false;
  }

  public bool TrySetKeyBoardSetting(
    SkillConfig.CustomKeyboardType type,
    int startType,
    KeyCode key1,
    KeyCode key2)
  {
    GameSettingKeyboard.KeyboardSetData keyboardSetData;
    if (this.CommonKeyboardDic != null && this.CommonKeyboardDic.TryGetValue(type, out keyboardSetData))
    {
      keyboardSetData.startType = (GameSettingKeyboard.MyStartType) startType;
      keyboardSetData.key1 = key1;
      keyboardSetData.key2 = key2;
      this.CommonKeyboardDic[type] = keyboardSetData;
      return true;
    }
    if (this.BattleKeyboardDic != null && this.BattleKeyboardDic.TryGetValue(type, out keyboardSetData))
    {
      keyboardSetData.startType = (GameSettingKeyboard.MyStartType) startType;
      keyboardSetData.key1 = key1;
      keyboardSetData.key2 = key2;
      this.BattleKeyboardDic[type] = keyboardSetData;
      return true;
    }
    if (this.SystemKeyboardDic != null && this.SystemKeyboardDic.TryGetValue(type, out keyboardSetData))
    {
      keyboardSetData.startType = (GameSettingKeyboard.MyStartType) startType;
      keyboardSetData.key1 = key1;
      keyboardSetData.key2 = key2;
      this.SystemKeyboardDic[type] = keyboardSetData;
      return true;
    }
    if (this.RouletteKeyboardDic == null || !this.RouletteKeyboardDic.TryGetValue(type, out keyboardSetData))
      return false;
    keyboardSetData.startType = (GameSettingKeyboard.MyStartType) startType;
    keyboardSetData.key1 = key1;
    keyboardSetData.key2 = key2;
    this.RouletteKeyboardDic[type] = keyboardSetData;
    return true;
  }

  public bool TryGetKeyboardSetting(
    SkillConfig.CustomKeyboardType type,
    out GameSettingKeyboard.KeyboardSetData data)
  {
    data = new GameSettingKeyboard.KeyboardSetData();
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> commonKeyboardDic = this.CommonKeyboardDic;
    // ISSUE: explicit non-virtual call
    if ((commonKeyboardDic != null ? ((commonKeyboardDic.TryGetValue(type, out data)) ? 1 : 0) : 0) != 0)
      return true;
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> battleKeyboardDic = this.BattleKeyboardDic;
    // ISSUE: explicit non-virtual call
    if ((battleKeyboardDic != null ? ((battleKeyboardDic.TryGetValue(type, out data)) ? 1 : 0) : 0) != 0)
      return true;
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> systemKeyboardDic = this.SystemKeyboardDic;
    // ISSUE: explicit non-virtual call
    if ((systemKeyboardDic != null ? ((systemKeyboardDic.TryGetValue(type, out data)) ? 1 : 0) : 0) != 0)
      return true;
    Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> rouletteKeyboardDic = this.RouletteKeyboardDic;
    // ISSUE: explicit non-virtual call
    return (rouletteKeyboardDic != null ? ((rouletteKeyboardDic.TryGetValue(type, out data)) ? 1 : 0) : 0) != 0;
  }

  public bool HasEmpty()
  {
    SkillConfig.CustomKeyboardType customKeyboardType;
    GameSettingKeyboard.KeyboardSetData keyboardSetData1;
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in this.CommonKeyboardDic)
    {
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData1);
      GameSettingKeyboard.KeyboardSetData keyboardSetData2 = keyboardSetData1;
      if (keyboardSetData2.key1 == KeyCode.None && keyboardSetData2.key2 == KeyCode.None)
        return true;
    }
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in this.BattleKeyboardDic)
    {
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData1);
      GameSettingKeyboard.KeyboardSetData keyboardSetData3 = keyboardSetData1;
      if (keyboardSetData3.key1 == KeyCode.None && keyboardSetData3.key2 == KeyCode.None)
        return true;
    }
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in this.SystemKeyboardDic)
    {
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData1);
      GameSettingKeyboard.KeyboardSetData keyboardSetData4 = keyboardSetData1;
      if (keyboardSetData4.key1 == KeyCode.None && keyboardSetData4.key2 == KeyCode.None)
        return true;
    }
    foreach (KeyValuePair<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> keyValuePair in this.RouletteKeyboardDic)
    {
      keyValuePair.Deconstruct(out customKeyboardType, out keyboardSetData1);
      GameSettingKeyboard.KeyboardSetData keyboardSetData5 = keyboardSetData1;
      if (keyboardSetData5.key1 == KeyCode.None && keyboardSetData5.key2 == KeyCode.None)
        return true;
    }
    return false;
  }

  public enum MyStartType
  {
    Null,
    ButtonDown,
    ButtonUp,
    ButtonDownContinuous,
  }

  [LuaCallCSharp(GenFlag.No)]
  [Serializable]
  public struct KeyboardSetData
  {
    public int index;
    public bool canSetStartType;
    public GameSettingKeyboard.MyStartType startType;
    public bool lockCustom;
    public KeyCode key1;
    public KeyCode key2;
  }
}
