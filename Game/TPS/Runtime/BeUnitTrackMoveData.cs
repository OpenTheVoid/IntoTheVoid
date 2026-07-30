// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitTrackMoveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeUnitTrackMoveData : MonoBehaviour
{
  public Dictionary<int, List<Vector3>> PointGroups;
  public List<Vector3> PointGroup0;
  public List<Vector3> PointGroup1;
  public List<Vector3> PointGroup2;
  public List<Vector3> PointGroup3;

  public void Start()
  {
    this.PointGroups = new Dictionary<int, List<Vector3>>();
    this.PointGroups.Add(0, this.PointGroup0);
    this.PointGroups.Add(1, this.PointGroup1);
    this.PointGroups.Add(2, this.PointGroup2);
    this.PointGroups.Add(3, this.PointGroup3);
  }
}
