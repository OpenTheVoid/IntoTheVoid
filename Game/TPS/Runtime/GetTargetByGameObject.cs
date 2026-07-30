// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GetTargetByGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GetTargetByGameObject : 
  IFindNextTarget,
  IDynamicParams<IFindNextTarget>,
  IDynamicReference,
  IDynamicCopy<IFindNextTarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObject GameObject;

  public IEnumerable<Transform> GetNextTarget(BeUnit self, BeUnitCampRelation camp)
  {
    if (this.GameObject == null)
      yield return (Transform) null;
    if (this.GameObject != null)
    {
      BeUnit beUnit = this.GameObject.Value.TryGetBeUnit();
      if (camp != BeUnitCampRelation.None && !BeUnitCampUtility.CheckCampRelation(self, beUnit, camp))
        yield return (Transform) null;
      yield return beUnit.beObject.GetNormalPointGameObject().transform;
      beUnit = (BeUnit) null;
    }
  }

  public void SafeSetReferenceID(int uid) => this.GameObject?.SafeSetReferenceID(uid);

  public IFindNextTarget Copy()
  {
    GetTargetByGameObject targetByGameObject = ReferencePool.Acquire<GetTargetByGameObject>();
    targetByGameObject.GameObject = this.GameObject?.Copy();
    return (IFindNextTarget) targetByGameObject;
  }

  public void Clear()
  {
    SharedPGameObject gameObject = this.GameObject;
    if (gameObject == null)
      return;
    ((IReference) gameObject).Release();
  }

  public void EditorInit()
  {
  }
}
