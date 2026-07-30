// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EditorParamsPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TPS.Editor;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EditorParamsPool : DynamicParamsPoolBase
{
  private readonly Dictionary<System.Type, DynamicCollectionBase> s_ReferenceCollections = new Dictionary<System.Type, DynamicCollectionBase>();
  public Dictionary<int, string> s_dataParamNameDic = new Dictionary<int, string>();

  public override void SetParams<T>(int excelID, int hashKey, int uid, T @params)
  {
    this.GetReferenceCollection<T>().SetLocalParams(excelID, hashKey, uid, @params);
  }

  public override T GetParams<T>(int excelID, int hashKey, int uid)
  {
    return this.GetReferenceCollection<T>().GetLocalParams(excelID, hashKey, uid);
  }

  public override string LogParams(int excelID, int uid)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append($"[动态参数] ExcelID:{excelID} ");
    List<KeyValuePair<System.Type, DynamicCollectionBase>> list;
    lock (this.s_ReferenceCollections)
      list = this.s_ReferenceCollections.ToList<KeyValuePair<System.Type, DynamicCollectionBase>>();
    foreach (KeyValuePair<System.Type, DynamicCollectionBase> keyValuePair in list)
    {
      DynamicCollectionBase dynamicCollectionBase = keyValuePair.Value;
      try
      {
        stringBuilder.Append(dynamicCollectionBase.Log(excelID, uid));
      }
      catch (Exception ex)
      {
        stringBuilder.Append($"[日志记录异常: {ex.Message}] ");
      }
    }
    return stringBuilder.ToString();
  }

  public override void Clear()
  {
    this.s_dataParamNameDic.Clear();
    lock (this.s_ReferenceCollections)
    {
      foreach (KeyValuePair<System.Type, DynamicCollectionBase> referenceCollection in this.s_ReferenceCollections)
        referenceCollection.Value.Clear();
      this.s_ReferenceCollections.Clear();
    }
  }

  public override string GetDynParamsName(int id)
  {
    return this.s_dataParamNameDic.ContainsKey(id) ? this.s_dataParamNameDic[id] : "Miss";
  }

  public override void LoadDynVars(VariableData varData)
  {
    int dataId = varData.DataID;
    if (dataId == 0)
      return;
    foreach (KeyValuePair<int, object> pair in varData.ParamsDict)
    {
      if (pair.Value != null)
        this.InitStaticParams(pair.Value.GetType(), dataId, pair);
    }
    foreach (KeyValuePair<int, SharedVarEditorInfo> keyValuePair in varData.ParamsInfoDict)
    {
      SharedVarEditorInfo sharedVarEditorInfo = keyValuePair.Value;
      this.s_dataParamNameDic[sharedVarEditorInfo.ParamKey] = sharedVarEditorInfo.ParamName;
    }
  }

  private void InitStaticParams(System.Type referenceType, int excelID, KeyValuePair<int, object> pair)
  {
    if (referenceType == typeof (int))
      this.GetReferenceCollection<int>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (float))
      this.GetReferenceCollection<float>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (BeUnit))
      this.GetReferenceCollection<BeUnit>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (List<BeUnit>))
      this.GetReferenceCollection<List<BeUnit>>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (bool))
      this.GetReferenceCollection<bool>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (string))
      this.GetReferenceCollection<string>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (Vector2))
      this.GetReferenceCollection<Vector2>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (Vector3))
      this.GetReferenceCollection<Vector3>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (GameObject))
      this.GetReferenceCollection<GameObject>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (List<GameObject>))
      this.GetReferenceCollection<List<GameObject>>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (object))
      this.GetReferenceCollection<object>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (BaseUnit))
      this.GetReferenceCollection<BaseUnit>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (UnityEngine.Object))
      this.GetReferenceCollection<UnityEngine.Object>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (SharedPFloat[]))
      this.GetReferenceCollection<SharedPFloat[]>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (ElementFlag[]))
      this.GetReferenceCollection<ElementFlag[]>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (List<SharedPFloat>))
      this.GetReferenceCollection<List<SharedPFloat>>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (List<ElementFlag>))
      this.GetReferenceCollection<List<ElementFlag>>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else if (referenceType == typeof (float[]))
      this.GetReferenceCollection<float[]>().SetLocalParams(excelID, pair.Key, -1, pair.Value);
    else
      Debug.LogError((object) $"未实装类型{referenceType}");
  }

  private EditorDynamicCollection<T> GetReferenceCollection<T>()
  {
    System.Type key = typeof (T);
    DynamicCollectionBase referenceCollection = (DynamicCollectionBase) null;
    lock (this.s_ReferenceCollections)
    {
      if (!this.s_ReferenceCollections.TryGetValue(key, out referenceCollection))
      {
        referenceCollection = (DynamicCollectionBase) new EditorDynamicCollection<T>();
        this.s_ReferenceCollections.Add(key, referenceCollection);
      }
    }
    return (EditorDynamicCollection<T>) referenceCollection;
  }
}
