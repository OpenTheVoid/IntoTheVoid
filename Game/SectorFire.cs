// Decompiled with JetBrains decompiler
// Type: SectorFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SectorFire : EntityComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    for (int index = 0; index < this.m_Count; ++index)
    {
      DynSharedPVector3 startRotSpaceDynamic = this.com.startRotSpaceDynamic;
      Vector3 vector3 = startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero;
      float x1 = vector3.x;
      float y1 = vector3.y;
      double z1 = (double) vector3.z;
      Quaternion quaternion = centerRotation;
      float x2 = x1 * (float) (index - this.m_Center);
      quaternion.eulerAngles += new Vector3(x2, 0.0f, 0.0f);
      float y2 = y1 * (float) (index - this.m_Center);
      quaternion.eulerAngles += new Vector3(0.0f, y2, 0.0f);
      double num = (double) (index - this.m_Center);
      float z2 = (float) (z1 * num);
      quaternion.eulerAngles += new Vector3(0.0f, 0.0f, z2);
      Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos);
      Vector3 end = worldOffsetPos + quaternion * Vector3.forward * 100f;
      this.m_PosArray[index] = worldOffsetPos;
      this.m_RotationArray[index] = quaternion;
      if (GlobalConfig.instance.drawLine)
        DrawInGame.DrawLineAndHideDelayed(5f, this.m_PosArray[index], end, Color.yellow);
    }
  }
}
