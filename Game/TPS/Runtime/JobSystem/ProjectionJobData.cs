// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JobSystem.ProjectionJobData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime.JobSystem;

[Serializable]
public struct ProjectionJobData
{
  public int UID;
  public float3 attachPointPosition;
  public bool isValid;
}
