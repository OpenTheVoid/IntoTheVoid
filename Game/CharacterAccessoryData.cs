// Decompiled with JetBrains decompiler
// Type: CharacterAccessoryData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPSData;
using UnityEngine;

#nullable disable
public class CharacterAccessoryData
{
  private CharacterUnit beUnit;
  public Dictionary<int, FrameAccessorySht> accessoryDict;

  private CharacterObject characterObject => this.beUnit?.beObject;

  public FrameCommonAccessorySht cloakFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht helmetFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht tailFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht circletFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht afterimageFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht suspensionFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht phantomFrameCommonAccessorySht { get; private set; }

  public FrameCommonAccessorySht wingFrameCommonAccessorySht { get; private set; }

  private CharacterAccessoryObjectCtrl characterAccessoryCtrl { get; set; }

  public CharacterAccessoryData(CharacterUnit characterUnit) => this.beUnit = characterUnit;

  public bool ResetCharacterAccessoryCtrl()
  {
    if (this.characterAccessoryCtrl != null)
      return false;
    this.characterAccessoryCtrl = new CharacterAccessoryObjectCtrl(this.characterObject);
    this.characterAccessoryCtrl.SetAccessoryPrefab();
    return true;
  }

  public void InitAccessory()
  {
    if (this.beUnit?.characterSht == null || this.beUnit.characterSht.ID == Singleton<TeamManager>.instance.MechaID)
    {
      this.accessoryDict = (Dictionary<int, FrameAccessorySht>) null;
    }
    else
    {
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.beUnit);
      if (itemDataByCharacter == null)
      {
        LogManager.LogError($"Bug !! Dont Find ItemData by CharacterID={this.beUnit.characterSht.ID}");
      }
      else
      {
        if (this.beUnit is PlayerUnit)
        {
          this.accessoryDict = new Dictionary<int, FrameAccessorySht>();
          if (itemDataByCharacter.Accessory != null)
          {
            foreach (KeyValuePair<int, int> keyValuePair in itemDataByCharacter.Accessory)
            {
              FrameAccessorySht frameAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(keyValuePair.Value);
              if (frameAccessorySht != null)
                this.accessoryDict[keyValuePair.Key] = frameAccessorySht;
            }
          }
        }
        else
        {
          FriendCampUnitType characterFriendCampType = itemDataByCharacter.ItemDataToCharacterFriendCampType();
          this.accessoryDict = Singleton<FriendlyUnitAttributeService>.instance.GetUnitAccessoryData(itemDataByCharacter, characterFriendCampType);
        }
        this.InitAllAccessory(itemDataByCharacter);
      }
    }
  }

  public void InitAllAccessory(ItemData itemData)
  {
    this.InitCloakAndTail(itemData);
    this.InitWing(itemData);
    this.InitHelmet(itemData);
    this.InitCirclet(itemData);
    this.InitAfterimage(itemData);
    this.InitSuspension(itemData);
    this.InitPhantom(itemData);
  }

  protected virtual void InitCloakAndTail(ItemData itemData)
  {
    this.cloakFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.tailFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory1 = itemData.GetNetWorkAccessory(CommonAccessoryType.Cloak);
      if (netWorkAccessory1.AccessoryID != 0)
      {
        this.cloakFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory1.AccessoryID);
      }
      else
      {
        NetworkAccessoryData netWorkAccessory2 = itemData.GetNetWorkAccessory(CommonAccessoryType.Tail);
        if (netWorkAccessory2.AccessoryID == 0)
          return;
        this.tailFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory2.AccessoryID);
      }
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      FrameCommonAccessorySht commonAccSht1 = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Cloak, itemData, characterFriendCampType);
      if (commonAccSht1 != null)
      {
        this.cloakFrameCommonAccessorySht = commonAccSht1;
      }
      else
      {
        FrameCommonAccessorySht commonAccSht2 = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Tail, itemData, characterFriendCampType);
        if (commonAccSht2 == null)
          return;
        this.tailFrameCommonAccessorySht = commonAccSht2;
      }
    }
  }

  protected virtual void InitHelmet(ItemData itemData)
  {
    this.helmetFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Helmet);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.helmetFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.helmetFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Helmet, itemData, characterFriendCampType);
    }
  }

  protected virtual void InitCirclet(ItemData itemData)
  {
    this.circletFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Circlet);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.circletFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.circletFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Circlet, itemData, characterFriendCampType);
    }
  }

  protected virtual void InitAfterimage(ItemData itemData)
  {
    this.afterimageFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Afterimage);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.afterimageFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.afterimageFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Afterimage, itemData, characterFriendCampType);
    }
  }

  protected virtual void InitSuspension(ItemData itemData)
  {
    this.suspensionFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Suspension);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.suspensionFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.suspensionFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Suspension, itemData, characterFriendCampType);
    }
  }

  protected virtual void InitPhantom(ItemData itemData)
  {
    this.phantomFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Phantom);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.phantomFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.phantomFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Phantom, itemData, characterFriendCampType);
    }
  }

  protected virtual void InitWing(ItemData itemData)
  {
    this.wingFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    if (this.beUnit.IsNetworkedPlayer())
    {
      NetworkAccessoryData netWorkAccessory = itemData.GetNetWorkAccessory(CommonAccessoryType.Wing);
      if (netWorkAccessory.AccessoryID == 0)
        return;
      this.wingFrameCommonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(netWorkAccessory.AccessoryID);
    }
    else
    {
      FriendCampUnitType characterFriendCampType = itemData.ItemDataToCharacterFriendCampType();
      this.wingFrameCommonAccessorySht = Singleton<FriendlyUnitAttributeService>.instance.GetCommonAccSht(CommonAccessoryType.Wing, itemData, characterFriendCampType);
    }
  }

  public void ReplaceAccessoryModel(Dictionary<int, int> accDict)
  {
    if (this.accessoryDict == null || this.accessoryDict.Count <= 0)
      return;
    if (this.accessoryDict == null)
      this.accessoryDict = new Dictionary<int, FrameAccessorySht>();
    foreach (KeyValuePair<int, int> keyValuePair in accDict)
    {
      FrameAccessorySht frameAccessorySht1;
      if (!this.accessoryDict.TryGetValue(keyValuePair.Key, out frameAccessorySht1) || frameAccessorySht1 == null || frameAccessorySht1.ID != keyValuePair.Value)
      {
        FrameAccessorySht frameAccessorySht2 = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(keyValuePair.Value);
        if (frameAccessorySht2 != null)
        {
          Singleton<CharacterManager>.instance.ChangeCharacterAccessoryByOrder(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), keyValuePair.Value, keyValuePair.Key, (Action<Transform>) null);
          this.accessoryDict[keyValuePair.Key] = frameAccessorySht2;
          if (frameAccessorySht1 != null && frameAccessorySht1.AccessoryBUFF > 0)
            Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) this.beUnit, frameAccessorySht1.AccessoryBUFF);
          if (frameAccessorySht2.AccessoryBUFF > 0)
            Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this.beUnit, frameAccessorySht2.AccessoryBUFF);
        }
      }
    }
  }

  public void ReplaceNetWorkCommonAccessoryModel()
  {
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.beUnit);
    if (itemDataByCharacter == null)
      return;
    Dictionary<int, int> accDict = new Dictionary<int, int>();
    CommonAccessoryType[] values = (CommonAccessoryType[]) Enum.GetValues(typeof (CommonAccessoryType));
    int index = 0;
    for (int length = values.Length; index < length; ++index)
    {
      CommonAccessoryType commonAccessoryType = values[index];
      switch (commonAccessoryType)
      {
        case CommonAccessoryType.Null:
        case CommonAccessoryType.MaxCount:
          continue;
        default:
          NetworkAccessoryData netWorkAccessory = itemDataByCharacter.GetNetWorkAccessory(commonAccessoryType);
          if (netWorkAccessory.AccessoryID != 0)
          {
            accDict.Add((int) commonAccessoryType, netWorkAccessory.AccessoryID);
            continue;
          }
          this.RmvCommonAccessoryModel(commonAccessoryType);
          continue;
      }
    }
    this.ReplaceCommonAccessoryModel(accDict);
    foreach (int key in accDict.Keys)
    {
      AccessoryType accType = AccessoryType.Cloak;
      switch (key)
      {
        case 1:
          accType = AccessoryType.Cloak;
          break;
        case 2:
          accType = AccessoryType.Tail;
          break;
        case 3:
          accType = AccessoryType.Helmet;
          break;
        case 4:
          accType = AccessoryType.Circlet;
          break;
        case 5:
          accType = AccessoryType.Afterimage;
          break;
        case 6:
          accType = AccessoryType.Suspension;
          break;
        case 7:
          accType = AccessoryType.Phantom;
          break;
        case 8:
          accType = AccessoryType.Wing;
          break;
      }
      this.characterAccessoryCtrl?.ResetCommonAccColor(accType);
    }
  }

  public void ReplaceCommonAccessoryModel(Dictionary<int, int> accDict)
  {
    foreach (KeyValuePair<int, int> keyValuePair in accDict)
    {
      FrameCommonAccessorySht newAccSht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(keyValuePair.Value);
      if (newAccSht != null)
      {
        if (newAccSht.CommonAccessoryType == CommonAccessoryType.Helmet)
        {
          if (this.helmetFrameCommonAccessorySht == null || this.helmetFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.helmetFrameCommonAccessorySht, newAccSht);
            this.helmetFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeHelmet();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Circlet)
        {
          if (this.circletFrameCommonAccessorySht == null || this.circletFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.circletFrameCommonAccessorySht, newAccSht);
            this.circletFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeCirclet();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Afterimage)
        {
          if (this.afterimageFrameCommonAccessorySht == null || this.afterimageFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.afterimageFrameCommonAccessorySht, newAccSht);
            this.afterimageFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeAfterimage();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Tail)
        {
          if (this.tailFrameCommonAccessorySht == null || this.tailFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.tailFrameCommonAccessorySht, newAccSht);
            this.tailFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeTail();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Cloak)
        {
          if (this.cloakFrameCommonAccessorySht == null || this.cloakFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.cloakFrameCommonAccessorySht, newAccSht);
            this.cloakFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeCloak();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Wing)
        {
          if (this.wingFrameCommonAccessorySht == null || this.wingFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.wingFrameCommonAccessorySht, newAccSht);
            this.wingFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangeWing();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Phantom)
        {
          if (this.phantomFrameCommonAccessorySht == null || this.phantomFrameCommonAccessorySht.ID != keyValuePair.Value)
          {
            this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.phantomFrameCommonAccessorySht, newAccSht);
            this.phantomFrameCommonAccessorySht = newAccSht;
            this.characterAccessoryCtrl?.ChangePhantom();
            this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
          }
        }
        else if (newAccSht.CommonAccessoryType == CommonAccessoryType.Suspension && (this.suspensionFrameCommonAccessorySht == null || this.suspensionFrameCommonAccessorySht.ID != keyValuePair.Value))
        {
          this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.suspensionFrameCommonAccessorySht, newAccSht);
          this.suspensionFrameCommonAccessorySht = newAccSht;
          this.characterAccessoryCtrl?.ChangeSuspension();
          this.RemConflictCommonAcc(newAccSht.CommonAccessoryType);
        }
      }
    }
  }

  private void RemConflictCommonAcc(CommonAccessoryType commonAccessoryType)
  {
    if (commonAccessoryType == CommonAccessoryType.Tail)
    {
      this.RmvCommonAccessoryModel(CommonAccessoryType.Cloak);
    }
    else
    {
      if (commonAccessoryType != CommonAccessoryType.Cloak)
        return;
      this.RmvCommonAccessoryModel(CommonAccessoryType.Tail);
    }
  }

  public void RmvCommonAccessoryModel(CommonAccessoryType commonAccessoryType)
  {
    switch (commonAccessoryType)
    {
      case CommonAccessoryType.Cloak:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.cloakFrameCommonAccessorySht);
        this.cloakFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvCloak();
        break;
      case CommonAccessoryType.Tail:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.tailFrameCommonAccessorySht);
        this.tailFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvTail();
        break;
      case CommonAccessoryType.Helmet:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.helmetFrameCommonAccessorySht);
        this.helmetFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvHelmet();
        break;
      case CommonAccessoryType.Circlet:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.circletFrameCommonAccessorySht);
        this.circletFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvCirclet();
        break;
      case CommonAccessoryType.Afterimage:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.afterimageFrameCommonAccessorySht);
        this.afterimageFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvAfterimage();
        break;
      case CommonAccessoryType.Suspension:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.suspensionFrameCommonAccessorySht);
        this.suspensionFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvSuspension();
        break;
      case CommonAccessoryType.Phantom:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.phantomFrameCommonAccessorySht);
        this.phantomFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvPhantom();
        break;
      case CommonAccessoryType.Wing:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.wingFrameCommonAccessorySht);
        this.wingFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvWing();
        break;
    }
  }

  public void RmvCommonAccessoryModelByArea(int area)
  {
    switch (area)
    {
      case 9:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.cloakFrameCommonAccessorySht);
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.tailFrameCommonAccessorySht);
        this.cloakFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvCloak();
        this.tailFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvTail();
        break;
      case 10:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.helmetFrameCommonAccessorySht);
        this.helmetFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvHelmet();
        break;
      case 11:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.circletFrameCommonAccessorySht);
        this.circletFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvCirclet();
        break;
      case 12:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.afterimageFrameCommonAccessorySht);
        this.afterimageFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvAfterimage();
        break;
      case 13:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.suspensionFrameCommonAccessorySht);
        this.suspensionFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvSuspension();
        break;
      case 14:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.phantomFrameCommonAccessorySht);
        this.phantomFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvPhantom();
        break;
      case 15:
        this.characterAccessoryCtrl?.BeforeChangeCommonAcc(this.wingFrameCommonAccessorySht);
        this.wingFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
        this.characterAccessoryCtrl?.RmvWing();
        break;
      default:
        LogManager.LogError($"Cant Find Area Obj AreaIndex={area}");
        break;
    }
  }

  public void ResetAccessoryFrameColor() => this.characterAccessoryCtrl?.ResetFrameColor();

  public void ResetCommonAccColor(AccessoryType accessoryType)
  {
    this.characterAccessoryCtrl?.ResetCommonAccColor(accessoryType);
  }

  public void Release()
  {
    this.accessoryDict?.Clear();
    this.cloakFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.helmetFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.tailFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.circletFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.afterimageFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.suspensionFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.phantomFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
    this.wingFrameCommonAccessorySht = (FrameCommonAccessorySht) null;
  }

  public void DisposeAccessoryCtrl()
  {
    try
    {
      this.characterAccessoryCtrl?.Dispose();
    }
    catch (Exception ex)
    {
      LogManager.LogError("[DisposeAccessoryCtrl] =>" + ex.Message);
    }
    finally
    {
      this.characterAccessoryCtrl = (CharacterAccessoryObjectCtrl) null;
    }
  }
}
