// Decompiled with JetBrains decompiler
// Type: JointDistributionFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class JointDistributionFire : EntityComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    DynSharedPVector3 startPosSpaceDynamic = this.com.startPosSpaceDynamic;
    Vector3 vector3 = startPosSpaceDynamic != null ? startPosSpaceDynamic.Value : Vector3.zero;
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 startPos = inverseTransPos - vector3 * (float) (this.m_Center - index);
      this.m_PosArray[index] = this.GetWorldOffsetPos(this.com, startPos);
      this.m_RotationArray[index] = centerRotation;
    }
  }

  public override EntityComposition ComposeOne()
  {
    EntityComposition entityComposition = EntityComposition.New();
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    DynSharedPVector3 startPosSpaceDynamic = this.com.startPosSpaceDynamic;
    Vector3 vector3 = (startPosSpaceDynamic != null ? startPosSpaceDynamic.Value : Vector3.zero) * (float) this.m_Center;
    Vector3 startPos = inverseTransPos - vector3;
    entityComposition.Position = this.GetWorldOffsetPos(this.com, startPos);
    entityComposition.Rotation = centerRotation;
    return entityComposition;
  }
}
