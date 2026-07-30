// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime;

public struct PlayerData
{
  public float3 chestPoint;
  public float3 forward;
  public float3 up;
  public float attackDistance;
  public float outOfRangeDistance;
  public float rayCastMaxDistance;
  public NativeArray<float> disWeightCurve;
  public NativeArray<float> angleWeightCurve;
}
