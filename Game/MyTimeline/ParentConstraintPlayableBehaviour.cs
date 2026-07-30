// Decompiled with JetBrains decompiler
// Type: MyTimeline.ParentConstraintPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class ParentConstraintPlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public bool active = true;
  [Range(0.0f, 1f)]
  public float weight = 1f;
  public bool locked = true;
  public Vector3 translationAtRest = Vector3.zero;
  public Vector3 rotationAtRest = Vector3.zero;
  public bool freezePositionX = true;
  public bool freezePositionY = true;
  public bool freezePositionZ = true;
  public bool freezeRotationX = true;
  public bool freezeRotationY = true;
  public bool freezeRotationZ = true;
  public List<ParentConstraintSource> sources = new List<ParentConstraintSource>();

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public void ResetParentConstraintSource() => this.sources?.Clear();

  public void AddParentConstraintSource(
    ConstraintSource source,
    Vector3 translationOffsets,
    Vector3 rotationOffsets)
  {
    if ((UnityEngine.Object) source.sourceTransform == (UnityEngine.Object) null)
      return;
    this.sources.Add(new ParentConstraintSource()
    {
      sourceTransform = source.sourceTransform,
      weight = source.weight,
      translationOffsets = translationOffsets,
      rotationOffsets = rotationOffsets
    });
  }

  public List<ConstraintSource> GetConstraintSources()
  {
    List<ConstraintSource> constraintSources = new List<ConstraintSource>();
    if (this.sources == null || (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null)
      return constraintSources;
    foreach (ParentConstraintSource source in this.sources)
    {
      Transform transform = (UnityEngine.Object) source.sourceTransform != (UnityEngine.Object) null ? source.sourceTransform : this.GetSourceTransform(source.sourceTransformPath);
      if (!((UnityEngine.Object) transform == (UnityEngine.Object) null))
      {
        ConstraintSource constraintSource = new ConstraintSource()
        {
          sourceTransform = transform,
          weight = source.weight
        };
        constraintSources.Add(constraintSource);
      }
    }
    return constraintSources;
  }

  public List<Vector3> GetTranslationOffsets()
  {
    List<Vector3> translationOffsets = new List<Vector3>();
    if (this.sources == null || (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null)
      return translationOffsets;
    foreach (ParentConstraintSource source in this.sources)
      translationOffsets.Add(source.translationOffsets);
    return translationOffsets;
  }

  public List<Vector3> GetRotationOffsets()
  {
    List<Vector3> rotationOffsets = new List<Vector3>();
    if (this.sources == null || (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null)
      return rotationOffsets;
    foreach (ParentConstraintSource source in this.sources)
      rotationOffsets.Add(source.rotationOffsets);
    return rotationOffsets;
  }

  public Transform GetSourceTransform(string path)
  {
    return !((UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null) ? this.PrefabRoot.FindTransform(path) : (Transform) null;
  }

  public void UpdateAllObjectPaths()
  {
  }
}
