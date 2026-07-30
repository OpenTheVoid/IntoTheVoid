// Decompiled with JetBrains decompiler
// Type: MeshBoneCombineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class MeshBoneCombineComponent : MonoBehaviour
{
  public GameObject boneObj;
  public List<GameObject> meshObjs;
  public RuntimeAnimatorController aniCtrl;
  public bool autoCombine;
  public GameObject boneRoot;
  private GameObject childObj;
  private int index;

  private void Start()
  {
    if (!this.autoCombine)
      return;
    this.StartCombine();
  }

  private void StartCombine()
  {
    if (!(bool) (Object) this.boneObj || LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) this.meshObjs))
      return;
    if ((Object) this.boneRoot == (Object) null)
    {
      this.boneRoot = Object.Instantiate<GameObject>(this.boneObj);
      this.boneRoot.transform.position = Vector3.zero;
      this.boneRoot.transform.rotation = Quaternion.identity;
    }
    if ((bool) (Object) this.aniCtrl)
      this.boneRoot.GetComponentInChildren<Animator>().runtimeAnimatorController = this.aniCtrl;
    this.SetMeshObj();
  }

  private void SetMeshObj()
  {
    if ((bool) (Object) this.childObj)
    {
      if (Application.isPlaying)
        Object.Destroy((Object) this.childObj);
      else
        Object.DestroyImmediate((Object) this.childObj);
    }
    this.childObj = Object.Instantiate<GameObject>(this.meshObjs[this.index], this.boneRoot.transform, true);
    this.childObj.name = "ModelSlot";
    this.childObj.transform.position = Vector3.zero;
    this.childObj.transform.rotation = Quaternion.identity;
    this.childObj.transform.localScale = Vector3.one;
    SkinnedMeshRenderer[] componentsInChildren = this.childObj.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
    MeshBoneRecordComponent component = this.childObj.GetComponent<MeshBoneRecordComponent>();
    if ((Object) component == (Object) null)
      return;
    foreach (SkinnedMeshRenderer selfSkin in componentsInChildren)
      this.ShareSkeletonInstanceWith(component, selfSkin, this.boneRoot);
    ++this.index;
    this.index %= this.meshObjs.Count;
  }

  public void ShareSkeletonInstanceWith(
    MeshBoneRecordComponent comp,
    SkinnedMeshRenderer selfSkin,
    GameObject target)
  {
    string[] meshBones = comp.GetMeshBones(selfSkin.name);
    Transform[] transformArray = new Transform[selfSkin.bones.Length];
    for (int index = 0; index < meshBones.Length; ++index)
      transformArray[index] = target.transform.FindChildRecursion(meshBones[index]);
    selfSkin.bones = transformArray;
  }
}
