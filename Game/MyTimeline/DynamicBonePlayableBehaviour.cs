// Decompiled with JetBrains decompiler
// Type: MyTimeline.DynamicBonePlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class DynamicBonePlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public Transform root;
  public List<Transform> roots;
  public float updateRate = 60f;
  public DynamicBone.UpdateMode updateMode = DynamicBone.UpdateMode.Default;
  [Range(0.0f, 1f)]
  public float damping = 0.1f;
  public AnimationCurve dampingDistrib;
  [Range(0.0f, 1f)]
  public float elasticity = 0.1f;
  public AnimationCurve elasticityDistrib;
  [Range(0.0f, 1f)]
  public float stiffness = 0.1f;
  public AnimationCurve stiffnessDistrib;
  [Range(0.0f, 1f)]
  public float inert;
  public AnimationCurve inertDistrib;
  [Range(0.0f, 1f)]
  public float friction;
  public AnimationCurve frictionDistrib;
  public float radius;
  public AnimationCurve radiusDistrib;
  public float endLength;
  public Vector3 endOffset = Vector3.zero;
  public Vector3 gravity = Vector3.zero;
  public Vector3 force = Vector3.zero;
  [Range(0.0f, 1f)]
  public float blendWeight = 1f;
  public List<DynamicBoneColliderBase> colliders;
  public List<Transform> exclusions;
  public DynamicBone.FreezeAxis freezeAxis;
  public bool distantDisable;
  public Transform referenceObject;
  public float distanceToObject = 20f;
  public bool resetOnEnable = true;
  public string rootPath;
  public List<string> rootsPaths = new List<string>();
  public List<string> collidersPaths = new List<string>();
  public List<string> exclusionsPaths = new List<string>();

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public Transform GetRootTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.rootPath) ? this.root : this.PrefabRoot.FindTransform(this.rootPath);
  }

  public List<Transform> GetRootsList()
  {
    if ((UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || this.rootsPaths == null || this.rootsPaths.Count == 0)
      return this.roots;
    List<Transform> rootsList = new List<Transform>();
    foreach (string rootsPath in this.rootsPaths)
    {
      if (!string.IsNullOrEmpty(rootsPath))
      {
        Transform transform = this.PrefabRoot.FindTransform(rootsPath);
        if (!((UnityEngine.Object) transform == (UnityEngine.Object) null))
          rootsList.Add(transform);
      }
    }
    return rootsList;
  }

  public List<DynamicBoneColliderBase> GetColliderList()
  {
    if ((UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || this.collidersPaths == null || this.collidersPaths.Count == 0)
      return this.colliders;
    List<DynamicBoneColliderBase> colliderList = new List<DynamicBoneColliderBase>();
    foreach (string collidersPath in this.collidersPaths)
    {
      if (!string.IsNullOrEmpty(collidersPath))
      {
        Transform transform = this.PrefabRoot.FindTransform(collidersPath);
        if (!((UnityEngine.Object) transform == (UnityEngine.Object) null))
        {
          DynamicBoneColliderBase component = transform.GetComponent<DynamicBoneColliderBase>();
          if (!((UnityEngine.Object) component == (UnityEngine.Object) null))
            colliderList.Add(component);
        }
      }
    }
    return colliderList;
  }

  public List<Transform> GetExclusionList()
  {
    if ((UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || this.exclusionsPaths == null || this.exclusionsPaths.Count == 0)
      return this.exclusions;
    List<Transform> exclusionList = new List<Transform>();
    foreach (string exclusionsPath in this.exclusionsPaths)
    {
      if (!string.IsNullOrEmpty(exclusionsPath))
      {
        Transform transform = this.PrefabRoot.FindTransform(exclusionsPath);
        if (!((UnityEngine.Object) transform == (UnityEngine.Object) null))
          exclusionList.Add(transform);
      }
    }
    return exclusionList;
  }

  public void UpdateAllObjectPaths()
  {
  }
}
