// Decompiled with JetBrains decompiler
// Type: MeshExtractor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class MeshExtractor : MonoBehaviour
{
  [SerializeField]
  public List<string> bondNames;
  public Transform bondRoot;
  public bool autoStart;
  private Tweener blendShapeTween;

  private void Start()
  {
    if (!this.autoStart)
      return;
    this.SetMeshBonds((bool) (UnityEngine.Object) this.bondRoot ? this.bondRoot : this.transform.parent);
  }

  public void RecordBonds(List<string> bonds)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) bonds))
      return;
    this.bondNames = bonds;
  }

  public bool SetMeshBonds(Transform root)
  {
    SkinnedMeshRenderer componentInChildren = this.GetComponentInChildren<SkinnedMeshRenderer>();
    if ((UnityEngine.Object) componentInChildren == (UnityEngine.Object) null)
      return false;
    SkeletonBoneRecordCompoonent recordCompoonent = root.GetComponentInChildren<SkeletonBoneRecordCompoonent>();
    if ((UnityEngine.Object) recordCompoonent == (UnityEngine.Object) null)
    {
      recordCompoonent = root.gameObject.AddComponent<SkeletonBoneRecordCompoonent>();
      recordCompoonent.BondRecord();
    }
    componentInChildren.updateWhenOffscreen = true;
    if (!LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.bondNames))
    {
      Transform[] transformArray = new Transform[this.bondNames.Count];
      for (int index = 0; index < this.bondNames.Count; ++index)
      {
        Transform transform = (Transform) null;
        if ((bool) (UnityEngine.Object) recordCompoonent)
          transform = recordCompoonent.GetBond(this.bondNames[index]);
        if (!(bool) (UnityEngine.Object) transform)
          transform = root.FindChildByName(this.bondNames[index]);
        transformArray[index] = transform;
      }
      componentInChildren.rootBone = transformArray[0];
      componentInChildren.bones = transformArray;
    }
    return true;
  }

  public bool GetCurrentShapeNum(out float shape)
  {
    shape = 0.0f;
    SkinnedMeshRenderer componentInChildren = this.GetComponentInChildren<SkinnedMeshRenderer>();
    if (!(bool) (UnityEngine.Object) componentInChildren || !(bool) (UnityEngine.Object) componentInChildren.sharedMesh || componentInChildren.sharedMesh.blendShapeCount <= 0)
      return false;
    shape = componentInChildren.GetBlendShapeWeight(0);
    return true;
  }

  public void SetBlendShapes(float targetNum, float lerpTime = 0.0f)
  {
    SkinnedMeshRenderer meshRender = this.GetComponentInChildren<SkinnedMeshRenderer>();
    if (!(bool) (UnityEngine.Object) meshRender || !(bool) (UnityEngine.Object) meshRender.sharedMesh)
      return;
    int count = meshRender.sharedMesh.blendShapeCount;
    if (count <= 0)
      return;
    if ((double) lerpTime <= 0.0)
    {
      for (int index = 0; index < count; ++index)
        meshRender.SetBlendShapeWeight(index, targetNum);
    }
    else
    {
      Tweener blendShapeTween = this.blendShapeTween;
      if ((blendShapeTween != null ? (blendShapeTween.active ? 1 : 0) : 0) != 0)
        TweenExtensions.Kill((Tween) this.blendShapeTween);
      this.blendShapeTween = DOVirtual.Float(meshRender.GetBlendShapeWeight(0), targetNum, lerpTime, (TweenCallback<float>) (num =>
      {
        for (int index = 0; index < count; ++index)
          meshRender.SetBlendShapeWeight(index, num);
      }));
    }
  }

  public void RmvBonesRef()
  {
    SkinnedMeshRenderer componentInChildren = this.GetComponentInChildren<SkinnedMeshRenderer>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.rootBone = (Transform) null;
    componentInChildren.bones = (Transform[]) null;
  }

  private void OnDestroy()
  {
    this.blendShapeTween = (Tweener) null;
    this.bondNames?.Clear();
  }
}
