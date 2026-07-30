// Decompiled with JetBrains decompiler
// Type: MeshBoneRecordComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class MeshBoneRecordComponent : SerializedMonoBehaviour
{
  [OdinSerialize]
  private Dictionary<string, string[]> meshBoneDict;
  private bool isStartSign;

  public void RecordData(Transform root)
  {
    this.meshBoneDict = new Dictionary<string, string[]>();
    SkinnedMeshRenderer[] componentsInChildren = root.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
    if (LinqExtensions.IsNullOrEmpty<SkinnedMeshRenderer>((IList<SkinnedMeshRenderer>) componentsInChildren))
      return;
    foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
    {
      string[] strArray = new string[skinnedMeshRenderer.bones.Length];
      for (int index = 0; index < skinnedMeshRenderer.bones.Length; ++index)
      {
        string name = skinnedMeshRenderer.bones[index].name;
        strArray[index] = name;
      }
      if (!LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray))
        this.meshBoneDict[skinnedMeshRenderer.name] = strArray;
    }
  }

  public string[] GetMeshBones(string meshName)
  {
    string[] strArray;
    return this.meshBoneDict != null && this.meshBoneDict.TryGetValue(meshName, out strArray) ? strArray : (string[]) null;
  }

  private void CombineCharacterSkeletonMesh()
  {
    if (this.meshBoneDict == null || this.meshBoneDict.Count == 0)
      return;
    Transform childByName = ((Component) this).transform.root.FindChildByName("Bip001");
    foreach (SkinnedMeshRenderer componentsInChild in ((Component) this).transform.GetComponentsInChildren<SkinnedMeshRenderer>())
    {
      Transform[] transformArray = new Transform[componentsInChild.bones.Length];
      string[] meshBones = this.GetMeshBones(componentsInChild.name);
      for (int index = 0; index < meshBones.Length; ++index)
      {
        Transform childRecursion = ((Component) this).transform.root.FindChildRecursion(meshBones[index]);
        if (!((UnityEngine.Object) childRecursion == (UnityEngine.Object) null))
          transformArray[index] = childRecursion;
      }
      componentsInChild.bones = transformArray;
      componentsInChild.rootBone = childByName;
    }
  }
}
