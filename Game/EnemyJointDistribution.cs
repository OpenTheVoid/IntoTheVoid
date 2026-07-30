// Decompiled with JetBrains decompiler
// Type: EnemyJointDistribution
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class EnemyJointDistribution : EnemyComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if ((Object) this.m_CasterObj == (Object) null)
    {
      LogManager.LogError("[EnemyJointDistribution] m_CasterObj = null");
    }
    else
    {
      Vector3 vector3_1 = this.m_CasterObj.gameObject.transform.InverseTransformPoint(this.GetCenterStartPos(this.m_Data));
      Quaternion centerRotation = this.GetCenterRotation(this.m_CasterObj);
      Vector3 vector3_2 = vector3_1 + this.m_Data.startPosDynamic;
      Vector3 startPosSpaceDynamic = this.m_Data.startPosSpaceDynamic;
      for (int index = 0; index < this.m_Center; ++index)
      {
        Vector3 position = vector3_2 - startPosSpaceDynamic * (float) (this.m_Center - index);
        this.m_PosArray[index] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
        this.m_RotationArray[index] = centerRotation;
      }
      for (int center = this.m_Center; center < this.m_Count; ++center)
      {
        Vector3 position = vector3_2 + startPosSpaceDynamic * (float) (center - this.m_Center);
        this.m_PosArray[center] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
        this.m_RotationArray[center] = centerRotation;
      }
    }
  }
}
