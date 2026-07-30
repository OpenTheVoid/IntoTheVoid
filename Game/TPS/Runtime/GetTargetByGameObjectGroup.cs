// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GetTargetByGameObjectGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GetTargetByGameObjectGroup : 
  IFindNextTarget,
  IDynamicParams<IFindNextTarget>,
  IDynamicReference,
  IDynamicCopy<IFindNextTarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObjectList Group;
  public SharedPBool isgetother;

  public IEnumerable<Transform> GetNextTarget(BeUnit self, BeUnitCampRelation camp)
  {
    if (this.Group != null)
    {
      if (this.Group?.Value == null)
        yield return (Transform) null;
      foreach (GameObject go in this.Group.Value)
      {
        if (!((Object) go == (Object) null))
        {
          BeUnit beUnit = go.TryGetBeUnit();
          if (camp == BeUnitCampRelation.None || BeUnitCampUtility.CheckCampRelation(self, beUnit, camp))
            yield return go.transform;
        }
      }
    }
    SharedPBool isgetother = this.isgetother;
    if ((isgetother != null ? (isgetother.Value ? 1 : 0) : 0) != 0)
    {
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
  }

  public void SafeSetReferenceID(int uid)
  {
    this.Group?.SafeSetReferenceID(uid);
    this.isgetother?.SafeSetReferenceID(uid);
  }

  public IFindNextTarget Copy()
  {
    GetTargetByGameObjectGroup byGameObjectGroup = ReferencePool.Acquire<GetTargetByGameObjectGroup>();
    byGameObjectGroup.Group = this.Group?.Copy();
    byGameObjectGroup.isgetother = this.isgetother?.Copy();
    return (IFindNextTarget) byGameObjectGroup;
  }

  public void Clear()
  {
    SharedPGameObjectList group = this.Group;
    if (group != null)
      ((IReference) group).Release();
    SharedPBool isgetother = this.isgetother;
    if (isgetother == null)
      return;
    ((IReference) isgetother).Release();
  }

  public void EditorInit()
  {
  }
}
