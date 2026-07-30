// Decompiled with JetBrains decompiler
// Type: RandomCircle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RandomCircle : EntityComposer
{
  private float radius;
  private int loopSize;
  private float rotationConstraint;
  private float normalDistributionFactor;
  private Vector3 targetPoint;
  private const int Distance = 100;

  public void Init(
    float radius,
    int loopSize,
    float rotationConstraint,
    float normalDistributionFactor,
    Vector3 targetPoint)
  {
    this.radius = radius;
    this.loopSize = loopSize;
    this.rotationConstraint = Mathf.Clamp(rotationConstraint, 0.0f, 1f);
    this.normalDistributionFactor = Mathf.Clamp(normalDistributionFactor, 0.0f, float.MaxValue);
    this.targetPoint = targetPoint;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    if ((double) this.radius <= 0.0)
      LogManager.LogError($"圆形均匀散布的参数不合法，radius要大于0 : [radius = {this.radius}] 实体id：{this.com.Self.ExcelID}");
    else if (this.loopSize < 1)
    {
      LogManager.LogError($"圆形均匀散布的参数不合法，loopSize要大于等于1 : [loopSize = {this.loopSize}] 实体id：{this.com.Self.ExcelID}");
    }
    else
    {
      Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
      Vector3 position = mainCamera.transform.position;
      float num1 = (float) Screen.height * 0.5f / Mathf.Tan((float) ((double) mainCamera.fieldOfView * 0.5 * (Math.PI / 180.0)));
      Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos);
      Vector3 targetPoint = this.targetPoint;
      Quaternion quaternion1 = Quaternion.LookRotation(targetPoint - position);
      float num2 = 360f / (float) this.loopSize;
      int num3 = this.m_Count / this.loopSize + 1;
      for (int index1 = 0; index1 < num3; ++index1)
      {
        float num4 = UnityEngine.Random.Range(0.0f, 360f);
        int num5 = index1 * this.loopSize;
        int num6 = Mathf.Min(this.loopSize, this.m_Count - num5);
        for (int index2 = 0; index2 < num6; ++index2)
        {
          float num7 = num4 + num2 * (float) index2;
          float num8 = (float) (180.0 * (1.0 - (double) this.rotationConstraint));
          double num9 = (double) UnityEngine.Random.Range(num7 - num8, num7 + num8);
          float num10 = this.radius * Mathf.Pow(UnityEngine.Random.value, this.normalDistributionFactor) * Vector3.Distance(targetPoint, position) / num1;
          float f = (float) (num9 * (Math.PI / 180.0));
          Vector3 vector3_1 = new Vector3(Mathf.Cos(f) * num10, Mathf.Sin(f) * num10, 0.0f);
          Vector3 vector3_2 = quaternion1 * vector3_1;
          Vector3 vector3_3 = targetPoint + vector3_2;
          Quaternion quaternion2 = Quaternion.LookRotation(vector3_3 - worldOffsetPos);
          int index3 = num5 + index2;
          this.m_PosArray[index3] = worldOffsetPos;
          this.m_RotationArray[index3] = quaternion2;
          this.m_SpecialEndPosArray[index3] = vector3_3;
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
}
