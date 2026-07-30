// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.DistanceCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class DistanceCheck : 
  CommonFilterComponent.IBeUnitSort,
  IDynamicParams<CommonFilterComponent.IBeUnitSort>,
  IDynamicReference,
  IDynamicCopy<CommonFilterComponent.IBeUnitSort>,
  IReference,
  IDynamicEditorInit,
  IComparer<BeUnit>
{
  public SharedPVector3 TargetPos;

  public int Compare(BeUnit x, BeUnit y)
  {
    if (x == y)
      return 0;
    if (y == null)
      return 1;
    if (x == null)
      return -1;
    Vector3 position1 = x.beObject.gameObject.transform.position;
    Vector3 position2 = y.beObject.gameObject.transform.position;
    Vector3 b = this.TargetPos.Value;
    float num1 = Vector3.Distance(position1, b);
    float num2 = Vector3.Distance(position2, this.TargetPos.Value);
    if ((double) num1 < (double) num2)
      return -1;
    return (double) num1 > (double) num2 ? 1 : 0;
  }

  public void SafeSetReferenceID(int uid) => this.TargetPos?.SafeSetReferenceID(uid);

  public CommonFilterComponent.IBeUnitSort Copy()
  {
    DistanceCheck distanceCheck = ReferencePool.Acquire<DistanceCheck>();
    distanceCheck.TargetPos = this.TargetPos?.Copy();
    return (CommonFilterComponent.IBeUnitSort) distanceCheck;
  }

  public void Clear()
  {
    SharedPVector3 targetPos = this.TargetPos;
    if (targetPos == null)
      return;
    ((IReference) targetPos).Release();
  }

  public void EditorInit()
  {
  }
}
