// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RuntimeParamsPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Editor;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RuntimeParamsPool : DynamicParamsPoolBase
{
  private readonly Dictionary<System.Type, DynamicCollectionBase> s_ReferenceCollections = new Dictionary<System.Type, DynamicCollectionBase>();

  public override void Clear() => this.CleanupBattleParams();

  public void ReleaseEntityParams(int uid)
  {
    if (uid <= 0)
      return;
    lock (this.s_ReferenceCollections)
    {
      foreach (IDynamicCollectionExtended collectionExtended in this.s_ReferenceCollections.Values)
        collectionExtended?.ReleaseEntityParams(uid);
    }
  }

  public void CleanupBattleParams()
  {
    lock (this.s_ReferenceCollections)
    {
      foreach (IDynamicCollectionExtended collectionExtended in this.s_ReferenceCollections.Values)
        collectionExtended?.CleanupBattleParams();
    }
  }

  public override string GetDynParamsName(int id) => string.Empty;

  private DynamicCollection<T> GetReferenceCollection<T>()
  {
    System.Type key = typeof (T);
    DynamicCollectionBase referenceCollection = (DynamicCollectionBase) null;
    lock (this.s_ReferenceCollections)
    {
      if (!this.s_ReferenceCollections.TryGetValue(key, out referenceCollection))
      {
        referenceCollection = (DynamicCollectionBase) new DynamicCollection<T>();
        this.s_ReferenceCollections.Add(key, referenceCollection);
      }
    }
    return (DynamicCollection<T>) referenceCollection;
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

  public override void SetParams<T>(int excelID, int hashKey, int uid, T @params)
  {
    this.GetReferenceCollection<T>().SetLocalParams(excelID, hashKey, uid, (object) @params);
  }

  public override T GetParams<T>(int excelID, int hashKey, int uid)
  {
    return this.GetReferenceCollection<T>().GetParams(excelID, hashKey, uid);
  }

  public override string LogParams(int excelID, int uid) => string.Empty;
}
