// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.HurtBoxUpdateJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Spline;

public struct HurtBoxUpdateJob : IJobParallelForTransform
{
  [ReadOnly]
  public NativeArray<TransformAccess> followTransforms;
  [ReadOnly]
  public NativeArray<bool> enabledFlags;

  public void Execute(int index, TransformAccess transform)
  {
    if (!this.enabledFlags[index])
      return;
    TransformAccess transformAccess = this.followTransforms[index];
    transform.SetPositionAndRotation(transformAccess.position, transformAccess.rotation);
  }
}
