// Decompiled with JetBrains decompiler
// Type: MyTimeline.FaceTransFormPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class FaceTransFormPlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public GameObject body;
  public Transform faceTransform;
  public Vector3 forward;
  public Vector3 left;
  public string bodyPath;
  public string faceTransformPath;

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public GameObject GetBodyGameObject()
  {
    if ((UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.bodyPath))
      return this.body;
    Transform transform = this.PrefabRoot.FindTransform(this.bodyPath);
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? this.body : transform.gameObject;
  }

  public Transform GetFaceTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.faceTransformPath) ? this.faceTransform : this.PrefabRoot.FindTransform(this.faceTransformPath);
  }

  public void UpdateAllObjectPaths()
  {
  }
}
