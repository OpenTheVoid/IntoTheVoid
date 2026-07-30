// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelEntityRelicDecorate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.DesData;
using TPSData;
using UnityEngine.Pool;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelEntityRelicDecorate
{
  public Dictionary<int, int> relicItemDic;

  public bool AddEntityRelicItem(int entityID, int itemID)
  {
    if (itemID <= 0)
      return false;
    if (this.relicItemDic == null)
      this.relicItemDic = new Dictionary<int, int>();
    this.relicItemDic[entityID] = itemID;
    return true;
  }

  public bool SelectEntityRelicItem(
    int entityID,
    int level,
    out int itemID,
    int[] validCharacters = null)
  {
    itemID = 0;
    if (entityID <= 0)
      return false;
    Dictionary<int, int> relicItemDic = this.relicItemDic;
    if (relicItemDic == null || relicItemDic.Count <= 0)
    {
      LogManager.LogError("[LevelEntityRelicDecorate] Dont Find EntityRelic");
      return false;
    }
    if (!this.relicItemDic.TryGetValue(entityID, out itemID))
      return false;
    this.AddModItemToCharacter(itemID, out bool _, validCharacters, level);
    this.relicItemDic.Remove(entityID);
    return itemID > 0;
  }

  public bool GetEntityRelicItem(int entityID, out int itemID)
  {
    itemID = 0;
    Dictionary<int, int> relicItemDic = this.relicItemDic;
    if (relicItemDic == null || relicItemDic.Count <= 0)
    {
      LogManager.LogError("Dont Find EntityRelic");
      return false;
    }
    if (this.relicItemDic.TryGetValue(entityID, out itemID))
      return itemID > 0;
    LogManager.LogError("Dont Find EntityRelic");
    return false;
  }

  public void AddModItemToCharacter(
    int modItemID,
    out bool isRgSet,
    int[] validCharacters,
    int modLv = 1)
  {
    isRgSet = false;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(modItemID);
    if (itemSht == null)
      return;
    if (itemSht.ItemType == ItemType.Weapon)
      this.ReplaceCharacterWeapon(modItemID);
    else if (itemSht.ItemType == ItemType.Mecha)
      Singleton<LevelManager>.instance.ResetMechaData2Preinstall(modItemID);
    else
      this.AddModToCharacter(modItemID, ref isRgSet, validCharacters, modLv);
  }

  private void AddModToCharacter(
    int modItemID,
    ref bool isRgSet,
    int[] validCharacters,
    int modLv)
  {
    ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(modItemID);
    if (shtByItemLinkId == null)
      return;
    Dictionary<int, (Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(shtByItemLinkId.ID, modLv);
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      CharacterUnit character = characterUnit;
      if ((validCharacters != null ? ((IEnumerable<int>) validCharacters).FirstOrDefault<int>((Func<int, bool>) (x => x == character.ExcelID)) : 1) > 0)
        Singleton<LevelManager>.instance.levelModData?.AddModToCharacter(character, shtByItemLinkId, modLv, modTypeValue);
    }
    if (modTypeValue != null)
      IDictionaryPool<int, (Type, float, string)>.Release(modTypeValue);
    Dictionary<int, int> toRelease = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
    toRelease[modItemID] = 1;
    GlobalEvent.DispatchEvent("ShowDropItems", (object) toRelease);
    CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(toRelease);
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnModBuffChange");
    isRgSet = true;
  }

  private void ReplaceCharacterWeapon(int modItemID)
  {
    if (ExcelUtility.GetShtByItemLinkID<WeaponSht>(modItemID) == null)
      return;
    Singleton<CharacterManager>.instance.Character.ReplaceWeaponByItemID(modItemID);
    Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
  }

  public void Dispose() => this.relicItemDic?.Clear();
}
