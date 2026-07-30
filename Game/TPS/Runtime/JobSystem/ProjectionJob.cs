// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JobSystem.ProjectionJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime.JobSystem;

[BurstCompile]
public struct ProjectionJob : IJobParallelFor
{
  [ReadOnly]
  public NativeArray<ProjectionJobData> jobData;
  [ReadOnly]
  public float3 chestPoint;
  [ReadOnly]
  public float3 cameraPosition;
  [ReadOnly]
  public float3 cameraForward;
  [ReadOnly]
  public float3 characterUp;
  [ReadOnly]
  public float4x4 viewProjectionMatrix;
  [ReadOnly]
  public float screenWidth;
  [ReadOnly]
  public float screenHeight;
  [ReadOnly]
  public float halfAreaX;
  [ReadOnly]
  public float halfAreaY;
  [ReadOnly]
  public float maxDistance;
  [WriteOnly]
  public NativeArray<ProjectionTargetJobResult> results;

  public void Execute(int index)
  {
    ProjectionJobData projectionJobData = this.jobData[index];
    ProjectionTargetJobResult projectionTargetJobResult = new ProjectionTargetJobResult()
    {
      UID = projectionJobData.UID,
      isValid = false
    };
    if (!projectionJobData.isValid)
    {
      this.results[index] = projectionTargetJobResult;
    }
    else
    {
      float3 attachPointPosition = projectionJobData.attachPointPosition;
      float3 x1 = attachPointPosition - this.chestPoint;
      if ((double) math.lengthsq(x1) > (double) this.maxDistance * (double) this.maxDistance)
      {
        this.results[index] = projectionTargetJobResult;
      }
      else
      {
        float3 x2 = math.normalize(x1);
        if ((double) math.dot(attachPointPosition - this.cameraPosition, this.cameraForward) <= 0.0)
        {
          this.results[index] = projectionTargetJobResult;
        }
        else
        {
          float num = math.dot(x2, this.characterUp);
          if ((double) num > (double) TargetingConstants.COS_20_DEG || (double) num < (double) TargetingConstants.COS_160_DEG)
          {
            this.results[index] = projectionTargetJobResult;
          }
          else
          {
            float4 float4 = math.mul(this.viewProjectionMatrix, new float4(attachPointPosition, 1f));
            if ((double) math.abs(float4.w) < 9.9999997473787516E-05)
            {
              this.results[index] = projectionTargetJobResult;
            }
            else
            {
              float3 float3 = float4.xyz / float4.w;
              if ((double) float3.x < -1.0 || (double) float3.x > 1.0 || (double) float3.y < -1.0 || (double) float3.y > 1.0)
              {
                this.results[index] = projectionTargetJobResult;
              }
              else
              {
                float2 float2 = new float2((float) ((double) float3.x * 0.5 + 0.5) * this.screenWidth, (float) ((double) float3.y * 0.5 + 0.5) * this.screenHeight);
                float x3 = (float) ((double) float2.x / (double) this.screenWidth - 0.5) * this.screenWidth;
                float x4 = (float) ((double) float2.y / (double) this.screenHeight - 0.5) * this.screenHeight;
                if ((double) math.abs(x3) > (double) this.halfAreaX || (double) math.abs(x4) > (double) this.halfAreaY)
                {
                  this.results[index] = projectionTargetJobResult;
                }
                else
                {
                  projectionTargetJobResult.viewDistanceSqr = (float) ((double) x3 * (double) x3 + (double) x4 * (double) x4);
                  projectionTargetJobResult.isValid = true;
                  this.results[index] = projectionTargetJobResult;
                }
              }
            }
          }
        }
      }
    }
  }
}
