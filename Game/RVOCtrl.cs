// Decompiled with JetBrains decompiler
// Type: RVOCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using Pathfinding.RVO;
using System;

#nullable disable
[Serializable]
public class RVOCtrl
{
  public float priority;
  public int maxNeighbours;
  public RVOLayer layer;
  [EnumFlag]
  public RVOLayer collidesWith;
  public float AgentTimeHorizon = 2f;
  public float ObstacleTimeHorizon = 0.5f;
}
