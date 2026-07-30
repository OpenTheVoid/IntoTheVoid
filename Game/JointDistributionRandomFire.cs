// Decompiled with JetBrains decompiler
// Type: JointDistributionRandomFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class JointDistributionRandomFire : EntityComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 centerStartPos = this.GetCenterStartPos(this.com);
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 inverseTransPos = this.GetInverseTransPos(this.com, centerStartPos);
      Vector3? nullable = this.com.startPosSpaceDynamic?.Value;
      Vector3 startPos = (nullable.HasValue ? new Vector3?(inverseTransPos - nullable ?? default) : new Vector3?()) ?? Vector3.zero * (float) (this.m_Center - index);
      this.m_PosArray[index] = this.GetWorldOffsetPos(this.com, startPos);
      this.m_RotationArray[index] = centerRotation;
    }
  }
}
