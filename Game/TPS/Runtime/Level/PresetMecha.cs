// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.PresetMecha
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class PresetMecha : IMechaInterface
{
  private int[] mechaDataArray;
  private CharacterPreinstallSht[] preinstallArray;

  public bool calculateAttr => false;

  public int mechaCount
  {
    get => ((IEnumerable<int>) this.mechaDataArray).Count<int>((Func<int, bool>) (t => t > 0));
  }

  public PresetMecha(Dictionary<int, ItemData> characterIDs)
  {
    this.mechaDataArray = new int[GameConfigUtilities.SquadMechaNum[1]];
    this.preinstallArray = new CharacterPreinstallSht[GameConfigUtilities.SquadMechaNum[1]];
    for (int index = 0; index < this.mechaDataArray.Length; ++index)
    {
      ItemData itemData;
      if (characterIDs.TryGetValue(index + 1, out itemData))
      {
        CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterPreinstallSht>(itemData.PreinstallID);
        if (characterPreinstallSht == null)
        {
          LogManager.LogError($"dont find CharacterPreinstallSht id={itemData.PreinstallID}");
        }
        else
        {
          this.mechaDataArray[index] = characterPreinstallSht.ID;
          this.preinstallArray[index] = characterPreinstallSht;
        }
      }
      else
      {
        this.mechaDataArray[index] = -1;
        this.preinstallArray[index] = (CharacterPreinstallSht) null;
      }
    }
  }

  int IMechaInterface.GetMechaID()
  {
    return ExcelUtility.GetShtByItemLinkID<FrameSht>(this.preinstallArray[0].ItemID).Character;
  }

  bool IMechaInterface.GetMechaCharaByID(int preinstallID, out int charaID)
  {
    charaID = preinstallID;
    for (int index = 0; index < this.preinstallArray.Length; ++index)
    {
      CharacterPreinstallSht preinstall = this.preinstallArray[index];
      if ((preinstall != null ? (preinstall.ID == preinstallID ? 1 : 0) : 0) != 0)
      {
        FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(this.preinstallArray[0].ItemID);
        charaID = shtByItemLinkId.Character;
        return true;
      }
    }
    return false;
  }

  public CharacterPreinstallSht GetPreShtByCharacterID(int charaID)
  {
    if (LinqExtensions.IsNullOrEmpty<CharacterPreinstallSht>((IList<CharacterPreinstallSht>) this.preinstallArray))
      return (CharacterPreinstallSht) null;
    for (int index = 0; index < this.preinstallArray.Length; ++index)
    {
      CharacterPreinstallSht preinstall = this.preinstallArray[index];
      if (preinstall != null && ExcelUtility.GetShtByItemLinkID<FrameSht>(preinstall.ItemID).Character == charaID)
        return this.preinstallArray[index];
    }
    return (CharacterPreinstallSht) null;
  }

  bool IMechaInterface.GetMechaByCharacterID(int characterID, out ItemData itemData)
  {
    itemData = (ItemData) null;
    foreach (CharacterPreinstallSht preinstall in this.preinstallArray)
    {
      if (preinstall != null)
      {
        FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(preinstall.ItemID);
        if ((shtByItemLinkId != null ? (shtByItemLinkId.Character == characterID ? 1 : 0) : 0) != 0)
        {
          itemData = new ItemData()
          {
            SeqID = 0,
            ItemID = preinstall.ItemID,
            PreinstallID = preinstall.ID
          };
          return true;
        }
      }
    }
    return false;
  }

  ItemData[] IMechaInterface.GetAllMecha() => (ItemData[]) null;

  bool IMechaInterface.GetMechaData(out ItemData itemData)
  {
    itemData = (ItemData) null;
    if (LinqExtensions.IsNullOrEmpty<CharacterPreinstallSht>((IList<CharacterPreinstallSht>) this.preinstallArray))
      return false;
    itemData = new ItemData();
    itemData.SeqID = 0;
    itemData.ItemID = this.preinstallArray[0].ItemID;
    itemData.Rank = 1;
    itemData.PreinstallID = this.preinstallArray[0].ID;
    return true;
  }

  void IMechaInterface.Dispose()
  {
    this.mechaDataArray = (int[]) null;
    this.preinstallArray = (CharacterPreinstallSht[]) null;
  }
}
