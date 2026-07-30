// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JobSystem.SelectRaycastJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime.JobSystem;

[BurstCompile]
public struct SelectRaycastJob : IJobParallelFor
{
  [ReadOnly]
  public NativeArray<TargetJobResult> raycastResults;
  [ReadOnly]
  public float3 cameraPosition;
  [ReadOnly]
  public float3 cameraForward;
  [ReadOnly]
  public NativeArray<float> disWeightCurve;
  [ReadOnly]
  public NativeArray<float> angleWeightCurve;
  [ReadOnly]
  public float attackDistance;
  [ReadOnly]
  public float outOfRangeDistance;
  [ReadOnly]
  public float raycastMaxDistance;
  [WriteOnly]
  public NativeArray<TargetJobResult> finalResults;

  public void Execute(int index)
  {
    TargetJobResult result = this.raycastResults[index];
    if (!result.isValid || !result.beUnitIsValid || result.beUnitIsCharaCamp)
    {
      this.finalResults[index] = (result);
    }
    else
    {
      float priority1;
      result.isFollowTarget = this.SelectFollow(result, out priority1);
      result.followPriority = priority1;
      float priority2;
      result.isLockTarget = this.SelectLock(result, out priority2);
      result.lockPriority = priority2;
      float priority3;
      if (this.SelectAttack(result, out priority3))
      {
        result.isAimTarget = (double) result.distance < (double) this.attackDistance;
        result.isOutOfRangeTarget = (double) result.distance < (double) this.outOfRangeDistance;
        result.isRaycastTarget = (double) result.distance < (double) this.raycastMaxDistance;
      }
      else
      {
        result.isAimTarget = false;
        result.isOutOfRangeTarget = false;
        result.isRaycastTarget = false;
      }
      result.attackPriority = priority3;
      this.finalResults[index] = (result);
    }
  }

  private bool SelectFollow(TargetJobResult result, out float priority)
  {
    priority = 0.0f;
    if (result.layer != LayerManager.FollowArea)
      return false;
    float3 cameraPosition = this.cameraPosition;
    float3 colliderPosition = result.colliderPosition;
    float3 y = colliderPosition - cameraPosition;
    float num1 = math.distance(cameraPosition, colliderPosition);
    if ((double) num1 > (double) this.attackDistance)
      return false;
    float num2 = this.disWeightCurve[(int) ((double) num1 / (double) this.attackDistance * 1000.0)];
    float num3 = math.dot(this.cameraForward, y) / num1;
    if ((double) num3 < 0.0)
      return false;
    float num4 = this.angleWeightCurve[(int) ((double) num3 * 1000.0)];
    priority = num2 + num4;
    return true;
  }

  private bool SelectLock(TargetJobResult result, out float priority)
  {
    priority = float.MaxValue;
    if ((double) result.distance > (double) this.attackDistance || !result.hasAimLockTriggerMark)
      return false;
    priority = result.distance;
    return true;
  }

  private bool SelectAttack(TargetJobResult result, out float priority)
  {
    priority = float.MaxValue;
    if ((1 << result.layer & (int) TargetingConstants.LOCK_TARGET_LAYERS) == 0 || !result.hasHurtBox)
      return false;
    priority = result.distance;
    return true;
  }
}
