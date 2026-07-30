// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelPetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelPetData
{
  private Dictionary<int, int> buff2ModDic;
  private Dictionary<int, Dictionary<int, int>> PetBuffsDic;

  public PetItemData petItemData { get; private set; }

  public PetSht petSht { get; private set; }

  public PetAppearanceSht bodyAppearance { get; private set; }

  public List<PetAppearanceSht> otherAppearance { get; private set; }

  public int colorIndex { get; private set; }

  public LevelPetData(PetItemData itemData)
  {
    this.petItemData = itemData;
    this.colorIndex = -1;
    this.SetPetData();
    this.SetPetBuffs();
  }

  private void SetPetData()
  {
    if (this.petItemData == null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.petItemData.Gene))
      return;
    this.petSht = Singleton<ExcelDataLoader>.instance.Get<PetSht>(this.petItemData.PetID);
    if (this.petSht == null)
      return;
    this.otherAppearance = new List<PetAppearanceSht>(this.petItemData.Gene.Count - 1);
    foreach (int key in this.petItemData.Gene)
    {
      PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(key);
      if (petAppearanceSht != null)
      {
        if (petAppearanceSht.PetPartType == PetPartType.Body)
          this.bodyAppearance = petAppearanceSht;
        else if (petAppearanceSht.PetPartType == PetPartType.Color)
          this.colorIndex = petAppearanceSht.ColorIndex - 1;
        else
          this.otherAppearance.Add(petAppearanceSht);
      }
    }
    if (this.bodyAppearance == null)
      return;
    LinqExtensions.IsNullOrEmpty<PetAppearanceSht>((IList<PetAppearanceSht>) this.otherAppearance);
  }

  public void SetPetBuffs()
  {
    this.PetBuffsDic = new Dictionary<int, Dictionary<int, int>>();
    Dictionary<int, int> modLvDict;
    Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs((ItemData) this.petItemData, out modLvDict, FriendCampUnitType.Pet);
    if (battleModBuffs == null || battleModBuffs.Count <= 0)
      return;
    this.PetBuffsDic[this.petSht.LinkAlliedlevelID] = modLvDict;
    this.SetBuff2ModDict(modLvDict);
  }

  private void SetBuff2ModDict(Dictionary<int, int> modDict)
  {
    if (modDict == null)
      return;
    if (this.buff2ModDic == null)
      this.buff2ModDic = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> keyValuePair in modDict)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
      if (modSht != null && modSht.ModBuff > 0)
        this.buff2ModDic[modSht.ModBuff] = modSht.ID;
    }
  }

  public (bool, int) GetCacheModLv(int modID, int alliedLevelID = 0)
  {
    if (this.PetBuffsDic == null)
      return (false, 0);
    Dictionary<int, int> dictionary;
    if (!this.PetBuffsDic.TryGetValue(alliedLevelID, out dictionary))
      return (false, 0);
    if (dictionary == null)
      return (false, 0);
    int num;
    return !dictionary.TryGetValue(modID, out num) ? (false, 0) : (true, num);
  }

  public bool GetModByBuff(int buffID, out int modID)
  {
    modID = 0;
    Dictionary<int, int> buff2ModDic = this.buff2ModDic;
    // ISSUE: explicit non-virtual call
    return buff2ModDic != null && (buff2ModDic.TryGetValue(buffID, out modID));
  }

  public void RefreshItemData()
  {
    if (this.petItemData == null)
      return;
    GameEntry.Lua.GetGeneralItemData<PetItemData>(this.petItemData.SeqID, ItemType.Pet)?.CopyData((ItemData) this.petItemData);
  }

  public void RefreshPetExp()
  {
    if (this.petItemData == null)
      return;
    PetItemData generalItemData = GameEntry.Lua.GetGeneralItemData<PetItemData>(this.petItemData.SeqID, ItemType.Pet);
    if (generalItemData == null)
      return;
    this.petItemData.Exp = generalItemData.Exp;
  }

  public void Dispose()
  {
    this.petItemData = (PetItemData) null;
    this.petSht = (PetSht) null;
    this.bodyAppearance = (PetAppearanceSht) null;
    this.colorIndex = -1;
    this.otherAppearance?.Clear();
    this.otherAppearance = (List<PetAppearanceSht>) null;
  }
}
