// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GetTargetByGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GetTargetByGroup : 
  IFindNextTarget,
  IDynamicParams<IFindNextTarget>,
  IDynamicReference,
  IDynamicCopy<IFindNextTarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnitList Group;

  public IEnumerable<Transform> GetNextTarget(BeUnit self, BeUnitCampRelation camp)
  {
    if (this.Group != null && this.Group.Value != null)
    {
      foreach (BeUnit other in this.Group.Value)
      {
        if (other != null && !other.Invalid() && (camp == BeUnitCampRelation.None || BeUnitCampUtility.CheckCampRelation(self, other, camp)))
          yield return other.beObject.GetNormalPointGameObject().transform;
      }
    }
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.instance.GetAllUnit();
    if (allUnit != null)
    {
      foreach (EnemyUnit other in Util.RandomSort<EnemyUnit>(allUnit))
      {
        if (other != null && !other.Invalid() && (camp == BeUnitCampRelation.None || BeUnitCampUtility.CheckCampRelation(self, (BeUnit) other, camp)))
          yield return other.beObject.GetNormalPointGameObject().transform;
      }
    }
  }

  public void SafeSetReferenceID(int uid) => this.Group?.SafeSetReferenceID(uid);

  public IFindNextTarget Copy()
  {
    GetTargetByGroup getTargetByGroup = ReferencePool.Acquire<GetTargetByGroup>();
    getTargetByGroup.Group = this.Group?.Copy();
    return (IFindNextTarget) getTargetByGroup;
  }

  public void Clear()
  {
    SharedPBeUnitList group = this.Group;
    if (group == null)
      return;
    ((IReference) group).Release();
  }

  public void EditorInit()
  {
  }
}
