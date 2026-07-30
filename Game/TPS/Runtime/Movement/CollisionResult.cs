// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.CollisionResult
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public struct CollisionResult
{
  public bool hasCollision;
  public RaycastHit[] hits;
  public int hitCount;
  public Vector3 resolvedPosition;
  public bool shouldStop;
}
