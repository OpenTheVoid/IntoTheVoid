// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaCreateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct ParabolaCreateJob : IJobParallelFor
{
  [ReadOnly]
  public NativeArray<ParabolaCreateData> parabolaCreateDatas;
  [WriteOnly]
  public NativeArray<ParabolaData> parabolaDatas;

  public void Execute(int index)
  {
    ParabolaCreateData parabolaCreateData = this.parabolaCreateDatas[index];
    float gravity = parabolaCreateData.fireIgnoreGravity == (byte) 1 ? 0.0f : parabolaCreateData.gravity;
    float3 startPosition = (float3) parabolaCreateData.startPosition;
    float3 endPosition = (float3) parabolaCreateData.endPosition;
    float3 x = (float3) ((double) parabolaCreateData.baseSpeed == 0.0 ? Parabola.JobSafe_ParabolaVelocityCalc((Vector3) startPosition, (Vector3) endPosition, parabolaCreateData.initialAngle, gravity) : Parabola.JobSafe_ParabolaVelocityCalc((Vector3) startPosition, (Vector3) endPosition, parabolaCreateData.initialAngle, gravity, parabolaCreateData.baseSpeed));
    if (parabolaCreateData.FixedSpeed == (byte) 1)
      x = math.normalize((float3) Parabola.JobSafe_ParabolaFixVelocityCalc((Vector3) startPosition, (Vector3) endPosition, parabolaCreateData.StartVelocity, gravity)) * parabolaCreateData.StartVelocity;
    else if (parabolaCreateData.SetStartVelocity == (byte) 1 && (double) math.length(x) > (double) parabolaCreateData.StartVelocity)
      x = math.normalize(x) * parabolaCreateData.StartVelocity;
    float3 float3 = x * parabolaCreateData.BaseSpeedMult;
    this.parabolaDatas[index] = (new ParabolaData()
    {
      uid = parabolaCreateData.uid,
      velocity = (Vector3) float3,
      gravity = -gravity,
      speedMulti = parabolaCreateData.speedMulti,
      lookAtMoveDir = parabolaCreateData.lookAtMoveDir,
      IsReflect = parabolaCreateData.IsReflect,
      ReflectDamp = parabolaCreateData.ReflectDamp,
      impactLayers = parabolaCreateData.impactLayers,
      radius = parabolaCreateData.radius,
      stopVelocity = parabolaCreateData.stopVelocity,
      windDirection = parabolaCreateData.windDirection,
      baseSpeed = parabolaCreateData.baseSpeed,
      applyWind = parabolaCreateData.applyWind
    });
  }
}
