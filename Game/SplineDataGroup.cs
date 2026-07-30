// Decompiled with JetBrains decompiler
// Type: SplineDataGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "splineDataRef", menuName = "HuanMu/SplineData2")]
public class SplineDataGroup : SerializedScriptableObject
{
  [OdinSerialize]
  public Dictionary<int, string> mSplitSplineDataPaths;
  public static string DataBasePath = "Assets/ABResources/Data/SplineData/";

  private void OnEnable()
  {
    if (this.mSplitSplineDataPaths != null)
      return;
    this.mSplitSplineDataPaths = new Dictionary<int, string>();
  }

  public string GetSplineDataPath(int splineId)
  {
    string str;
    return this.mSplitSplineDataPaths != null && this.mSplitSplineDataPaths.TryGetValue(splineId, out str) ? str : (string) null;
  }
}
