// Decompiled with JetBrains decompiler
// Type: XFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class XFire : EntityComposer
{
  private float radius;
  private Vector3 targetPoint;
  private const int distance = 100;

  public void Init(float radius, Vector3 targetPoint)
  {
    this.radius = radius;
    this.targetPoint = targetPoint;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    if (count % 4 != 1)
    {
      int num = count / 4 * 4 + 1;
      if (num > count)
        num -= 4;
      count = num;
    }
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    Vector3 position = mainCamera.transform.position;
    float num1 = (float) Screen.height / 2f / Mathf.Tan((float) ((double) mainCamera.fieldOfView / 2.0 * (Math.PI / 180.0)));
    Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos);
    Vector3 targetPoint = this.targetPoint;
    Quaternion quaternion1 = Quaternion.LookRotation(targetPoint - worldOffsetPos);
    this.m_PosArray[0] = worldOffsetPos;
    this.m_RotationArray[0] = quaternion1;
    this.m_SpecialEndPosArray[0] = targetPoint;
    int num2 = (count - 1) / 2;
    for (int index1 = 0; index1 < 2; ++index1)
    {
      for (int index2 = 0; index2 < num2; ++index2)
      {
        float num3 = (index2 < num2 / 2 ? this.radius / (float) num2 * (float) (index2 - num2 / 2) : this.radius / (float) num2 * (float) (index2 - num2 / 2 + 1)) * (Vector3.Distance(targetPoint, position) / num1);
        float num4 = index1 == 0 ? 45f : -45f;
        Vector3 vector3 = new Vector3(Mathf.Cos(num4 * ((float) Math.PI / 180f)) * num3, Mathf.Sin(num4 * ((float) Math.PI / 180f)) * num3, 0.0f);
        vector3 = Quaternion.LookRotation(targetPoint - position) * vector3;
        Quaternion quaternion2 = Quaternion.FromToRotation(targetPoint - worldOffsetPos, targetPoint + vector3 - worldOffsetPos) * quaternion1;
        this.m_PosArray[index2 + index1 * num2 + 1] = worldOffsetPos;
        this.m_RotationArray[index2 + index1 * num2 + 1] = quaternion2;
        this.m_SpecialEndPosArray[index2 + index1 * num2 + 1] = targetPoint + vector3;
      }
    }
    if (!GlobalConfig.instance.drawLine)
      return;
    for (int index = 0; index < count; ++index)
    {
      Vector3 pos = this.m_PosArray[index];
      Vector3 end = pos + this.m_RotationArray[index] * Vector3.forward * 100f;
      DrawInGame.DrawLineAndHideDelayed(5f, pos, end, Color.yellow);
    }
  }
}
