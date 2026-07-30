// Decompiled with JetBrains decompiler
// Type: MyTimeline.TransformPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class TransformPlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public Transform targetTransform;
  public string objectName;
  public string objectPath;
  public Vector3 position = Vector3.zero;
  public Vector3 rotation = Vector3.zero;
  public Vector3 scale = Vector3.one;
  [Range(0.0f, 1f)]
  public float blendWeight = 1f;
  public bool useLocalSpace = true;
  public string targetObjectPath;

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public Transform GetTargetTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.targetObjectPath) ? this.targetTransform : this.PrefabRoot.FindTransform(this.targetObjectPath);
  }

  public void UpdateTargetObjectPath()
  {
  }
}
