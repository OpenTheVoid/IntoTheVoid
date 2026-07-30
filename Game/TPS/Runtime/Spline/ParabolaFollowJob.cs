// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.ParabolaFollowJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

[BurstCompile]
public struct ParabolaFollowJob : IJobParallelForTransform
{
  public float deltaTime;
  public float timeScale;
  public NativeArray<ParabolaData> parabolaDatas;
  [WriteOnly]
  public NativeArray<SplineRaycastData> SplineTargetPos;

  public void Execute(int index, TransformAccess transform)
  {
    ParabolaData parabolaData = this.parabolaDatas[index];
    float num1 = math.length((float3) parabolaData.velocity);
    float3 velocity = (float3) parabolaData.velocity;
    float3 float3_1;
    if ((double) parabolaData.stopVelocity > 0.0 && (double) num1 < (double) parabolaData.stopVelocity)
    {
      float3_1 = (float3) transform.position;
    }
    else
    {
      float3 float3_2 = velocity + math.up() * parabolaData.gravity * this.deltaTime * this.timeScale * parabolaData.speedMulti;
      if (parabolaData.applyWind == (byte) 1)
      {
        float3 float3_3 = (float3) (parabolaData.windDirection * this.deltaTime * this.timeScale);
        float num2 = math.max(0.2f, (float) (1.0 - (double) num1 / 100.0));
        float3_2 += float3_3 * num2;
      }
      parabolaData.velocity = (Vector3) float3_2;
      float3_1 = (float3) (transform.position + parabolaData.velocity * this.deltaTime * this.timeScale * parabolaData.speedMulti);
    }
    quaternion quaternion;
    if (parabolaData.lookAtMoveDir == (byte) 1)
    {
      float3 position = (float3) transform.position;
      float3 x = float3_1 - position;
      quaternion = (double) math.lengthsq(x) <= 1.0 / 1000.0 ? (quaternion) transform.rotation : quaternion.LookRotation(math.normalize(x), math.up());
    }
    else
      quaternion = (quaternion) transform.rotation;
    this.SplineTargetPos[index] = (new SplineRaycastData()
    {
      uid = parabolaData.uid,
      followRot = parabolaData.lookAtMoveDir,
      qua = (Quaternion) quaternion,
      finalPos = (Vector3) float3_1,
      startPos = transform.position,
      impactLayers = parabolaData.impactLayers,
      velocity = parabolaData.velocity,
      radius = parabolaData.radius
    });
    this.parabolaDatas[index] = (parabolaData);
  }
}
