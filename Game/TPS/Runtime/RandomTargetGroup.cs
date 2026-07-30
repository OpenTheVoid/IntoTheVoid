// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RandomTargetGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RandomTargetGroup : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnitList targetGroup;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.targetGroup?.SafeSetReferenceID(uid);

  public ITarget Copy()
  {
    RandomTargetGroup randomTargetGroup = ReferencePool.Acquire<RandomTargetGroup>();
    randomTargetGroup.targetGroup = this.targetGroup?.Copy();
    randomTargetGroup.pointType = this.pointType;
    return (ITarget) randomTargetGroup;
  }

  public void Clear()
  {
    SharedPBeUnitList targetGroup = this.targetGroup;
    if (targetGroup == null)
      return;
    ((IReference) targetGroup).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    if (this.targetGroup != null)
    {
      List<BeUnit> beUnitList = this.targetGroup.Value;
      // ISSUE: explicit non-virtual call
      if ((beUnitList != null ? ((beUnitList.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        beUnit = this.targetGroup.Value[Random.Range(0, this.targetGroup.Value.Count)];
        pos = beUnit.beObject.GetPointPos(this.pointType);
        return true;
      }
    }
    return false;
  }

  public void EditorInit()
  {
    throw new System.NotImplementedException();
  }
}
