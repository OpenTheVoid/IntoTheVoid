// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.CollisionResolver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class CollisionResolver
{
  public bool ResolveStopCollision(
    CollisionResult result,
    AIMovementState state,
    MovementConfig config,
    ref Vector3 nextPos,
    ref Vector3 deltaPosPerFrame)
  {
    if (state == null || !result.hasCollision)
      return false;
    bool flag1 = ((int) config.stuckLayers & 1 << LayerManager.MovingPlatform) != 0;
    bool flag2 = ((int) config.stopLayers & 1 << LayerManager.Enemy) != 0;
    for (int index = 0; index < result.hitCount; ++index)
    {
      Collider collider = result.hits[index].collider;
      if (!((Object) collider == (Object) null))
      {
        if (flag2)
        {
          HurtBox component = collider.GetComponent<HurtBox>();
          if ((Object) component != (Object) null && state.beAIUnit != null && component.TryGetOwnerBeObject()?.beUnit == state.beAIUnit)
            continue;
        }
        if (collider.gameObject.layer != LayerManager.MovingPlatform)
          return true;
        if (!flag1)
          this.ResolveMovingPlatformCollision(collider, ref nextPos, ref deltaPosPerFrame, state);
      }
    }
    return false;
  }

  public void ResolveStuckCollision(
    CollisionResult result,
    AIMovementState state,
    MovementConfig config,
    ref Vector3 nextPos,
    ref Vector3 deltaPosPerFrame)
  {
    if (state == null || !result.hasCollision)
      return;
    bool flag = ((int) config.stuckLayers & 1 << LayerManager.Enemy) != 0;
    for (int index = 0; index < result.hitCount; ++index)
    {
      Collider collider = result.hits[index].collider;
      if (!((Object) collider == (Object) null))
      {
        if (flag)
        {
          HurtBox component = collider.GetComponent<HurtBox>();
          if ((Object) component != (Object) null && state.beAIUnit != null && component.TryGetOwnerBeObject()?.beUnit == state.beAIUnit)
            continue;
        }
        if (collider is MeshCollider meshCollider)
        {
          if (meshCollider.convex)
            nextPos = collider.ClosestPoint(nextPos);
        }
        else
          nextPos = collider.ClosestPoint(nextPos);
        if ((Object) state.beAIObject != (Object) null)
          deltaPosPerFrame = nextPos - state.beAIObject.transform.position;
        if ((double) deltaPosPerFrame.magnitude >= 0.30000001192092896)
          break;
        deltaPosPerFrame = Vector3.zero;
        break;
      }
    }
  }

  public void ResolveCharacterCollision(
    CollisionResult result,
    AIMovementState state,
    MovementConfig config,
    Vector3 nextDir,
    UltimateCharacterLocomotion locomotion)
  {
    if (!result.hasCollision || !config.ignoreCharging)
      return;
    BeAIObject beObject = state.beAIUnit.beObject;
    if ((Object) beObject?.HurtBox?.hurtCollider == (Object) null)
      return;
    for (int index = 0; index < result.hitCount; ++index)
    {
      if (!((Object) result.hits[index].collider == (Object) null) && (Object) locomotion != (Object) null)
      {
        state.hasAddIgnoredCollider = true;
        if ((Object) beObject.DatumBox?.Collider != (Object) null)
          locomotion.AddIgnoredCollider(beObject.DatumBox.Collider);
        else
          locomotion.AddIgnoredCollider(beObject.HurtBox.hurtCollider);
        locomotion.AddForce(nextDir * config.force, 0, false, true);
      }
    }
  }

  private void ResolveMovingPlatformCollision(
    Collider collider,
    ref Vector3 nextPos,
    ref Vector3 deltaPosPerFrame,
    AIMovementState state)
  {
    switch (collider)
    {
      case TerrainCollider _:
        nextPos = collider.ClosestPointOnBounds(nextPos);
        break;
      case MeshCollider meshCollider:
        if (meshCollider.convex)
        {
          nextPos = collider.ClosestPoint(nextPos);
          break;
        }
        break;
      default:
        nextPos = collider.ClosestPoint(nextPos);
        break;
    }
    deltaPosPerFrame = nextPos - state.beAIObject.transform.position;
    if ((double) deltaPosPerFrame.magnitude >= 0.30000001192092896)
      return;
    deltaPosPerFrame = Vector3.zero;
  }
}
