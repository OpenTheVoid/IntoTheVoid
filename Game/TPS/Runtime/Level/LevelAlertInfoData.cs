// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelAlertInfoData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Event;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelAlertInfoData
{
  private Dictionary<BuffType, List<int>> buffDictionary;
  private bool isInitialized;

  public List<int> alertBuffList { get; private set; }

  public List<int> alertModList { get; private set; }

  public void Init(int levelID, List<int> alertBuffs = null, List<int> alertMods = null)
  {
    if (this.isInitialized)
      return;
    try
    {
      this.alertBuffList = alertBuffs;
      this.alertModList = alertMods;
      List<int> alertBuffList = this.alertBuffList;
      // ISSUE: explicit non-virtual call
      if ((alertBuffList != null ? ((alertBuffList.Count) <= 0 ? 1 : 0) : 0) != 0)
      {
        List<int> alertModList = this.alertModList;
        // ISSUE: explicit non-virtual call
        if ((alertModList != null ? ((alertModList.Count) <= 0 ? 1 : 0) : 0) != 0)
          return;
      }
      this.isInitialized = true;
      this.InitializeBuffDictionary();
      this.InitialModDictionary();
      this.SubscribeToEvents();
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Failed to initialize LevelAlertInfoData for level {levelID}: {ex.Message}");
      this.Dispose();
    }
  }

  public bool GetCharacterAlertMods(int frameItemID, int weaponItemID, ref List<int> result)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.alertModList))
      return false;
    if (result == null)
      result = new List<int>();
    foreach (int alertMod in this.alertModList)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(alertMod);
      if (modSht == null)
      {
        LogManager.LogError($"Cannot find ModSht for ID: {alertMod}");
      }
      else
      {
        int[] itemId = modSht.ItemID;
        if (((IEnumerable<int>) itemId).Contains<int>(frameItemID) || ((IEnumerable<int>) itemId).Contains<int>(weaponItemID))
          result.Add(alertMod);
      }
    }
    return result.Count > 0;
  }

  private void InitialModDictionary()
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.alertModList))
      return;
    Singleton<LevelManager>.instance.levelModData.AddAlertMods(this.alertModList);
  }

  private void InitializeBuffDictionary()
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.alertBuffList))
      return;
    this.buffDictionary = new Dictionary<BuffType, List<int>>();
    foreach (int alertBuff in this.alertBuffList)
    {
      BuffSht buffSht = Singleton<ExcelDataLoader>.instance?.Get<BuffSht>(alertBuff);
      if (buffSht != null)
      {
        List<int> intList;
        if (!this.buffDictionary.TryGetValue(buffSht.BuffType, out intList))
        {
          intList = new List<int>();
          this.buffDictionary[buffSht.BuffType] = intList;
        }
        intList.Add(alertBuff);
      }
    }
  }

  private void SubscribeToEvents()
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.alertBuffList) || !((UnityEngine.Object) GameEntry.Event != (UnityEngine.Object) null) || GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess)))
      return;
    GameEntry.Event.Subscribe(ShowEntitySuccessEventArgs.EventId, new System.EventHandler<GameEventArgs>(this.ShowEntitySuccess));
  }

  private void ShowEntitySuccess(object sender, GameEventArgs e)
  {
    if (!(e is ShowEntitySuccessEventArgs successEventArgs) || !this.isInitialized)
      return;
    if (!(successEventArgs.UserData is BeUnit userData))
      return;
    try
    {
      switch (userData)
      {
        case CharacterUnit unit1:
          this.ApplyBuffsToUnit((BeUnit) unit1, BuffType.Debuff);
          break;
        case EnemyUnit unit2:
          if (unit2.ExcelID == EnvironmentManager.EnvironmentExcelID)
            break;
          this.ApplyBuffsToUnit((BeUnit) unit2, BuffType.Enemy);
          break;
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Failed to apply buffs to unit {userData?.UID}: {ex.Message}");
    }
  }

  private void ApplyBuffsToUnit(BeUnit unit, BuffType buffType)
  {
    List<int> intList;
    // ISSUE: explicit non-virtual call
    if (unit == null || this.buffDictionary == null || !this.buffDictionary.TryGetValue(buffType, out intList) || intList == null || (intList.Count) <= 0)
      return;
    foreach (int buffID in intList)
      Singleton<BuffManager>.instance?.AddBuff((IBuffTarget) unit, buffID);
  }

  public void Dispose()
  {
    try
    {
      if (GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess)))
        GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.ShowEntitySuccess));
      this.alertBuffList?.Clear();
      this.alertBuffList = (List<int>) null;
      this.alertModList?.Clear();
      this.alertModList = (List<int>) null;
      if (this.buffDictionary != null)
      {
        foreach (List<int> intList in this.buffDictionary.Values)
          intList?.Clear();
        this.buffDictionary.Clear();
        this.buffDictionary = (Dictionary<BuffType, List<int>>) null;
      }
      this.isInitialized = false;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error during LevelAlertInfoData disposal: " + ex.Message);
    }
  }
}
