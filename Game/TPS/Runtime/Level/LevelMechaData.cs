// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelMechaData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelMechaData : IMechaInterface, IUnitModBuff
{
  private IMechaInterface mechaInterface;
  private Dictionary<int, int> buff2ModDic;

  public bool calculateAttr
  {
    get
    {
      IMechaInterface mechaInterface = this.mechaInterface;
      return mechaInterface != null && mechaInterface.calculateAttr;
    }
  }

  public int mechaCount
  {
    get
    {
      IMechaInterface mechaInterface = this.mechaInterface;
      return mechaInterface == null ? 0 : mechaInterface.mechaCount;
    }
  }

  public Dictionary<int, int> modLvDic { get; private set; }

  public void SetMechaCharacters(Dictionary<int, ItemData> characterIDs)
  {
    if (characterIDs == null || characterIDs.Count <= 0)
      return;
    KeyValuePair<int, ItemData> keyValuePair = characterIDs.FirstOrDefault<KeyValuePair<int, ItemData>>((Func<KeyValuePair<int, ItemData>, bool>) (x => x.Value != null));
    if (keyValuePair.Value == null)
      return;
    ItemData itemData = keyValuePair.Value;
    this.mechaInterface = (itemData != null ? (itemData.SeqID > 0 ? 1 : 0) : 0) != 0 ? (IMechaInterface) new NormalMecha(characterIDs) : (IMechaInterface) new PresetMecha(characterIDs);
  }

  public int GetMechaID()
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return GlobalConfig.instance.MechaID;
    IMechaInterface mechaInterface = this.mechaInterface;
    return mechaInterface == null ? 0 : mechaInterface.GetMechaID();
  }

  public bool GetMechaData(out ItemData itemData)
  {
    itemData = (ItemData) null;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle && GlobalConfig.instance.MechaID > 0)
      itemData = new ItemData()
      {
        SeqID = 0,
        Rank = 1,
        ItemID = GlobalConfig.instance.MechaID
      };
    IMechaInterface mechaInterface = this.mechaInterface;
    return mechaInterface != null && mechaInterface.GetMechaData(out itemData);
  }

  public ItemData[] GetAllMecha() => this.mechaInterface?.GetAllMecha();

  public bool GetMechaCharaByID(int id, out int charaID)
  {
    charaID = 0;
    IMechaInterface mechaInterface = this.mechaInterface;
    return mechaInterface != null && mechaInterface.GetMechaCharaByID(id, out charaID);
  }

  public bool GetMechaByCharacterID(int characterID, out ItemData itemData)
  {
    itemData = (ItemData) null;
    IMechaInterface mechaInterface = this.mechaInterface;
    return mechaInterface != null && mechaInterface.GetMechaByCharacterID(characterID, out itemData);
  }

  public bool GetPreMecha(int characterID, out int preCharacterID)
  {
    preCharacterID = 0;
    switch (this.mechaInterface)
    {
      case null:
      case NormalMecha _:
        return false;
      default:
        return this.mechaInterface.GetMechaByCharacterID(characterID, out ItemData _);
    }
  }

  public CharacterPreinstallSht GetPreinstallShtByTempCharacterID(int characterID)
  {
    return this.mechaInterface is PresetMecha mechaInterface ? mechaInterface.GetPreShtByCharacterID(characterID) : (CharacterPreinstallSht) null;
  }

  public bool GetModByBuff(int buffID, out int modID)
  {
    modID = 0;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return false;
    if (this.buff2ModDic == null)
    {
      this.buff2ModDic = new Dictionary<int, int>();
      ItemData mechaData;
      if (this.mechaInterface.GetMechaData(out mechaData))
      {
        FriendCampUnitType characterType = this.mechaInterface is PresetMecha ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter;
        Dictionary<int, int> modLvDict;
        Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(mechaData, out modLvDict, characterType);
        // ISSUE: explicit non-virtual call
        if ((battleModBuffs != null ? ((battleModBuffs.Count) > 0 ? 1 : 0) : 0) != 0)
          this.SetBuff2ModDict(modLvDict);
      }
    }
    modID = 0;
    Dictionary<int, int> buff2ModDic = this.buff2ModDic;
    // ISSUE: explicit non-virtual call
    return buff2ModDic != null && (buff2ModDic.TryGetValue(buffID, out modID));
  }

  public (bool, int) GetCacheModLv(int modID, int charaID = 0)
  {
    if (this.modLvDic == null)
      return (false, 0);
    int num;
    return this.modLvDic.TryGetValue(modID, out num) ? (true, num) : (false, 0);
  }

  private void SetBuff2ModDict(Dictionary<int, int> modDict)
  {
    if (modDict == null)
      return;
    if (this.modLvDic == null)
    {
      Dictionary<int, int> dictionary;
      this.modLvDic = dictionary = new Dictionary<int, int>();
    }
    if (this.buff2ModDic == null)
      this.buff2ModDic = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> keyValuePair in modDict)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
      if (modSht != null && modSht.ModBuff > 0)
      {
        this.buff2ModDic[modSht.ModBuff] = modSht.ID;
        this.modLvDic[modSht.ID] = keyValuePair.Value;
      }
    }
  }

  public void RefreshItemData()
  {
    if (!(this.mechaInterface is NormalMecha mechaInterface))
      return;
    mechaInterface.RefreshItemData();
  }

  public void Dispose()
  {
    this.mechaInterface?.Dispose();
    this.buff2ModDic?.Clear();
    this.modLvDic?.Clear();
    this.buff2ModDic = (Dictionary<int, int>) null;
  }
}
