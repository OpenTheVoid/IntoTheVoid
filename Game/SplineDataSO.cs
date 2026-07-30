// Decompiled with JetBrains decompiler
// Type: SplineDataSO
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "splineData", menuName = "HuanMu/splinedata")]
public class SplineDataSO : SerializedScriptableObject
{
  public static string DataBasePath = "Assets/ABResources/Data/SplineData/";
  [SerializeField]
  private string _fileName = "SplineData";
  public static string DataPath = "Assets/ABResources/Data/SplineData/SplineData.asset";
  public Dictionary<int, SplineData> mSplineDataTable;
  [OdinSerialize]
  public Dictionary<int, string> mSplitSplineDataPaths;
  public static string SplitDataBasePath = "Assets/ABResources/Data/SplineData/SplitData/";

  public string FileName
  {
    get => this._fileName;
    set => this._fileName = value;
  }

  public string FullPath => $"{SplineDataSO.DataBasePath}{this._fileName}.asset";

  private void OnEnable()
  {
    if (this.mSplineDataTable == null)
      return;
    foreach (SplineData splineData in this.mSplineDataTable.Values)
      splineData?.InitializeRuntimeData();
  }

  public bool HasSplineName(string checkName)
  {
    foreach (SplineData splineData in this.mSplineDataTable.Values)
    {
      if (splineData.mName.Equals(checkName))
        return true;
    }
    return false;
  }

  public SplineData GetSpline(int id)
  {
    if (this.mSplineDataTable.ContainsKey(id))
      return this.mSplineDataTable[id];
    Debug.LogError((object) $"ID:{id} not found in SplineData");
    return (SplineData) null;
  }
}
