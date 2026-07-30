// Decompiled with JetBrains decompiler
// Type: LockTargetBezierLerpMoverFixed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System.Collections.Generic;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class LockTargetBezierLerpMoverFixed : EntityComposer
{
  private readonly LayerMask _impactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    if (this.NoTargetList(this.com))
    {
      for (int index = 0; index < this.m_Count; ++index)
      {
        Quaternion quaternion = Quaternion.LookRotation(Utility.FireDirection(this.m_CasterObj.transform.position, this._impactLayers, false));
        this.m_PosArray[index] = this.GetWorldOffsetPos(this.com, inverseTransPos);
        this.m_RotationArray[index] = quaternion;
        this.m_TargetArray[index] = (BeUnit) null;
      }
    }
    else
    {
      this.m_Center = (int) math.floor((float) this.m_Count / 2f);
      List<BeUnit> beUnitList = this.CullingTarget(this.com.targets.Value);
      SharedPBool targetObjRandom = this.com.targetObjRandom;
      bool flag = targetObjRandom != null && targetObjRandom.Value;
      int num1 = flag ? 1 : 0;
      if (beUnitList.Count < this.m_Count)
      {
        for (int index1 = 0; index1 < this.m_Count; ++index1)
        {
          int num2 = this.m_Center - index1;
          Vector3 position = inverseTransPos - this.com.startPosSpaceDynamic.Value * (float) num2;
          this.m_PosArray[index1] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
          int index2 = flag ? UnityEngine.Random.Range(0, beUnitList.Count) : index1 % beUnitList.Count;
          Quaternion quaternion = Quaternion.LookRotation(beUnitList[index2].beObject.GetNormalPointPos() - this.m_PosArray[index1]);
          this.m_RotationArray[index1] = quaternion;
        }
      }
      else
      {
        for (int index = 0; index < this.m_Count; ++index)
        {
          int num3 = this.m_Center - index;
          Vector3 position = inverseTransPos - this.com.startPosSpaceDynamic.Value * (float) num3;
          this.m_PosArray[index] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
          Vector3 vector3 = Vector3.zero;
          if ((Object) beUnitList[index].beObject != (Object) null)
            vector3 = beUnitList[index].beObject.GetNormalPointPos();
          Quaternion quaternion = Quaternion.LookRotation(vector3 - this.m_PosArray[index]);
          this.m_RotationArray[index] = quaternion;
          this.m_TargetArray[index] = beUnitList[index];
        }
      }
      this.CalComposeTargetPos();
      this.CalRotateAngleOnForwardAxis();
      this.CalBendDegree();
    }
  }
}
