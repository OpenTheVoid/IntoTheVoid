// Decompiled with JetBrains decompiler
// Type: SkeletonBoneRecordCompoonent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
[Serializable]
public class SkeletonBoneRecordCompoonent : MonoBehaviour
{
  private static string[] boneName = new string[2]
  {
    "Bip001 Head",
    "Bip001 Pelvis"
  };
  private static string boneRootName = "Bip001";
  [SerializeField]
  private List<BoneEntry> boneList = new List<BoneEntry>();
  private Dictionary<string, Transform> boneRecordDict;
  private Transform bipRoot;

  public void BondRecord()
  {
    this.boneList = new List<BoneEntry>();
    List<Transform> transforms = new List<Transform>();
    this.transform.GetAllChildren(ref transforms, true);
    for (int index = 0; index < transforms.Count; ++index)
    {
      Transform transform = transforms[index];
      if (((IEnumerable<string>) SkeletonBoneRecordCompoonent.boneName).Contains<string>(transform.name))
        this.boneList.Add(new BoneEntry()
        {
          Key = transform.name,
          Bone = transform
        });
    }
    this.RebuildDict();
  }

  private void RebuildDict()
  {
    if (this.boneRecordDict == null)
      this.boneRecordDict = new Dictionary<string, Transform>(this.boneList.Count);
    else
      this.boneRecordDict.Clear();
    for (int index = 0; index < this.boneList.Count; ++index)
    {
      BoneEntry bone = this.boneList[index];
      if (!string.IsNullOrEmpty(bone.Key) && (UnityEngine.Object) bone.Bone != (UnityEngine.Object) null)
        this.boneRecordDict[bone.Key] = bone.Bone;
    }
  }

  private bool TryGetBone(string bondName, out Transform result)
  {
    result = (Transform) null;
    if ((UnityEngine.Object) this.bipRoot == (UnityEngine.Object) null)
    {
      this.bipRoot = this.transform.FindChildByName(SkeletonBoneRecordCompoonent.boneRootName);
      if ((UnityEngine.Object) this.bipRoot == (UnityEngine.Object) null)
        this.bipRoot = this.transform;
    }
    if (this.boneRecordDict == null)
      this.boneRecordDict = new Dictionary<string, Transform>();
    if (this.boneRecordDict.TryGetValue(bondName, out result))
      return true;
    Transform childAndRecord = this.FindChildAndRecord(this.bipRoot, bondName);
    if ((UnityEngine.Object) childAndRecord == (UnityEngine.Object) null)
      return false;
    result = childAndRecord;
    return true;
  }

  private Transform FindChildAndRecord(Transform root, string targetName)
  {
    if ((UnityEngine.Object) root == (UnityEngine.Object) null)
      return (Transform) null;
    if (!string.IsNullOrEmpty(root.name))
      this.boneRecordDict.TryAdd(root.name, root);
    if (root.name == targetName)
      return root;
    for (int index = 0; index < root.childCount; ++index)
    {
      Transform childAndRecord = this.FindChildAndRecord(root.GetChild(index), targetName);
      if ((UnityEngine.Object) childAndRecord != (UnityEngine.Object) null)
        return childAndRecord;
    }
    return (Transform) null;
  }

  public Transform GetBond(string bondName)
  {
    if (this.boneRecordDict == null)
      this.RebuildDict();
    Transform bond;
    if (this.boneRecordDict != null && this.boneRecordDict.TryGetValue(bondName, out bond))
      return bond;
    Transform result;
    return this.TryGetBone(bondName, out result) ? result : (Transform) null;
  }

  private void OnEnable()
  {
    if (this.boneRecordDict != null && this.boneRecordDict.Count != 0)
      return;
    this.RebuildDict();
  }
}
