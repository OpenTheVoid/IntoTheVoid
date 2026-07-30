// Decompiled with JetBrains decompiler
// Type: RandomPositioningBlowWithFixedCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class RandomPositioningBlowWithFixedCount : EntityComposer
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
      List<BeUnit> beUnitList1 = this.CullingTarget(this.com.targets.Value);
      this.m_Center = (int) math.floor((float) this.m_Count / 2f);
      DynSharedPVector3 startPosSpaceDynamic = this.com.startPosSpaceDynamic;
      Vector3 vector3 = startPosSpaceDynamic != null ? startPosSpaceDynamic.Value : Vector3.zero;
      List<BeUnit> beUnitList2 = new List<BeUnit>();
      for (int index1 = 0; index1 < this.m_Count; ++index1)
      {
        int index2 = UnityEngine.Random.Range(0, beUnitList1.Count);
        beUnitList2.Add(beUnitList1[index2]);
      }
      for (int index = 0; index < this.m_Count; ++index)
      {
        Vector3 normalPointPos = beUnitList2[index].beObject.GetNormalPointPos();
        Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, this.GetInverseTransPos(this.com, normalPointPos) - vector3 * (float) (this.m_Center - index));
        Quaternion quaternion = Quaternion.LookRotation(normalPointPos - worldOffsetPos);
        this.m_PosArray[index] = worldOffsetPos;
        this.m_RotationArray[index] = quaternion;
        this.m_TargetArray[index] = beUnitList1[index];
      }
    }
  }
}
