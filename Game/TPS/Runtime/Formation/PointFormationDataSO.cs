// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Formation.PointFormationDataSO
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Formation;

[CreateAssetMenu(fileName = "FormationData", menuName = "HuanMu/FormationData")]
public class PointFormationDataSO : SerializedScriptableObject
{
  public Dictionary<int, PointFormationData> FormationsMap;
}
