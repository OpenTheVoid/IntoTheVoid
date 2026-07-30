// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HurtBoxUpdateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Battle;

[BurstCompile]
public struct HurtBoxUpdateJob : IJobParallelForTransform
{
  [ReadOnly]
  public NativeArray<HurtBoxFollowData> followData;
  [ReadOnly]
  public NativeArray<float3> targetPositions;
  [ReadOnly]
  public NativeArray<quaternion> targetRotations;

  public void Execute(int index, TransformAccess transform)
  {
    if (index >= this.followData.Length || !this.followData[index].isActive)
      return;
    int followTransformIndex = this.followData[index].followTransformIndex;
    if (followTransformIndex < 0 || followTransformIndex >= this.targetPositions.Length)
      return;
    transform.position = (Vector3) this.targetPositions[followTransformIndex];
    transform.rotation = (Quaternion) this.targetRotations[followTransformIndex];
  }
}
