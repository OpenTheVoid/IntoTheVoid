// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventModifyEntityVal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventModifyEntityVal : IGameEvent
{
  private AllValueSht valSht;
  private Dictionary<int, float> valDict;
  private Dictionary<int, Dictionary<int, float>> changeDict;

  public override string GameEventTag => "GameEventAddModifyEntityVal";

  public override void Init(BaseUnit baseUnit)
  {
    if (!(baseUnit is EntityUnit))
      return;
    this.target = baseUnit;
    this.valSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(baseUnit.ExcelID);
    if (this.valSht == null)
    {
      LogManager.LogError($"dont find allvaluSht id={baseUnit.ExcelID}");
    }
    else
    {
      this.InitData();
      Opsive.Shared.Events.EventHandler.RegisterEvent<Operation, int, int, float>((object) baseUnit, "GameEventAddModifyEntityVal", new Action<Operation, int, int, float>(this.ModifyValEvent));
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) baseUnit, "GameEventRmvModifyEntityVal", new Action<int, int>(this.RmvModifyValEvent));
    }
  }

  private void InitData()
  {
    this.changeDict = new Dictionary<int, Dictionary<int, float>>();
    this.valDict = new Dictionary<int, float>()
    {
      [1] = this.valSht.Val_1,
      [2] = this.valSht.Val_2,
      [3] = this.valSht.Val_3,
      [4] = this.valSht.Val_4,
      [5] = this.valSht.Val_5,
      [6] = this.valSht.Val_6,
      [7] = this.valSht.Val_7,
      [8] = this.valSht.Val_8,
      [9] = this.valSht.Val_9,
      [10] = this.valSht.Val_10,
      [11] = this.valSht.Val_11,
      [12] = this.valSht.Val_12,
      [13] = this.valSht.Val_13,
      [14] = this.valSht.Val_14,
      [15] = this.valSht.Val_15
    };
  }

  public override void UnInit()
  {
    this.changeDict?.Clear();
    this.valDict?.Clear();
    if (this.target == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Operation, int, int, float>((object) this.target, "GameEventAddModifyEntityVal", new Action<Operation, int, int, float>(this.ModifyValEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.target, "GameEventRmvModifyEntityVal", new Action<int, int>(this.RmvModifyValEvent));
  }

  private void RmvModifyValEvent(int uid, int valIndex)
  {
    float num1;
    Dictionary<int, float> dictionary;
    float num2;
    if (!this.valDict.TryGetValue(valIndex, out num1) || !this.changeDict.TryGetValue(uid, out dictionary) || !dictionary.TryGetValue(valIndex, out num2))
      return;
    float num3 = num1 - num2;
    this.valDict[valIndex] = num3;
  }

  private void ModifyValEvent(Operation operation, int uid, int valIndex, float operaNum)
  {
    float num1;
    if (this.valDict != null && this.valDict.TryGetValue(valIndex, out num1))
    {
      float num2 = num1;
      switch (operation)
      {
        case Operation.Multi:
          num1 *= operaNum;
          break;
        case Operation.Add:
          num1 += operaNum;
          break;
        case Operation.AddMulti:
          num1 *= num1 + operaNum;
          break;
        default:
          LogManager.LogError($"实体更改val ,没有操作行为={operation}的操作");
          break;
      }
      float num3 = num1 - num2;
      Dictionary<int, float> dictionary;
      if (this.changeDict.TryGetValue(uid, out dictionary))
        dictionary[valIndex] = num3;
      else
        this.changeDict[uid] = new Dictionary<int, float>()
        {
          {
            valIndex,
            num3
          }
        };
      this.valDict[valIndex] = num1;
    }
    else
    {
      // ISSUE: variable of a boxed type
      var local1 = (ValueType) valIndex;
      Dictionary<int, float> valDict = this.valDict;
      // ISSUE: explicit non-virtual call
      // ISSUE: variable of a boxed type
      var local2 = (ValueType) (valDict != null ? (valDict.Count) : -1);
      LogManager.LogError($"没有发现valIndex={local1}的val 数据，valDict Count={local2}");
    }
  }

  public bool GetVal(int valIndex, out float result)
  {
    result = 0.0f;
    Dictionary<int, float> valDict1 = this.valDict;
    // ISSUE: explicit non-virtual call
    if ((valDict1 != null ? ((valDict1.TryGetValue(valIndex, out result)) ? 1 : 0) : 0) != 0)
      return true;
    // ISSUE: variable of a boxed type
    var local1 = (ValueType) valIndex;
    Dictionary<int, float> valDict2 = this.valDict;
    // ISSUE: explicit non-virtual call
    // ISSUE: variable of a boxed type
    var local2 = (ValueType) (valDict2 != null ? (valDict2.Count) : -1);
    LogManager.LogError($"没有发现valIndex={local1}的val 数据，valDict Count={local2}");
    return false;
  }

  public float GetVal(int valIndex)
  {
    float val = 0.0f;
    Dictionary<int, float> valDict1 = this.valDict;
    // ISSUE: explicit non-virtual call
    if ((valDict1 != null ? ((valDict1.TryGetValue(valIndex, out val)) ? 1 : 0) : 0) != 0)
      return val;
    // ISSUE: variable of a boxed type
    var local1 = (ValueType) valIndex;
    Dictionary<int, float> valDict2 = this.valDict;
    // ISSUE: explicit non-virtual call
    // ISSUE: variable of a boxed type
    var local2 = (ValueType) (valDict2 != null ? (valDict2.Count) : -1);
    LogManager.LogError($"没有发现valIndex={local1}的val 数据，valDict Count={local2}");
    return val;
  }
}
