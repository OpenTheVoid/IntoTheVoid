// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime;

public struct CameraData
{
  public float3 position;
  public float3 forward;
  public float4x4 viewProjectionMatrix;
  public float screenWidth;
  public float screenHeight;
  public float halfAreaX;
  public float halfAreaY;
}
