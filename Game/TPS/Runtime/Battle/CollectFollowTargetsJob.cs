// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CollectFollowTargetsJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Battle;

[BurstCompile]
public struct CollectFollowTargetsJob : IJobParallelForTransform
{
  [WriteOnly]
  public NativeArray<float3> positions;
  [WriteOnly]
  public NativeArray<quaternion> rotations;

  public void Execute(int index, TransformAccess transform)
  {
    if (index >= this.positions.Length)
      return;
    this.positions[index] = (float3) transform.position;
    this.rotations[index] = (quaternion) transform.rotation;
  }
}
