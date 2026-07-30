// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HurtBoxFollowData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime.Battle;

public struct HurtBoxFollowData
{
  public float3 targetPosition;
  public quaternion targetRotation;
  public bool isActive;
  public int followTransformIndex;
}
