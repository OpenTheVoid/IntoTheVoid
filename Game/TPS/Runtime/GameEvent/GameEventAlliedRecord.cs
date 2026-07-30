// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAlliedRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;



#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventAlliedRecord : IGameEvent
{
  private AlliedUnit _alliedUnit;

  public override string GameEventTag => nameof (GameEventAlliedRecord);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._alliedUnit = baseUnit as AlliedUnit;
    if (this._alliedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this._alliedUnit, "OnHitOtherAfter", new Action<DamageProcessInfo>(this.OnHitOtherRecord));
  }

  public override void UnInit()
  {
    if (this._alliedUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this._alliedUnit, "OnHitOtherAfter", new Action<DamageProcessInfo>(this.OnHitOtherRecord));
  }

  private void OnHitOtherRecord(DamageProcessInfo damageProcessInfo)
  {
    int damage = (int) damageProcessInfo.damage;
    if (damage < 0)
    {
      LogManager.LogError($"GameEventAlliedRecord OnHitOtherRecord:随从造成的伤害 造成了负数的伤害{damage}");
    }
    else
    {
      string stringRecord = this.GetStringRecord("行为统计", "string_随从造成的伤害");
      string str = damage.ToString();
      GameRecordManager.SaveRecord("行为统计", "string_随从造成的伤害", Utility.Add(stringRecord.ToCharArray(), str.ToCharArray()));
    }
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
