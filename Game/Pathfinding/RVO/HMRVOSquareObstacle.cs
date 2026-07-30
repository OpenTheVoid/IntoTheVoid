// Decompiled with JetBrains decompiler
// Type: Pathfinding.RVO.HMRVOSquareObstacle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Pathfinding.RVO;

public class HMRVOSquareObstacle : RVOSquareObstacle
{
  [Header("距离计算偏差值")]
  [SerializeField]
  private float distanceOffset;

  public float DisOffset => this.distanceOffset;
}
