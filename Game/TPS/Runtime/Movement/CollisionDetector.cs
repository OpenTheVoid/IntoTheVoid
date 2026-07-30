// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.CollisionDetector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class CollisionDetector
{
  private readonly RaycastHit[] _reusableHits = new RaycastHit[10];
  private readonly int _impactLayer = 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Enemy;

  public CollisionResult DetectCollision(
    BeAIObject enemyObject,
    Vector3 direction,
    float distance,
    LayerMask layers,
    RaycastHit[] hits)
  {
    int num = enemyObject.CapsuleCastNonAlloc(direction.normalized, hits, distance, (int) layers);
    return new CollisionResult()
    {
      hasCollision = num > 0,
      hits = hits,
      hitCount = num,
      shouldStop = num > 0
    };
  }

  public CollisionResult DetectStopCollision(
    BeAIObject enemyObject,
    Vector3 direction,
    float distance,
    LayerMask layers)
  {
    int num = enemyObject.CapsuleCastNonAlloc(direction.normalized, this._reusableHits, distance, (int) layers);
    return new CollisionResult()
    {
      hasCollision = num > 0,
      hits = this._reusableHits,
      hitCount = num,
      shouldStop = false
    };
  }

  public CollisionResult DetectStuckCollision(
    BeAIObject enemyObject,
    Vector3 direction,
    float distance,
    LayerMask layers)
  {
    int num = enemyObject.CapsuleCastNonAlloc(direction.normalized, this._reusableHits, distance, (int) layers);
    return new CollisionResult()
    {
      hasCollision = num > 0,
      hits = this._reusableHits,
      hitCount = num,
      shouldStop = false
    };
  }

  public CollisionResult DetectCharacterCollision(
    BeAIObject enemyObject,
    Vector3 direction,
    float distance)
  {
    int num = enemyObject.CapsuleCastNonAlloc(direction.normalized, this._reusableHits, distance, this._impactLayer);
    return new CollisionResult()
    {
      hasCollision = num > 0,
      hits = this._reusableHits,
      hitCount = num,
      shouldStop = false
    };
  }
}
