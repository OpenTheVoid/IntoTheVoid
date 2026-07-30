// Decompiled with JetBrains decompiler
// Type: PositioningBlowWithTargetCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class PositioningBlowWithTargetCount : EntityComposer
{
  public override int GetRealCount()
  {
    if (this.NoTargetList(this.com))
      this.m_Count = 0;
    else
      this.m_Count = math.min(this.CullingTarget(this.com.targets.Value).Count, this.m_Count);
    return this.m_Count;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if (this.NoTargetList(this.com))
    {
      this.m_Count = 0;
    }
    else
    {
      List<BeUnit> beUnitList = this.CullingTarget(this.com.targets.Value);
      this.m_Count = math.min(beUnitList.Count, this.m_Count);
      this.m_Center = (int) math.floor((float) this.m_Count / 2f);
      DynSharedPVector3 startPosSpaceDynamic = this.com.startPosSpaceDynamic;
      Vector3 vector3 = startPosSpaceDynamic != null ? startPosSpaceDynamic.Value : Vector3.zero;
      for (int index = 0; index < this.m_Count; ++index)
      {
        BeObject beObject = beUnitList[index].beObject;
        Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, this.GetInverseTransPos(this.com, beObject.GetNormalPointPos()) - vector3 * (float) (this.m_Center - index));
        Quaternion quaternion = Quaternion.LookRotation(beObject.GetNormalPointPos() - worldOffsetPos);
        this.m_PosArray[index] = worldOffsetPos;
        this.m_RotationArray[index] = quaternion;
        this.m_TargetArray[index] = beUnitList[index];
      }
    }
  }
}
