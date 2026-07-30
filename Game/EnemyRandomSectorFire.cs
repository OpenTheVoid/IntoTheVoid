// Decompiled with JetBrains decompiler
// Type: EnemyRandomSectorFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class EnemyRandomSectorFire : EnemyComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 vector3 = this.m_CasterObj.gameObject.transform.InverseTransformPoint(this.GetCenterStartPos(this.m_Data));
    Quaternion centerRotation = this.GetCenterRotation(this.m_CasterObj);
    Vector3 position = vector3 + this.m_Data.startPosDynamic;
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 startRotSpaceDynamic = this.m_Data.startRotSpaceDynamic;
      float x1 = startRotSpaceDynamic.x;
      float y1 = startRotSpaceDynamic.y;
      double z1 = (double) startRotSpaceDynamic.z;
      Quaternion quaternion = centerRotation;
      float x2 = x1 * (float) (index + 1 - this.m_Center);
      float y2 = y1 * (float) (index + 1 - this.m_Center);
      double num = (double) (index + 1 - this.m_Center);
      float z2 = (float) (z1 * num);
      quaternion.eulerAngles += new Vector3(x2, 0.0f, 0.0f);
      quaternion.eulerAngles += new Vector3(0.0f, y2, 0.0f);
      quaternion.eulerAngles += new Vector3(0.0f, 0.0f, z2);
      Vector3 end = this.m_PosArray[index] + quaternion * Vector3.forward * 100f;
      this.m_PosArray[index] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
      this.m_RotationArray[index] = quaternion;
      Debug.DrawLine(this.m_PosArray[index], end, Color.yellow, 5f, false);
    }
  }
}
