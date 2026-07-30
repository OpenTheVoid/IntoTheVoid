// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EditorDynamicCollection`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using System.Text;
using TPS.Editor;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class EditorDynamicCollection<T> : DynamicCollectionBase
{
  public Dictionary<int, Dictionary<int, Dictionary<int, T>>> dataRuntimeParamsDic = new Dictionary<int, Dictionary<int, Dictionary<int, T>>>();

  public void SetLocalParams(int excelID, int hashKey, int uid, object @params)
  {
    if (!this.dataRuntimeParamsDic.ContainsKey(excelID))
    {
      this.dataRuntimeParamsDic.Add(excelID, new Dictionary<int, Dictionary<int, T>>());
      this.dataRuntimeParamsDic[excelID].Add(hashKey, new Dictionary<int, T>());
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, (T) @params);
    }
    if (!this.dataRuntimeParamsDic[excelID].ContainsKey(hashKey))
    {
      this.dataRuntimeParamsDic[excelID].Add(hashKey, new Dictionary<int, T>());
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, (T) @params);
    }
    if (!this.dataRuntimeParamsDic[excelID][hashKey].ContainsKey(uid))
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, (T) @params);
    else
      this.dataRuntimeParamsDic[excelID][hashKey][uid] = (T) @params;
  }

  public void SetLocalParams(int excelID, int hashKey, int uid, T @params)
  {
    if (!this.dataRuntimeParamsDic.ContainsKey(excelID))
    {
      this.dataRuntimeParamsDic.Add(excelID, new Dictionary<int, Dictionary<int, T>>());
      this.dataRuntimeParamsDic[excelID].Add(hashKey, new Dictionary<int, T>());
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, @params);
    }
    if (!this.dataRuntimeParamsDic[excelID].ContainsKey(hashKey))
    {
      this.dataRuntimeParamsDic[excelID].Add(hashKey, new Dictionary<int, T>());
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, @params);
    }
    if (!this.dataRuntimeParamsDic[excelID][hashKey].ContainsKey(uid))
      this.dataRuntimeParamsDic[excelID][hashKey].Add(uid, @params);
    else
      this.dataRuntimeParamsDic[excelID][hashKey][uid] = @params;
  }

  public T GetLocalParams(int excelID, int hashKey, int uid)
  {
    if (this.dataRuntimeParamsDic.ContainsKey(excelID) && this.dataRuntimeParamsDic[excelID].ContainsKey(hashKey) && this.dataRuntimeParamsDic[excelID][hashKey].ContainsKey(uid))
      return this.dataRuntimeParamsDic[excelID][hashKey][uid];
    return this.dataRuntimeParamsDic.ContainsKey(excelID) && this.dataRuntimeParamsDic[excelID].ContainsKey(hashKey) && this.dataRuntimeParamsDic[excelID][hashKey].ContainsKey(-1) ? this.dataRuntimeParamsDic[excelID][hashKey][-1] : default (T);
  }

  public T LoadLocalParams(int excelID, int hashKey)
  {
    if (this.EntityFirstID == -1)
      this.EntityFirstID = Singleton<ExcelDataLoader>.GetInstance().GetList<EntitySht>()[0].ID;
    if (this.BuffFirstID == -1)
      this.BuffFirstID = Singleton<ExcelDataLoader>.GetInstance().GetList<BuffSht>()[0].ID;
    string empty = string.Empty;
    DynamicParamsPool.LoadDynVars(ResourceManager.LoadAssetSync<VariableData>(excelID < this.EntityFirstID ? (excelID < this.BuffFirstID ? $"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{excelID}.asset" : $"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/BuffDynVar/BuffDynVar_{excelID}.asset") : $"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/EntityDynVar/EntityDynVar_{excelID}.asset"));
    return this.dataRuntimeParamsDic.ContainsKey(excelID) && this.dataRuntimeParamsDic[excelID].ContainsKey(hashKey) && this.dataRuntimeParamsDic[excelID][hashKey].ContainsKey(-1) ? this.dataRuntimeParamsDic[excelID][hashKey][-1] : default (T);
  }

  public override void Clear() => this.dataRuntimeParamsDic.Clear();

  public override string Log(int excelID, int uid)
  {
    StringBuilder stringBuilder1 = new StringBuilder();
    Dictionary<int, Dictionary<int, T>> dictionary;
    if (this.dataRuntimeParamsDic.TryGetValue(excelID, out dictionary))
    {
      if (dictionary == null || dictionary.Count == 0)
        return string.Empty;
      List<int> list = dictionary.Keys.ToList<int>();
      for (int index1 = 0; index1 < list.Count; ++index1)
      {
        int num1 = list[index1];
        string dynParamsName = DynamicParamsPool.GetDynParamsName(num1);
        T localParams = this.GetLocalParams(excelID, num1, uid);
        int index2;
        switch (localParams)
        {
          case BeUnit beUnit:
            StringBuilder stringBuilder2 = stringBuilder1;
            string str1 = dynParamsName;
            // ISSUE: variable of a boxed type
            var local = (object) localParams;
            string name = beUnit?.beObject?.name;
            if (name == null)
            {
              index2 = beUnit.ExcelID;
              name = index2.ToString();
            }
            string str2 = $"[{str1}] =  {local} BeUnit: {name}; ";
            stringBuilder2.Append(str2);
            break;
          case ElementFlag[] elementFlagArray:
            stringBuilder1.Append($"[{dynParamsName}] = ");
            for (index2 = 0; index2 < elementFlagArray.Length; ++index2)
            {
              ElementFlag elementFlag = elementFlagArray[index2];
              stringBuilder1.Append($"{elementFlag},");
            }
            break;
          case float[] numArray:
            stringBuilder1.Append($"[{dynParamsName}] = ");
            for (index2 = 0; index2 < numArray.Length; ++index2)
            {
              float num2 = numArray[index2];
              stringBuilder1.Append($"{num2},");
            }
            break;
          default:
            stringBuilder1.Append($"[{dynParamsName}] =  {localParams}; ");
            break;
        }
      }
    }
    return stringBuilder1.ToString();
  }
}
